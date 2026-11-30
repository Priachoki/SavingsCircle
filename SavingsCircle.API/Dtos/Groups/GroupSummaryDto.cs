using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Dtos.Groups
{

    public record GroupSummaryDto(int Id, string Name, decimal ContributionAmount, string Currency,
        GroupFrequency Frequency, GroupStatus Status, int MemberCount, MemberRole? MyRole);
}