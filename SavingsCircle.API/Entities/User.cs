namespace SavingsCircle.API.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }

        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
        public ICollection<Invitation> CreatedInvitations { get; set; } = new List<Invitation>();
    }
}
