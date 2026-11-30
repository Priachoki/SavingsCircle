using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Dtos.Groups
{
    public record MemberDto(int MembershipId, int UserId, string FullName, string Email, MemberRole Role, int? PayoutPosition);
}