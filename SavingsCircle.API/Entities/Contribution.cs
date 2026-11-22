using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Entities
{
    // one member's payment for one round
    public class Contribution
    {
        public int Id { get; set; }

        public int RoundId { get; set; }
        public Round  Round { get; set; } = null!;

        public int MembershipId { get; set; }
        public Membership Membership { get; set; } = null!;

        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    }
}