using SikayetTakipAPI.Models.Entities;

namespace SikayetTakipAPI.Repositories.Interfaces
{
    public interface ISikayetRepository : IGenericRepository<Sikayet>
    {
        Task<IEnumerable<Sikayet>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Sikayet>> GetByPersonelIdAsync(int personelId);
        Task<IEnumerable<Sikayet>> GetByDurumAsync(string durum);
        Task<Sikayet> GetByIdWithDetailsAsync(int id);
        Task<int> DestekSayisiAsync(int sikayetId);
        Task<bool> KullaniciDestekledimiAsync(int sikayetId, int userId);
        Task DestekEkleAsync(int sikayetId, int userId);
        Task DestekKaldirAsync(int sikayetId, int userId);
        Task<IEnumerable<DurumGecmisi>> GetDurumGecmisiAsync(int sikayetId);
    }
}