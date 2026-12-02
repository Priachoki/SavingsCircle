using SavingsCircle.API.Dtos.Rounds;

namespace SavingsCircle.API.Services.Interfaces
{
    public interface IContributionService
    {
        Task<ContributionDto> RecordAsync(int roundId, RecordContributionRequest request, int userId);
        Task<ContributionDto> UpdateAsync(int contributionId, UpdateContributionRequest request, int userId);
        Task DeleteAsync(int contributionId, int userId);
        Task<List<MyContributionDto>> GetMyContributionsAsync(int userId);
    }
}