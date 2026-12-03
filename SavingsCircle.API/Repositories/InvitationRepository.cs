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
        public async Task<List<Invitation>> GetByGroupAsync(int groupId) =>
    await _context.Invitations
        .Where(i => i.GroupId == groupId)
        .OrderByDescending(i => i.ExpiresAt)
        .ToListAsync();

        // Personal invites sent to this email, with the group so we can show its name
        public async Task<List<Invitation>> GetForEmailAsync(string email) =>
            await _context.Invitations
                .Include(i => i.Group)
                .Where(i => i.InvitedEmail == email)
                .OrderBy(i => i.ExpiresAt)
                .ToListAsync();
    }
}