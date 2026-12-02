using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Data.Configurations
{
    public class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
    {
        public void Configure(EntityTypeBuilder<Invitation> builder)
        {
            builder.Property(i => i.Token).HasMaxLength(64).IsRequired();

            // every link must be different
            builder.HasIndex(i => i.Token).IsUnique();

            // one group -> many invitations
            builder.HasOne(i => i.Group)
                   .WithMany(g => g.Invitations)
                   .HasForeignKey(i => i.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);

            // one user -> many invitations created
            builder.HasOne(i => i.CreatedBy)
                   .WithMany(u => u.CreatedInvitations)
                   .HasForeignKey(i => i.CreatedByUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(i => i.InvitedEmail).HasMaxLength(256);

            // Speeds up "show me my invites"
            builder.HasIndex(i => i.InvitedEmail);
        }
    }
}