using Microsoft.EntityFrameworkCore;
using SikayetTakipAPI.Data;
using SikayetTakipAPI.Models.Entities;
using SikayetTakipAPI.Repositories.Interfaces;

namespace SikayetTakipAPI.Repositories.Implementations
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<User>> GetByRolAsync(string rol)
        {
            return await _dbSet.Where(u => u.Rol == rol).ToListAsync();
        }
    }
}