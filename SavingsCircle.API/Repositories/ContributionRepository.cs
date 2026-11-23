using Microsoft.EntityFrameworkCore;
using SavingsCircle.API.Data;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Repositories.Interfaces;

namespace SavingsCircle.API.Repositories
{
    public class ContributionRepository : Repository<Contribution>, IContributionRepository
    {
        public ContributionRepository(SavingsCircleDbContext context) : base(context)
        {
        }


        public async Task<bool> ExistsAsync(int roundId, int membershipId)
        {
            return await _dbSet.AnyAsync(c => c.RoundId == roundId && c.MembershipId == membershipId);
        }

      

        public async Task<Contribution?> GetWithRoundAsync(int contributionId)
        {
            return await _dbSet
                .Include(c => c.Round)
                    .ThenInclude(r => r.Group)
                .Include(c => c.Membership)
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(c => c.Id == contributionId);
        }

        
        public async Task<List<Contribution>> GetByUserAsync(int userId)
        {
            return await _dbSet
                .Where(c => c.Membership.UserId == userId)
                .Include(c => c.Round)
                    .ThenInclude(r => r.Group)
                .OrderByDescending(c => c.PaidAt)
                .ToListAsync();
        }
    }
}