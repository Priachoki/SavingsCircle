using Microsoft.AspNetCore.Identity;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Data
{
    // fills an empty database with sample data so the API can be tried straight away
    public static class DbSeeder
    {
        // every sample user has this password (listed in the README)
        public const string SamplePassword = "Password123!";

        public static void Seed(SavingsCircleDbContext db)
        {
            // only seed once, if the database is empty
            if (db.Users.Any())
            {
                return;
            }

            var hasher = new PasswordHasher<User>();

            var amina = CreateUser("Amina Otieno", "amina@example.com", "0871234567", hasher);
            var wanjiru = CreateUser("Wanjiru Kamau", "wanjiru@example.com", "0872345678", hasher);
            var sean = CreateUser("Sean Murphy", "sean@example.com", "0873456789", hasher);
            var aoife = CreateUser("Aoife Byrne", "aoife@example.com", "0874567890", hasher);

            // an active group halfway through its cycle
            var family = new SavingsGroup
            {
                Name = "Family Savings",
                ContributionAmount = 50m,
                Currency = "EUR",
                Frequency = GroupFrequency.Monthly,
                StartDate = new DateOnly(2026, 9, 1),
                Status = GroupStatus.Active
            };

            var familyAmina = new Membership { User = amina, Group = family, Role = MemberRole.Treasurer, PayoutPosition = 1 };
            var familyWanjiru = new Membership { User = wanjiru, Group = family, Role = MemberRole.Member, PayoutPosition = 2 };
            var familySean = new Membership { User = sean, Group = family, Role = MemberRole.Member, PayoutPosition = 3 };
            var familyAoife = new Membership { User = aoife, Group = family, Role = MemberRole.Member, PayoutPosition = 4 };
            var familyMembers = new[] { familyAmina, familyWanjiru, familySean, familyAoife };

            // rounds 1 and 2 are finished, round 3 is still collecting
            var round1 = new Round
            {
                Group = family,
                RoundNumber = 1,
                RecipientMembership = familyAmina,
                DueDate = new DateOnly(2026, 9, 1),
                State = RoundState.PaidOut,
                PaidOutAt = new DateTime(2026, 9, 2, 0, 0, 0, DateTimeKind.Utc)
            };
            var round2 = new Round
            {
                Group = family,
                RoundNumber = 2,
                RecipientMembership = familyWanjiru,
                DueDate = new DateOnly(2026, 10, 1),
                State = RoundState.PaidOut,
                PaidOutAt = new DateTime(2026, 10, 2, 0, 0, 0, DateTimeKind.Utc)
            };
            var round3 = new Round
            {
                Group = family,
                RoundNumber = 3,
                RecipientMembership = familySean,
                DueDate = new DateOnly(2026, 11, 1),
                State = RoundState.Collecting
            };

            AddPayments(round1, familyMembers, 50m, new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc));
            AddPayments(round2, familyMembers, 50m, new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc));

            // only two people have paid round 3 so far, so Sean and Aoife still owe
            AddPayments(round3, new[] { familyAmina, familyWanjiru }, 50m, new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc));

            // a new group that hasn't started yet
            var college = new SavingsGroup
            {
                Name = "College Friends",
                ContributionAmount = 20m,
                Currency = "EUR",
                Frequency = GroupFrequency.Weekly,
                StartDate = new DateOnly(2026, 12, 7),
                Status = GroupStatus.Open
            };

            var collegeAoife = new Membership { User = aoife, Group = college, Role = MemberRole.Treasurer };
            var collegeSean = new Membership { User = sean, Group = college, Role = MemberRole.Member };

            var invitation = new Invitation
            {
                Group = college,
                CreatedBy = aoife,
                Token = "Xk9fQ2mLp7RtW4vB",
                ExpiresAt = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                MaxUses = 5
            };

            db.Users.AddRange(amina, wanjiru, sean, aoife);
            db.SavingsGroups.AddRange(family, college);
            db.Memberships.AddRange(familyAmina, familyWanjiru, familySean, familyAoife, collegeAoife, collegeSean);
            db.Rounds.AddRange(round1, round2, round3);
            db.Invitations.Add(invitation);

            db.SaveChanges();
        }

        private static User CreateUser(string fullName, string email, string phone, PasswordHasher<User> hasher)
        {
            var user = new User { FullName = fullName, Email = email, PhoneNumber = phone };

            // store a hash, never the real password
            user.PasswordHash = hasher.HashPassword(user, SamplePassword);
            return user;
        }

        private static void AddPayments(Round round, IEnumerable<Membership> payers, decimal amount, DateTime paidAt)
        {
            foreach (var member in payers)
            {
                round.Contributions.Add(new Contribution { Membership = member, Amount = amount, PaidAt = paidAt });
            }
        }
    }
}