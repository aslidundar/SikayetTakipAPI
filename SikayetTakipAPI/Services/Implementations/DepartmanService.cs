using SikayetTakipAPI.Models.Entities;
using SikayetTakipAPI.Repositories.Interfaces;
using SikayetTakipAPI.Services.Interfaces;

namespace SikayetTakipAPI.Services.Implementations
{
    public class DepartmanService : IDepartmanService
    {
        private readonly IGenericRepository<Departman> _departmanRepository;

        public DepartmanService(IGenericRepository<Departman> departmanRepository)
        {
            _departmanRepository = departmanRepository;
        }

        public async Task<IEnumerable<Departman>> GetAllAsync()
        {
            return await _departmanRepository.GetAllAsync();
        }

        public async Task<Departman> GetByIdAsync(int id)
        {
            return await _departmanRepository.GetByIdAsync(id);
        }

        public async Task<Departman> CreateAsync(string ad, string kategori)
        {
            var departman = new Departman { Ad = ad, Kategori = kategori };
            await _departmanRepository.AddAsync(departman);
            await _departmanRepository.SaveChangesAsync();
            return departman;
        }
    }
}