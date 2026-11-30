using SavingsCircle.API.Dtos.Groups;

namespace SavingsCircle.API.Services.Interfaces
{
    public interface IGroupService
    {
        Task<List<GroupSummaryDto>> GetMyGroupsAsync(int userId);
        Task<GroupDetailDto> GetGroupAsync(int groupId, int userId);
        Task<GroupDetailDto> CreateGroupAsync(GroupRequest request, int userId);
        Task<GroupDetailDto> UpdateGroupAsync(int groupId, GroupRequest request, int userId);
        Task DeleteGroupAsync(int groupId, int userId);
    }
}