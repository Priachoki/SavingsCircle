using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Repositories.Interfaces
{
    public interface IMembershipRepository : IRepository<Membership>
    {
        Task<Membership?> GetAsync(int userId, int groupId);
        Task<List<Membership>> GetByGroupAsync(int groupId);
    }
}
