using SavingsCircle.API.Data;
using SavingsCircle.API.Dtos.Rounds;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Repositories;
using SavingsCircle.API.Services;

namespace SavingsCircle.Tests
{
    // tests paying out a round (UC13) using an in-memory database
    public class RoundServiceTests
    {
        private static RoundService CreateService(SavingsCircleDbContext db)
        {
            var access = new GroupAccessService(new SavingsGroupRepository(db));
            return new RoundService(access, new RoundRepository(db));
        }

        [Fact]
        public async Task PayOut_SomeoneStillOwes_ThrowsConflictNamingThem()
        {
            using var db = TestDatabase.Create();
            SavingsGroup group = TestDatabase.AddGroup(db, 3, GroupStatus.Active);
            Round round = TestDatabase.AddRound(db, group, 1, RoundState.Collecting, paidCount: 2);

            var error = await Assert.ThrowsAsync<ConflictException>(
                () => CreateService(db).PayOutAsync(round.Id, TestDatabase.TreasurerId(group)));

            Assert.Contains("Member 3", error.Message);
        }

        [Fact]
        public async Task PayOut_EveryonePaid_StartsTheNextRoundForTheNextMember()
        {
            using var db = TestDatabase.Create();
            SavingsGroup group = TestDatabase.AddGroup(db, 3, GroupStatus.Active);
            Round round = TestDatabase.AddRound(db, group, 1, RoundState.ReadyForPayout, paidCount: 3);

            PayoutResultDto result = await CreateService(db).PayOutAsync(round.Id, TestDatabase.TreasurerId(group));

            Assert.Equal(2, result.NextRoundNumber);
            Assert.Equal("Member 2", result.NextRecipientName);
            Assert.Equal(RoundState.PaidOut, round.State);
        }

        [Fact]
        public async Task PayOut_LastRound_CompletesTheGroup()
        {
            using var db = TestDatabase.Create();
            SavingsGroup group = TestDatabase.AddGroup(db, 2, GroupStatus.Active);
            TestDatabase.AddRound(db, group, 1, RoundState.PaidOut, paidCount: 2);
            Round lastRound = TestDatabase.AddRound(db, group, 2, RoundState.ReadyForPayout, paidCount: 2);

            PayoutResultDto result = await CreateService(db).PayOutAsync(lastRound.Id, TestDatabase.TreasurerId(group));

            Assert.Equal(GroupStatus.Completed, result.GroupStatus);
            Assert.Null(result.NextRoundId);
        }
    }
}