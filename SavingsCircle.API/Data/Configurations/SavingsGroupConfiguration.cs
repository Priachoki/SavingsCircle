using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Data.Configurations
{
    public class SavingsGroupConfiguration : IEntityTypeConfiguration<SavingsGroup>
    {
        public void Configure(EntityTypeBuilder<SavingsGroup> builder)
        { 
            builder.Property(g => g.Name).HasMaxLength(100).IsRequired();
            builder.Property(g => g.ContributionAmount).HasPrecision(18, 2);
            builder.Property(g => g.Currency).HasMaxLength(3).IsRequired();

            builder.Property(g => g.Frequency).HasConversion<string>().HasMaxLength(20);
            builder.Property(g => g.Status).HasConversion<string>().HasMaxLength(20);
        }
    }
}
