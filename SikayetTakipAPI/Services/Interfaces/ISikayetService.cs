using SikayetTakipAPI.Models.DTOs;

namespace SikayetTakipAPI.Services.Interfaces
{
    public interface ISikayetService
    {
        Task<IEnumerable<SikayetResponseDto>> GetAllAsync();
        Task<SikayetResponseDto> GetByIdAsync(int id, int? currentUserId = null);
        Task<IEnumerable<SikayetResponseDto>> GetByUserIdAsync(int userId);
        Task<IEnumerable<SikayetResponseDto>> GetByPersonelIdAsync(int personelId);
        Task<IEnumerable<SikayetResponseDto>> GetByDurumAsync(string durum);
        Task<SikayetResponseDto> CreateAsync(SikayetCreateDto dto, int olusturanUserId);
        Task<SikayetResponseDto> DurumGuncelleAsync(int sikayetId, string yeniDurum, string aciklama, int degistirenUserId);
        Task<SikayetResponseDto> AtaAsync(int sikayetId, int personelId);
        Task<bool> KullaniciSahibiMiAsync(int sikayetId, int userId);
        Task DestekleAsync(int sikayetId, int userId);
        Task DestekKaldirAsync(int sikayetId, int userId);
        Task<IEnumerable<DurumGecmisiDto>> GetDurumGecmisiAsync(int sikayetId);
    }
}