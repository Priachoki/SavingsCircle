using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Dtos.Rounds
{
    // one member's totals in the group report
    public record MemberReportDto(int MembershipId, string FullName, int? PayoutPosition,
        decimal TotalPaid, bool HasReceivedPot);

    // the whole group at a glance (UC14)
    public record GroupReportDto(int GroupId, string Name, GroupStatus Status,
        decimal ContributionAmount, string Currency, int MemberCount,
        int RoundsCompleted, decimal TotalSaved, decimal TotalPaidOut,
        int? CurrentRoundNumber, string? CurrentRecipientName,
        List<MemberReportDto> Members);

    // one of my own payments, in any group (UC14)
    public record MyContributionDto(int ContributionId, int GroupId, string GroupName,
        int RoundNumber, decimal Amount, string Currency, DateTime PaidAt);
}