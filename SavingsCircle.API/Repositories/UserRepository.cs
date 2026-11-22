using Microsoft.EntityFrameworkCore;
using SavingsCircle.API.Data;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Repositories.Interfaces;

namespace SavingsCircle.API.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public  UserRepository(SavingsCircleDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }


    }
}
