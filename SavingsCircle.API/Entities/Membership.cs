using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Entities
{
    // links a user to a group (many-to-many) and stores their role and turn
    public class Membership
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int GroupId { get; set; }
        public SavingsGroup Group { get; set; } = null!;

        public MemberRole Role { get; set; } = MemberRole.Member;

        // their turn to receive the pot (null until the treasurer sets the order)
        public int? PayoutPosition { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Contribution> Contributions { get; set; } = new List<Contribution>();
        public ICollection<Round> RoundsReceived { get; set; } = new List<Round>();
    }
}