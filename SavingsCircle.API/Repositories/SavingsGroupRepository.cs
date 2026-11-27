using Microsoft.EntityFrameworkCore;
using SavingsCircle.API.Data;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Repositories.Interfaces;

namespace SavingsCircle.API.Repositories
{
    public class SavingsGroupRepository : Repository<SavingsGroup>, ISavingsGroupRepository
    {
        public SavingsGroupRepository(SavingsCircleDbContext context) : base(context)
        {
        }
        public async Task<List<SavingsGroup>> GetGroupsForUserAsync(int userId)
        {
            return await _dbSet
                .Where(g => g.Memberships.Any(m => m.UserId == userId))
                .Include(g => g.Memberships)
                .OrderBy(g => g.Name)
                .ToListAsync();
        }
        public async Task<SavingsGroup?> GetWithMembersAsync(int groupId)
        {
            return await _dbSet
                .Include(g => g.Memberships)
                .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(g => g.Id == groupId);
        }
    }
}
