using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Repositories.Interfaces
{
    public interface IRoundRepository : IRepository<Round>
    {
        Task<Round?> GetWithContributionsAsync(int roundId);
        Task<Round?> GetCurrentRoundAsync(int groupId);
        Task<List<Round>> GetByGroupAsync(int groupId);
    }
}