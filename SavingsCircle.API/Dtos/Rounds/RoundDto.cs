using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Dtos.Rounds
{
    public record RoundDto(int Id, int RoundNumber, DateOnly DueDate, RoundState State, int RecipientMembershipId, string RecipientName, decimal AmountCollected, decimal PotTotal, DateTime? PaidOutAt);
    
}
