using SavingsCircle.API.Dtos.Groups;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Mapping;
using SavingsCircle.API.Repositories.Interfaces;
using SavingsCircle.API.Services.Interfaces;

namespace SavingsCircle.API.Services
{

    public class GroupService : IGroupService
    {
        private readonly ISavingsGroupRepository _groups;
        private readonly IGroupAccessService _access;

        public GroupService(ISavingsGroupRepository groups, IGroupAccessService access)
        {
            _groups = groups;
            _access = access;
        }

        
        public async Task<List<GroupSummaryDto>> GetMyGroupsAsync(int userId)
        {
            List<SavingsGroup> groups = await _groups.GetGroupsForUserAsync(userId);
            return groups.Select(g => g.ToSummaryDto(userId)).ToList();
        }

        
        public async Task<GroupDetailDto> GetGroupAsync(int groupId, int userId)
        {
            SavingsGroup group = await _access.GetGroupForMemberAsync(groupId, userId);
            return group.ToDetailDto();
        }

        
        public async Task<GroupDetailDto> CreateGroupAsync(GroupRequest request, int userId)
        {
            CheckStartDate(request.StartDate!.Value);

            var group = new SavingsGroup();
            ApplyRequest(group, request);
            group.Memberships.Add(new Membership { UserId = userId, Role = MemberRole.Treasurer });

            await _groups.AddAsync(group);
            await _groups.SaveChangesAsync();

            
            SavingsGroup created = await _access.GetGroupForMemberAsync(group.Id, userId);
            return created.ToDetailDto();
        }

        
        public async Task<GroupDetailDto> UpdateGroupAsync(int groupId, GroupRequest request, int userId)
        {
            SavingsGroup group = await _access.GetGroupForTreasurerAsync(groupId, userId);
            EnsureNotStarted(group);
            CheckStartDate(request.StartDate!.Value);

            ApplyRequest(group, request);
            await _groups.SaveChangesAsync();

            return group.ToDetailDto();
        }

        
        public async Task DeleteGroupAsync(int groupId, int userId)
        {
            SavingsGroup group = await _access.GetGroupForTreasurerAsync(groupId, userId);
            EnsureNotStarted(group);

            _groups.Remove(group);
            await _groups.SaveChangesAsync();
        }

        
        private static void ApplyRequest(SavingsGroup group, GroupRequest request)
        {
            group.Name = request.Name.Trim();
            group.ContributionAmount = request.ContributionAmount;
            group.Currency = request.Currency.Trim().ToUpperInvariant();
            group.Frequency = request.Frequency!.Value;
            group.StartDate = request.StartDate!.Value;
        }

        private static void CheckStartDate(DateOnly startDate)
        {
            if (startDate < DateOnly.FromDateTime(DateTime.UtcNow))
            {
                throw new BadRequestException("The start date can't be in the past.");
            }
        }

        
        private static void EnsureNotStarted(SavingsGroup group)
        {
            if (group.Status != GroupStatus.Open)
            {
                throw new ConflictException("This group has already started, so it can't be changed or deleted.");
            }
        }
    }
}