using SikayetTakipAPI.Models.DTOs;
using SikayetTakipAPI.Models.Entities;
using SikayetTakipAPI.Repositories.Interfaces;
using SikayetTakipAPI.Services.Interfaces;

namespace SikayetTakipAPI.Services.Implementations
{
    public class SikayetService : ISikayetService
    {
        private readonly ISikayetRepository _sikayetRepository;
        private readonly IGenericRepository<DurumGecmisi> _durumGecmisiRepository;
        private readonly IUserRepository _userRepository;

        public SikayetService(ISikayetRepository sikayetRepository, IGenericRepository<DurumGecmisi> durumGecmisiRepository, IUserRepository userRepository)
        {
            _sikayetRepository = sikayetRepository;
            _durumGecmisiRepository = durumGecmisiRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<SikayetResponseDto>> GetAllAsync()
        {
            var sikayetler = await _sikayetRepository.GetAllAsync();
            var sonuc = new List<SikayetResponseDto>();
            foreach (var s in sikayetler)
            {
                sonuc.Add(await MapToDtoAsync(s, null));
            }
            return sonuc;
        }

        public async Task<SikayetResponseDto> GetByIdAsync(int id, int? currentUserId = null)
        {
            var sikayet = await _sikayetRepository.GetByIdWithDetailsAsync(id);
            if (sikayet == null) return null;
            return await MapToDtoAsync(sikayet, currentUserId);
        }

        public async Task<IEnumerable<SikayetResponseDto>> GetByUserIdAsync(int userId)
        {
            var sikayetler = await _sikayetRepository.GetByUserIdAsync(userId);
            var sonuc = new List<SikayetResponseDto>();
            foreach (var s in sikayetler)
            {
                sonuc.Add(await MapToDtoAsync(s, userId));
            }
            return sonuc;
        }

        public async Task<IEnumerable<SikayetResponseDto>> GetByPersonelIdAsync(int personelId)
        {
            var sikayetler = await _sikayetRepository.GetByPersonelIdAsync(personelId);
            var sonuc = new List<SikayetResponseDto>();
            foreach (var s in sikayetler)
            {
                sonuc.Add(await MapToDtoAsync(s, null));
            }
            return sonuc;
        }

        public async Task<IEnumerable<SikayetResponseDto>> GetByDurumAsync(string durum)
        {
            var sikayetler = await _sikayetRepository.GetByDurumAsync(durum);
            var sonuc = new List<SikayetResponseDto>();
            foreach (var s in sikayetler)
            {
                sonuc.Add(await MapToDtoAsync(s, null));
            }
            return sonuc;
        }

        public async Task<SikayetResponseDto> CreateAsync(SikayetCreateDto dto, int olusturanUserId)
        {
            var sikayet = new Sikayet
            {
                Baslik = dto.Baslik,
                Aciklama = dto.Aciklama,
                Konum = dto.Konum,
                Enlem = dto.Enlem,
                Boylam = dto.Boylam,
                DepartmanId = dto.DepartmanId,
                OlusturanUserId = olusturanUserId,
                Durum = "Yeni"
            };

            await _sikayetRepository.AddAsync(sikayet);
            await _sikayetRepository.SaveChangesAsync();

            var eklenen = await _sikayetRepository.GetByIdWithDetailsAsync(sikayet.Id);
            return await MapToDtoAsync(eklenen, olusturanUserId);
        }

        public async Task<SikayetResponseDto> DurumGuncelleAsync(int sikayetId, string yeniDurum, string aciklama, int degistirenUserId)
        {
            var gecerliDurumlar = new[] { "Yeni", "Inceleniyor", "Cozuldu", "Kapatildi" };
            if (!gecerliDurumlar.Contains(yeniDurum))
                throw new Exception("Geçersiz durum değeri.");

            var sikayet = await _sikayetRepository.GetByIdAsync(sikayetId);
            if (sikayet == null)
                throw new Exception("Şikayet bulunamadı.");

            var eskiDurum = sikayet.Durum;
            sikayet.Durum = yeniDurum;
            sikayet.GuncellenmeTarihi = DateTime.Now;
            _sikayetRepository.Update(sikayet);

            var gecmis = new DurumGecmisi
            {
                SikayetId = sikayetId,
                EskiDurum = eskiDurum,
                YeniDurum = yeniDurum,
                Aciklama = aciklama,
                DegistirenUserId = degistirenUserId
            };
            await _durumGecmisiRepository.AddAsync(gecmis);

            await _sikayetRepository.SaveChangesAsync();

            var guncellenen = await _sikayetRepository.GetByIdWithDetailsAsync(sikayetId);
            return await MapToDtoAsync(guncellenen, degistirenUserId);
        }

        public async Task<IEnumerable<DurumGecmisiDto>> GetDurumGecmisiAsync(int sikayetId)
        {
            var gecmis = await _sikayetRepository.GetDurumGecmisiAsync(sikayetId);

            return gecmis.Select(g => new DurumGecmisiDto
            {
                EskiDurum = g.EskiDurum,
                YeniDurum = g.YeniDurum,
                Aciklama = g.Aciklama,
                DegistirenAdSoyad = g.DegistirenUser != null ? $"{g.DegistirenUser.Ad} {g.DegistirenUser.Soyad}" : "-",
                Tarih = g.Tarih
            });
        }

        public async Task<SikayetResponseDto> AtaAsync(int sikayetId, int personelId)
        {
            var sikayet = await _sikayetRepository.GetByIdAsync(sikayetId);
            if (sikayet == null)
                throw new Exception("Şikayet bulunamadı.");

            var personel = await _userRepository.GetByIdAsync(personelId);
            if (personel == null || personel.Rol != "Personel")
                throw new Exception("Geçersiz personel. Sadece Personel rolündeki kullanıcılar atanabilir.");

            sikayet.AtananPersonelId = personelId;
            sikayet.GuncellenmeTarihi = DateTime.Now;
            _sikayetRepository.Update(sikayet);
            await _sikayetRepository.SaveChangesAsync();

            var guncellenen = await _sikayetRepository.GetByIdWithDetailsAsync(sikayetId);
            return await MapToDtoAsync(guncellenen, null);
        }

        public async Task<bool> KullaniciSahibiMiAsync(int sikayetId, int userId)
        {
            var sikayet = await _sikayetRepository.GetByIdAsync(sikayetId);
            if (sikayet == null) return false;
            return sikayet.OlusturanUserId == userId;
        }

        public async Task DestekleAsync(int sikayetId, int userId)
        {
            var sikayet = await _sikayetRepository.GetByIdAsync(sikayetId);
            if (sikayet == null)
                throw new Exception("Şikayet bulunamadı.");

            await _sikayetRepository.DestekEkleAsync(sikayetId, userId);
        }

        public async Task DestekKaldirAsync(int sikayetId, int userId)
        {
            await _sikayetRepository.DestekKaldirAsync(sikayetId, userId);
        }

        private async Task<SikayetResponseDto> MapToDtoAsync(Sikayet s, int? mevcutUserId)
        {
            var destekSayisi = await _sikayetRepository.DestekSayisiAsync(s.Id);
            var kullaniciDestekledi = mevcutUserId.HasValue &&
                await _sikayetRepository.KullaniciDestekledimiAsync(s.Id, mevcutUserId.Value);

            return new SikayetResponseDto
            {
                Id = s.Id,
                Baslik = s.Baslik,
                Aciklama = s.Aciklama,
                Konum = s.Konum,
                Enlem = s.Enlem,
                Boylam = s.Boylam,
                Durum = s.Durum,
                DepartmanAdi = s.Departman?.Ad,
                OlusturanAdSoyad = s.OlusturanUser != null ? $"{s.OlusturanUser.Ad} {s.OlusturanUser.Soyad}" : null,
                AtananPersonelAdSoyad = s.AtananPersonel != null ? $"{s.AtananPersonel.Ad} {s.AtananPersonel.Soyad}" : null,
                OlusturmaTarihi = s.OlusturmaTarihi,
                GuncellenmeTarihi = s.GuncellenmeTarihi,
                DestekSayisi = destekSayisi,
                KullaniciDestekledi = kullaniciDestekledi
            };
        }
    }
}