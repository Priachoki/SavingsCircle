using SavingsCircle.API.Data;
using SavingsCircle.API.Dtos.Rounds;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Repositories;
using SavingsCircle.API.Services;

namespace SavingsCircle.Tests
{
    // tests the payment rules (UC11) using an in-memory database
    public class ContributionServiceTests
    {
        private static ContributionService CreateService(SavingsCircleDbContext db)
        {
            var access = new GroupAccessService(new SavingsGroupRepository(db));
            return new ContributionService(access, new RoundRepository(db), new ContributionRepository(db));
        }

        [Fact]
        public async Task Record_MemberAlreadyPaid_ThrowsConflict()
        {
            using var db = TestDatabase.Create();
            SavingsGroup group = TestDatabase.AddGroup(db, 3, GroupStatus.Active);
            Round round = TestDatabase.AddRound(db, group, 1, RoundState.Collecting, paidCount: 1);
            var request = new RecordContributionRequest { MembershipId = TestDatabase.Member(group, 1).Id, Amount = 50m };

            await Assert.ThrowsAsync<ConflictException>(
                () => CreateService(db).RecordAsync(round.Id, request, TestDatabase.TreasurerId(group)));
        }

        [Fact]
        public async Task Record_WrongAmount_ThrowsBadRequest()
        {
            using var db = TestDatabase.Create();
            SavingsGroup group = TestDatabase.AddGroup(db, 3, GroupStatus.Active);
            Round round = TestDatabase.AddRound(db, group, 1, RoundState.Collecting, paidCount: 0);
            var request = new RecordContributionRequest { MembershipId = TestDatabase.Member(group, 2).Id, Amount = 10m };

            await Assert.ThrowsAsync<BadRequestException>(
                () => CreateService(db).RecordAsync(round.Id, request, TestDatabase.TreasurerId(group)));
        }

        [Fact]
        public async Task Record_LastPayment_MakesRoundReadyForPayout()
        {
            using var db = TestDatabase.Create();
            SavingsGroup group = TestDatabase.AddGroup(db, 2, GroupStatus.Active);
            Round round = TestDatabase.AddRound(db, group, 1, RoundState.Collecting, paidCount: 1);
            var request = new RecordContributionRequest { MembershipId = TestDatabase.Member(group, 2).Id, Amount = 50m };

            ContributionDto result = await CreateService(db).RecordAsync(round.Id, request, TestDatabase.TreasurerId(group));

            Assert.Equal(RoundState.ReadyForPayout, result.RoundState);
        }

        [Fact]
        public async Task Record_ByMemberWhoIsNotTreasurer_ThrowsForbidden()
        {
            using var db = TestDatabase.Create();
            SavingsGroup group = TestDatabase.AddGroup(db, 3, GroupStatus.Active);
            Round round = TestDatabase.AddRound(db, group, 1, RoundState.Collecting, paidCount: 0);
            Membership member = TestDatabase.Member(group, 2);
            var request = new RecordContributionRequest { MembershipId = member.Id, Amount = 50m };

            await Assert.ThrowsAsync<ForbiddenException>(
                () => CreateService(db).RecordAsync(round.Id, request, member.UserId));
        }

        [Fact]
        public async Task Record_IntoPaidOutRound_ThrowsConflict()
        {
            using var db = TestDatabase.Create();
            SavingsGroup group = TestDatabase.AddGroup(db, 3, GroupStatus.Active);
            Round round = TestDatabase.AddRound(db, group, 1, RoundState.PaidOut, paidCount: 2);
            var request = new RecordContributionRequest { MembershipId = TestDatabase.Member(group, 3).Id, Amount = 50m };

            await Assert.ThrowsAsync<ConflictException>(
                () => CreateService(db).RecordAsync(round.Id, request, TestDatabase.TreasurerId(group)));
        }
    }
}