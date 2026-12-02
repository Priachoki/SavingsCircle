using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Dtos.Rounds
{
    // what happened when a round was paid out, and what comes next
    public record PayoutResultDto(int RoundId, int RoundNumber, string RecipientName,
        decimal AmountPaidOut, DateTime PaidOutAt, GroupStatus GroupStatus,
        int? NextRoundId, int? NextRoundNumber, string? NextRecipientName, DateOnly? NextDueDate);
}