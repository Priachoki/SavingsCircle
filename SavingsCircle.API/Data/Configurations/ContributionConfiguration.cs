using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Data.Configurations
{
    public class ContributionConfiguration : IEntityTypeConfiguration<Contribution>
    {
        public void Configure(EntityTypeBuilder<Contribution> builder)
        {
            builder.Property(c => c.Amount).HasPrecision(18, 2);

            // one round -> many contributions
            builder.HasOne(c => c.Round)
                   .WithMany(r => r.Contributions)
                   .HasForeignKey(c => c.RoundId)
                   .OnDelete(DeleteBehavior.Cascade);

            // one membership -> many contributions (Restrict for the same reason as Round)
            builder.HasOne(c => c.Membership)
                   .WithMany(m => m.Contributions)
                   .HasForeignKey(c => c.MembershipId)
                   .OnDelete(DeleteBehavior.Restrict);

            // a member can only pay once per round
            builder.HasIndex(c => new { c.RoundId, c.MembershipId }).IsUnique();
        }
    }
}