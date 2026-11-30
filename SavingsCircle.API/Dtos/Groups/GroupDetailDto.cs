using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Dtos.Groups
{
    
    public record GroupDetailDto(int Id, string Name, decimal ContributionAmount, string Currency,
        GroupFrequency Frequency, DateOnly StartDate, GroupStatus Status, DateTime CreatedAt,
        List<MemberDto> Members);
}