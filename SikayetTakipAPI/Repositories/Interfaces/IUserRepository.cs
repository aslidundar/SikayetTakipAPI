using SikayetTakipAPI.Models.Entities;

namespace SikayetTakipAPI.Repositories.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
        Task<IEnumerable<User>> GetByRolAsync(string rol);
    }
}