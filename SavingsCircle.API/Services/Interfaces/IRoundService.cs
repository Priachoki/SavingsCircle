using SavingsCircle.API.Dtos.Rounds;

namespace SavingsCircle.API.Services.Interfaces
{
    public interface IRoundService
    {
        Task<List<RoundDto>> GetRoundsAsync(int groupId, int userId);
        Task<RoundStatusDto> GetCurrentRoundAsync(int groupId, int userId);
        Task<PayoutResultDto> PayOutAsync(int roundId, int userId);
        Task<GroupReportDto> GetSummaryAsync(int groupId, int userId);
    }
}