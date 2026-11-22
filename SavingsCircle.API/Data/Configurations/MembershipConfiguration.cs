using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Data.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(m => m.Role).HasConversion<string>().HasMaxLength(20);

            // one user -> many memberships
            builder.HasOne(m => m.User)
                   .WithMany(u => u.Memberships)
                   .HasForeignKey(m => m.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // one group -> many memberships
            builder.HasOne(m => m.Group)
                   .WithMany(g => g.Memberships)
                   .HasForeignKey(m => m.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);

            // a user can only be in the same group once
            builder.HasIndex(m => new { m.UserId, m.GroupId }).IsUnique();
        }
    }
}