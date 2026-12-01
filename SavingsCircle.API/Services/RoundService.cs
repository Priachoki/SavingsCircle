using SavingsCircle.API.Dtos.Rounds;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Mapping;
using SavingsCircle.API.Repositories.Interfaces;
using SavingsCircle.API.Services.Interfaces;

namespace SavingsCircle.API.Services
{
    // viewing a group's rounds (payouts are added here tomorrow)
    public class RoundService : IRoundService
    {
        private readonly IGroupAccessService _access;
        private readonly IRoundRepository _rounds;

        public RoundService(IGroupAccessService access, IRoundRepository rounds)
        {
            _access = access;
            _rounds = rounds;
        }

        // UC10: every round of the group, first to last
        public async Task<List<RoundDto>> GetRoundsAsync(int groupId, int userId)
        {
            SavingsGroup group = await _access.GetGroupForMemberAsync(groupId, userId);
            List<Round> rounds = await _rounds.GetByGroupAsync(groupId);

            return rounds.Select(r => r.ToRoundDto(group)).ToList();
        }

        // UC10: whose turn it is, who has paid and who still owes
        public async Task<RoundStatusDto> GetCurrentRoundAsync(int groupId, int userId)
        {
            SavingsGroup group = await _access.GetGroupForMemberAsync(groupId, userId);

            Round round = await _rounds.GetCurrentRoundAsync(groupId)
                ?? throw new NotFoundException(group.Status == GroupStatus.Open
                    ? "This group hasn't started yet, so there's no current round."
                    : "This group has finished all its rounds.");

            return round.ToStatusDto(group);
        }
    }
}