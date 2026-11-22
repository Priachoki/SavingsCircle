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

            // one group -> many invitations
            builder.HasIndex(i => i.Token).IsUnique();

            //one user -> many invitations
            builder.HasOne(i => i.Group)
                .WithMany(g => g.Invitations)
                .HasForeignKey(i => i.GroupId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
