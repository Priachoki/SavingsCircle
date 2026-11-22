using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;  
using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Data.Configurations
{
    public class MembershipConfiguration
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.Property(m => m.Role).HasConversion<string>().HasMaxLength(20);

            builder.HasOne(m => m.User)
                .WithMany(u => u.Memberships)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(m => new { m.UserId, m.GroupId }).IsUnique();

        }
    }
}
