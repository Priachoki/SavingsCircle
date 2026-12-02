using SavingsCircle.API.Data;
using SavingsCircle.API.Dtos.Groups;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Repositories;
using SavingsCircle.API.Services;

namespace SavingsCircle.Tests
{
    // tests starting a group (UC9) and adding members (UC6) using an in-memory database
    public class MemberServiceTests
    {
        private static MemberService CreateService(SavingsCircleDbContext db)
        {
            var access = new GroupAccessService(new SavingsGroupRepository(db));
            return new MemberService(access, new UserRepository(db), new MembershipRepository(db), new RoundRepository(db));
        }

        [Fact]
        public async Task StartGroup_WithOnlyOneMember_ThrowsBadRequest()
        {
            using var db = TestDatabase.Create();
            SavingsGroup group = TestDatabase.AddGroup(db, 1);

            await Assert.ThrowsAsync<BadRequestException>(
                () => CreateService(db).StartGroupAsync(group.Id, TestDatabase.TreasurerId(group)));
        }

        [Fact]
        public async Task StartGroup_WithTwoMembers_MakesItActiveAndCreatesRoundOne()
        {
            using var db = TestDatabase.Create();
            SavingsGroup group = TestDatabase.AddGroup(db, 2);

            GroupDetailDto result = await CreateService(db).StartGroupAsync(group.Id, TestDatabase.TreasurerId(group));

            Assert.Equal(GroupStatus.Active, result.Status);
            Round roundOne = Assert.Single(db.Rounds);
            Assert.Equal(1, roundOne.RoundNumber);
            Assert.Equal(TestDatabase.Member(group, 1).Id, roundOne.RecipientMembershipId);
        }

        [Fact]
        public async Task AddMember_AfterGroupStarted_ThrowsConflict()
        {
            using var db = TestDatabase.Create();
            SavingsGroup group = TestDatabase.AddGroup(db, 2, GroupStatus.Active);
            var request = new AddMemberRequest { Email = "someone@test.com" };

            await Assert.ThrowsAsync<ConflictException>(
                () => CreateService(db).AddMemberAsync(group.Id, request, TestDatabase.TreasurerId(group)));
        }
    }
}