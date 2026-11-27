using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Repositories.Interfaces
{
    public interface IInvitationRepository : IRepository<Invitation>
    {
        Task<Invitation?> GetByTokenAsync(string token);
    }
}