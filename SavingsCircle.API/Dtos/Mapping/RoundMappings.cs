using SavingsCircle.API.Dtos.Rounds;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Mapping
{
    // turns rounds into DTOs, adding the totals and who has paid
    public static class RoundMappings
    {
        // one round, for the list of all rounds
        public static RoundDto ToRoundDto(this Round round, SavingsGroup group)
        {
            return new RoundDto(round.Id, round.RoundNumber, round.DueDate, round.State,
                round.RecipientMembershipId, round.RecipientMembership.User.FullName,
                round.Contributions.Sum(c => c.Amount),
                group.ContributionAmount * group.Memberships.Count,
                round.PaidOutAt);
        }

        // one round in detail, with every member marked as paid or still owing
        public static RoundStatusDto ToStatusDto(this Round round, SavingsGroup group)
        {
            List<PaymentStatusDto> members = group.Memberships
                .OrderBy(m => m.PayoutPosition)
                .Select(m =>
                {
                    Contribution? payment = round.Contributions.FirstOrDefault(c => c.MembershipId == m.Id);
                    return new PaymentStatusDto(m.Id, m.User.FullName, payment != null,
                        payment?.Id, payment?.Amount, payment?.PaidAt);
                })
                .ToList();

            return new RoundStatusDto(round.Id, round.RoundNumber, round.DueDate, round.State,
                round.RecipientMembershipId, round.RecipientMembership.User.FullName,
                group.ContributionAmount,
                round.Contributions.Sum(c => c.Amount),
                group.ContributionAmount * group.Memberships.Count,
                members.Count(m => m.HasPaid), members.Count, members);
        }

        // one payment, with the member's name and the round's current state
        public static ContributionDto ToContributionDto(this Contribution contribution)
        {
            return new ContributionDto(contribution.Id, contribution.RoundId, contribution.Round.RoundNumber,
                contribution.MembershipId, contribution.Membership.User.FullName,
                contribution.Amount, contribution.PaidAt, contribution.Round.State);
        }
    }
}