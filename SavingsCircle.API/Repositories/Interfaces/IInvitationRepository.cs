using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Repositories.Interfaces
{
    public interface IInvitationRepository : IRepository<Invitation>
    {
        Task<Invitation?> GetByTokenAsync(string token);
        Task<List<Invitation>> GetByGroupAsync(int groupId);
        Task<List<Invitation>> GetForEmailAsync(string email);
    }
}