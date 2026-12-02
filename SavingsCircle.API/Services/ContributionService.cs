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
    
    public class ContributionService : IContributionService
    {
        private readonly IGroupAccessService _access;
        private readonly IRoundRepository _rounds;
        private readonly IContributionRepository _contributions;

        public ContributionService(IGroupAccessService access, IRoundRepository rounds,
            IContributionRepository contributions)
        {
            _access = access;
            _rounds = rounds;
            _contributions = contributions;
        }

        public async Task<ContributionDto> RecordAsync(int roundId, RecordContributionRequest request, int userId)
        {
            Round round = await _rounds.GetWithContributionsAsync(roundId)
                ?? throw new NotFoundException($"Round {roundId} was not found.");
            SavingsGroup group = await _access.GetGroupForTreasurerAsync(round.GroupId, userId);


            IRoundState state = RoundStateFactory.Create(round.State);
            state.EnsureCanChangePayments();

            Membership member = FindMember(group, request.MembershipId!.Value);

            if (round.Contributions.Any(c => c.MembershipId == member.Id))
            {
                throw new ConflictException($"{member.User.FullName} has already paid round {round.RoundNumber}.");
            }

            if (request.Amount != group.ContributionAmount)
            {
                throw new BadRequestException($"The contribution for this group is {group.ContributionAmount} {group.Currency}.");
            }

            var contribution = new Contribution
            {
                Round = round,
                Membership = member,
                Amount = request.Amount,
                PaidAt = DateTime.UtcNow
            };

      
            round.Contributions.Add(contribution);


            round.State = state.AfterPaymentsChanged(round.Contributions.Count, group.Memberships.Count);

            await _contributions.SaveChangesAsync();
            return contribution.ToContributionDto();
        }

    
        public async Task<ContributionDto> UpdateAsync(int contributionId, UpdateContributionRequest request, int userId)
        {
            Contribution contribution = await _contributions.GetWithRoundAsync(contributionId)
                ?? throw new NotFoundException($"Payment {contributionId} was not found.");
            SavingsGroup group = await _access.GetGroupForTreasurerAsync(contribution.Round.GroupId, userId);

            RoundStateFactory.Create(contribution.Round.State).EnsureCanChangePayments();

            Membership member = FindMember(group, request.MembershipId!.Value);


            if (member.Id != contribution.MembershipId
                && await _contributions.ExistsAsync(contribution.RoundId, member.Id))
            {
                throw new ConflictException($"{member.User.FullName} has already paid round {contribution.Round.RoundNumber}.");
            }

            if (request.PaidAt!.Value > DateTime.UtcNow)
            {
                throw new BadRequestException("The payment date can't be in the future.");
            }

            contribution.Membership = member;
            contribution.PaidAt = request.PaidAt.Value;

            await _contributions.SaveChangesAsync();
            return contribution.ToContributionDto();
        }

        public async Task DeleteAsync(int contributionId, int userId)
        {
            Contribution contribution = await _contributions.GetWithRoundAsync(contributionId)
                ?? throw new NotFoundException($"Payment {contributionId} was not found.");
            SavingsGroup group = await _access.GetGroupForTreasurerAsync(contribution.Round.GroupId, userId);

            IRoundState state = RoundStateFactory.Create(contribution.Round.State);
            state.EnsureCanChangePayments();

            Round round = (await _rounds.GetWithContributionsAsync(contribution.RoundId))!;
            _contributions.Remove(contribution);


            int paidCount = round.Contributions.Count(c => c.Id != contribution.Id);
            round.State = state.AfterPaymentsChanged(paidCount, group.Memberships.Count);

            await _contributions.SaveChangesAsync();
        }

      
        private static Membership FindMember(SavingsGroup group, int membershipId)
        {
            return group.Memberships.FirstOrDefault(m => m.Id == membershipId)
                ?? throw new BadRequestException($"Member {membershipId} is not in this group.");
        }
        // UC14: every payment I have made, in every group, newest first
        public async Task<List<MyContributionDto>> GetMyContributionsAsync(int userId)
        {
            List<Contribution> payments = await _contributions.GetByUserAsync(userId);

            return payments
                .Select(c => new MyContributionDto(c.Id, c.Round.GroupId, c.Round.Group.Name,
                    c.Round.RoundNumber, c.Amount, c.Round.Group.Currency, c.PaidAt))
                .ToList();
        }
    }
}