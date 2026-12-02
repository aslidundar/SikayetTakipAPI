using SikayetTakipAPI.Models.Entities;

namespace SikayetTakipAPI.Services.Interfaces
{
    public interface IDepartmanService
    {
        Task<IEnumerable<Departman>> GetAllAsync();
        Task<Departman> GetByIdAsync(int id);
        Task<Departman> CreateAsync(string ad, string kategori);
    }
}