using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Data.Configurations
{
    public class RoundConfiguration : IEntityTypeConfiguration<Round>
    {
        public void Configure(EntityTypeBuilder<Round> builder)
        {
            builder.Property(r => r.State).HasConversion<string>().HasMaxLength(20);


            builder.HasOne(r => r.Group)
                   .WithMany(g => g.Rounds)
                   .HasForeignKey(r => r.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);

           
            builder.HasOne(r => r.RecipientMembership)
                   .WithMany(m => m.RoundsReceived)
                   .HasForeignKey(r => r.RecipientMembershipId)
                   .OnDelete(DeleteBehavior.Restrict);

            
            builder.HasIndex(r => new { r.GroupId, r.RoundNumber }).IsUnique();
        }
    }
}