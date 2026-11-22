using Microsoft.EntityFrameworkCore.Metadata;
using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Entities
{
    // a savings group: everyone pays the same amount and takes turns getting the pot
    public class SavingsGroup
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // decimal, not double, because this is money
        public decimal ContributionAmount { get; set; }
        public string Currency { get; set; } = "EUR";
        public GroupFrequency Frequency { get; set; }
        public DateOnly StartDate { get; set; }
        public GroupStatus Status { get; set; } = GroupStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
        public ICollection<Round> Rounds { get; set; } = new List<Round>();
        public ICollection<Invitation> Invitations { get; set; } = new List<Invitation>();
    }
}