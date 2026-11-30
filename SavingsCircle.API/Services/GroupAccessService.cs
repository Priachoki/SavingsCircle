using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Repositories.Interfaces;
using SavingsCircle.API.Services.Interfaces;

namespace SavingsCircle.API.Services
{
    public class GroupAccessService : IGroupAccessService
    {
        private readonly ISavingsGroupRepository _groups;

        public GroupAccessService(ISavingsGroupRepository groups)
        {
            _groups = groups;
        }

        
        public async Task<SavingsGroup> GetGroupForMemberAsync(int groupId, int userId)
        {
            SavingsGroup group = await _groups.GetWithMembersAsync(groupId)
                ?? throw new NotFoundException($"Group {groupId} was not found.");

            if (!group.Memberships.Any(m => m.UserId == userId))
            {
                throw new ForbiddenException("You are not a member of this group.");
            }

            return group;
        }

        
        public async Task<SavingsGroup> GetGroupForTreasurerAsync(int groupId, int userId)
        {
            SavingsGroup group = await GetGroupForMemberAsync(groupId, userId);

            bool isTreasurer = group.Memberships
                .Any(m => m.UserId == userId && m.Role == MemberRole.Treasurer);

            if (!isTreasurer)
            {
                throw new ForbiddenException("Only the group's treasurer can do this.");
            }

            return group;
        }
    }
}