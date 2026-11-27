using SavingsCircle.API.Entities;

namespace SavingsCircle.API.Repositories.Interfaces
{
    public interface IContributionRepository : IRepository<Contribution>
    {
        Task<bool> ExistsAsync(int roundId, int membershipId);
        Task<Contribution?> GetWithRoundAsync(int contributionId);
        Task<List<Contribution>> GetByUserAsync(int userId);
    }
}