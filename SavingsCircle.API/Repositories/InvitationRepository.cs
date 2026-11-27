using Microsoft.EntityFrameworkCore;
using SavingsCircle.API.Data;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Repositories.Interfaces;

namespace SavingsCircle.API.Repositories
{
    public class InvitationRepository : Repository<Invitation>, IInvitationRepository
    {
        public InvitationRepository(SavingsCircleDbContext context) : base(context)
        {
        }

        
        public async Task<Invitation?> GetByTokenAsync(string token)
        {
            return await _dbSet
                .Include(i => i.Group)
                    .ThenInclude(g => g.Memberships)
                .FirstOrDefaultAsync(i => i.Token == token);
        }
    }
}