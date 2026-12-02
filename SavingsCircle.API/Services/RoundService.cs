using SavingsCircle.API.Dtos.Rounds;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Mapping;
using SavingsCircle.API.Repositories.Interfaces;
using SavingsCircle.API.Services.Interfaces;
using SavingsCircle.API.Services.RoundStates;

namespace SavingsCircle.API.Services
{
    // viewing a group's rounds (payouts are added here tomorrow)
    public class RoundService : IRoundService
    {
        private readonly IGroupAccessService _access;
        private readonly IRoundRepository _rounds;

        public RoundService(IGroupAccessService access, IRoundRepository rounds)
        {
            _access = access;
            _rounds = rounds;
        }

        // UC10: every round of the group, first to last
        public async Task<List<RoundDto>> GetRoundsAsync(int groupId, int userId)
        {
            SavingsGroup group = await _access.GetGroupForMemberAsync(groupId, userId);
            List<Round> rounds = await _rounds.GetByGroupAsync(groupId);

            return rounds.Select(r => r.ToRoundDto(group)).ToList();
        }

        // UC10: whose turn it is, who has paid and who still owes
        public async Task<RoundStatusDto> GetCurrentRoundAsync(int groupId, int userId)
        {
            SavingsGroup group = await _access.GetGroupForMemberAsync(groupId, userId);

            Round round = await _rounds.GetCurrentRoundAsync(groupId)
                ?? throw new NotFoundException(group.Status == GroupStatus.Open
                    ? "This group hasn't started yet, so there's no current round."
                    : "This group has finished all its rounds.");

            return round.ToStatusDto(group);
        }
        // UC13: the treasurer pays the pot to this round's recipient
        public async Task<PayoutResultDto> PayOutAsync(int roundId, int userId)
        {
            Round round = await _rounds.GetWithContributionsAsync(roundId)
                ?? throw new NotFoundException($"Round {roundId} was not found.");
            SavingsGroup group = await _access.GetGroupForTreasurerAsync(round.GroupId, userId);

            // names of anyone who hasn't paid this round (shown in the 409 message)
            List<string> stillOwing = group.Memberships
                .Where(m => !round.Contributions.Any(c => c.MembershipId == m.Id))
                .Select(m => m.User.FullName)
                .ToList();

            // State pattern: only a ReadyForPayout round can be paid out (AC13.1, AC13.2)
            IRoundState state = RoundStateFactory.Create(round.State);
            round.State = state.PayOut(stillOwing);
            round.PaidOutAt = DateTime.UtcNow;

            Round? nextRound = null;

            if (round.RoundNumber < group.Memberships.Count)
            {
                // the next person in the payout order gets the next round
                int nextNumber = round.RoundNumber + 1;
                Membership nextRecipient = group.Memberships.First(m => m.PayoutPosition == nextNumber);

                nextRound = new Round
                {
                    GroupId = group.Id,
                    RoundNumber = nextNumber,
                    RecipientMembership = nextRecipient,
                    DueDate = CalculateDueDate(group, nextNumber),
                    State = RoundState.Collecting
                };

                await _rounds.AddAsync(nextRound);
            }
            else
            {
                // AC13.3: everyone has had their turn
                group.Status = GroupStatus.Completed;
            }

            // the payout, the next round and the group status all save together
            await _rounds.SaveChangesAsync();

            return new PayoutResultDto(round.Id, round.RoundNumber, round.RecipientMembership.User.FullName,
                round.Contributions.Sum(c => c.Amount), round.PaidOutAt.Value, group.Status,
                nextRound?.Id, nextRound?.RoundNumber, nextRound?.RecipientMembership.User.FullName,
                nextRound?.DueDate);
        }

        // round 1 is due on the start date, then one week or one month after each other
        private static DateOnly CalculateDueDate(SavingsGroup group, int roundNumber)
        {
            return group.Frequency == GroupFrequency.Weekly
                ? group.StartDate.AddDays(7 * (roundNumber - 1))
                : group.StartDate.AddMonths(roundNumber - 1);
        }
        // UC14: totals for the whole group and for each member
        public async Task<GroupReportDto> GetSummaryAsync(int groupId, int userId)
        {
            SavingsGroup group = await _access.GetGroupForMemberAsync(groupId, userId);
            List<Round> rounds = await _rounds.GetByGroupAsync(groupId);

            List<Contribution> allPayments = rounds.SelectMany(r => r.Contributions).ToList();
            List<Round> paidOutRounds = rounds.Where(r => r.State == RoundState.PaidOut).ToList();
            Round? currentRound = rounds.FirstOrDefault(r => r.State != RoundState.PaidOut);

            List<MemberReportDto> members = group.Memberships
                .OrderBy(m => m.PayoutPosition ?? int.MaxValue)
                .Select(m => new MemberReportDto(
                    m.Id,
                    m.User.FullName,
                    m.PayoutPosition,
                    allPayments.Where(c => c.MembershipId == m.Id).Sum(c => c.Amount),
                    paidOutRounds.Any(r => r.RecipientMembershipId == m.Id)))
                .ToList();

            return new GroupReportDto(group.Id, group.Name, group.Status,
                group.ContributionAmount, group.Currency, group.Memberships.Count,
                paidOutRounds.Count,
                allPayments.Sum(c => c.Amount),
                paidOutRounds.SelectMany(r => r.Contributions).Sum(c => c.Amount),
                currentRound?.RoundNumber,
                currentRound?.RecipientMembership.User.FullName,
                members);
        }
    }
}