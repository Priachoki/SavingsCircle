using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Services.Interfaces
{
    public interface IGroupAccessService
    {
        Task<SavingsGroup> GetGroupForMemberAsync(int groupId, int userId);
        Task<SavingsGroup> GetGroupForTreasurerAsync(int groupId, int userId);
    }
}
