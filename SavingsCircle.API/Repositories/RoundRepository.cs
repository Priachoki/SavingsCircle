using Microsoft.EntityFrameworkCore;
using SavingsCircle.API.Data;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Entities.Enums;
using SavingsCircle.API.Repositories.Interfaces;

namespace SavingsCircle.API.Repositories
{
    public class RoundRepository : Repository<Round>, IRoundRepository
    {
        public RoundRepository(SavingsCircleDbContext context) : base(context)
        {
        }

        
        public async Task<Round?> GetWithContributionsAsync(int roundId)
        {
            return await _dbSet
                .Include(r => r.Group)
                .Include(r => r.RecipientMembership)
                    .ThenInclude(m => m.User)
                .Include(r => r.Contributions)
                    .ThenInclude(c => c.Membership)
                        .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(r => r.Id == roundId);
        }

        
        public async Task<Round?> GetCurrentRoundAsync(int groupId)
        {
            return await _dbSet
                .Include(r => r.RecipientMembership)
                    .ThenInclude(m => m.User)
                .Include(r => r.Contributions)
                .Where(r => r.GroupId == groupId && r.State != RoundState.PaidOut)
                .OrderBy(r => r.RoundNumber)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Round>> GetByGroupAsync(int groupId)
        {
            return await _dbSet
                .Where(r => r.GroupId == groupId)
                .Include(r => r.RecipientMembership)
                    .ThenInclude(m => m.User)
                .Include(r => r.Contributions)
                .OrderBy(r => r.RoundNumber)
                .ToListAsync();
        }
    }
}