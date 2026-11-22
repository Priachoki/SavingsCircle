using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Repositories.Interfaces
{
    public interface ISavingsGroupRepository : IRepository<SavingsGroup>
    {
        Task<List<SavingsGroup>> GetGroupsForUserAsync(int userId);
        Task<SavingsGroup?> GetWithMembersAsync(int groupId);
    }
}