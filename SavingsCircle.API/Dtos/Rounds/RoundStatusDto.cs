using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Dtos.Rounds
{
    public record RoundStatusDto(int Id, int RoundNumber, DateOnly DueDate, RoundState State, int RecipientMebershipId, string RecipientName, decimal ContributionAmount, decimal AmountCollected, decimal PotTotal, int PaidCount, int MemberCount, List<PaymentStatusDto> Members);
}
