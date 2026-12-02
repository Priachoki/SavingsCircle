namespace SavingsCircle.API.Entities
{
    public class Invitation
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public SavingsGroup Group { get; set; } = null!;

        public int CreatedByUserId { get; set; }
        public User CreatedBy { get; set; } = null!;

        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }

        public int? MaxUses { get; set; }
        public int TimesUsed { get; set; } 
        public bool IsRevoked { get; set; }
        // Personal invite: only this person can use it. Null = shared link anyone can use.
        public string? InvitedEmail { get; set; }
    }
}
