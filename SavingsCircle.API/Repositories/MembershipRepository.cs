using Microsoft.EntityFrameworkCore;
using SavingsCircle.API.Data;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Repositories.Interfaces;    

namespace SavingsCircle.API.Repositories
{
    public class MembershipRepository : Repository<Membership>, IMembershipRepository
    {
        public MembershipRepository(SavingsCircleDbContext context) : base(context)
        {
        }

        public async Task<Membership?> GetAsync(int userId, int groupId)
        {
            return await _dbSet
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.UserId == userId && m.GroupId == groupId);
        }
        public async Task<List<Membership>> GetByGroupAsync(int groupId)
        {
            return await _dbSet
                .Where(m => m.GroupId == groupId)
                .Include(m => m.User)
                .OrderBy(m => m.PayoutPosition)
                .ToListAsync();
        }

    }
}
