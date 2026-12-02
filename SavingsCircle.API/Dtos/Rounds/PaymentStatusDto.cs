using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Dtos.Rounds
{
    public record PaymentStatusDto(int MembershipId, string FullName, bool HasPaid, int? ContributionId, decimal? Amount, DateTime? PaidAt);
    
}
