using Microsoft.EntityFrameworkCore;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;


namespace SavingsCircle.API.Data
{
    public class SavingsCircleDbContext : DbContext
    {
        public SavingsCircleDbContext(DbContextOptions<SavingsCircleDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<SavingsGroup> SavingsGroups => Set<SavingsGroup>();
        public DbSet<Membership> Memberships => Set<Membership>();
        public DbSet<Round> Rounds => Set<Round>();
        public DbSet<Contribution> Contributions => Set<Contribution>();
        public DbSet<Invitation> Invitations => Set<Invitation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SavingsCircleDbContext).Assembly);
        }
    }
}


