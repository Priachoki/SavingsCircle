using Microsoft.EntityFrameworkCore;
using SavingsCircle.API.Data;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.Tests
{
    // builds a fresh in-memory database and test data, so each test starts clean
    public static class TestDatabase
    {
        public static SavingsCircleDbContext Create()
        {
            // a unique name means every test gets its own empty database
            var options = new DbContextOptionsBuilder<SavingsCircleDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new SavingsCircleDbContext(options);
        }

        // a €50 monthly group; member 1 is the treasurer, payout positions follow the member number
        public static SavingsGroup AddGroup(SavingsCircleDbContext db, int memberCount,
            GroupStatus status = GroupStatus.Open)
        {
            var group = new SavingsGroup
            {
                Name = "Test Group",
                ContributionAmount = 50m,
                Currency = "EUR",
                Frequency = GroupFrequency.Monthly,
                StartDate = new DateOnly(2027, 1, 1),
                Status = status
            };

            for (int i = 1; i <= memberCount; i++)
            {
                var user = new User { FullName = $"Member {i}", Email = $"member{i}@test.com", PasswordHash = "hash" };
                group.Memberships.Add(new Membership
                {
                    User = user,
                    Role = i == 1 ? MemberRole.Treasurer : MemberRole.Member,
                    PayoutPosition = i
                });
            }

            db.SavingsGroups.Add(group);
            db.SaveChanges();
            return group;
        }

        // a round where the first "paidCount" members have already paid
        public static Round AddRound(SavingsCircleDbContext db, SavingsGroup group, int roundNumber,
            RoundState state, int paidCount)
        {
            List<Membership> members = group.Memberships.OrderBy(m => m.PayoutPosition).ToList();

            var round = new Round
            {
                Group = group,
                RoundNumber = roundNumber,
                RecipientMembership = members[roundNumber - 1],
                DueDate = group.StartDate,
                State = state
            };

            foreach (Membership member in members.Take(paidCount))
            {
                round.Contributions.Add(new Contribution
                {
                    Membership = member,
                    Amount = group.ContributionAmount,
                    PaidAt = DateTime.UtcNow
                });
            }

            db.Rounds.Add(round);
            db.SaveChanges();
            return round;
        }

        public static int TreasurerId(SavingsGroup group)
        {
            return group.Memberships.First(m => m.Role == MemberRole.Treasurer).UserId;
        }

        public static Membership Member(SavingsGroup group, int position)
        {
            return group.Memberships.First(m => m.PayoutPosition == position);
        }
    }
}