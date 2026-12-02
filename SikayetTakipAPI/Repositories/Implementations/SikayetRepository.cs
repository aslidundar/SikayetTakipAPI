using Microsoft.EntityFrameworkCore;
using SikayetTakipAPI.Data;
using SikayetTakipAPI.Models.Entities;
using SikayetTakipAPI.Repositories.Interfaces;

namespace SikayetTakipAPI.Repositories.Implementations
{
    public class SikayetRepository : GenericRepository<Sikayet>, ISikayetRepository
    {
        public SikayetRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Sikayet>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(s => s.OlusturanUserId == userId)
                .Include(s => s.Departman)
                .ToListAsync();
        }

        public async Task<IEnumerable<Sikayet>> GetByPersonelIdAsync(int personelId)
        {
            return await _dbSet
                .Where(s => s.AtananPersonelId == personelId)
                .Include(s => s.Departman)
                .ToListAsync();
        }

        public async Task<IEnumerable<Sikayet>> GetByDurumAsync(string durum)
        {
            return await _dbSet
                .Where(s => s.Durum == durum)
                .Include(s => s.Departman)
                .ToListAsync();
        }

        public async Task<Sikayet> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(s => s.Departman)
                .Include(s => s.OlusturanUser)
                .Include(s => s.AtananPersonel)
                .Include(s => s.DurumGecmisleri)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<int> DestekSayisiAsync(int sikayetId)
        {
            return await _context.SikayetDestekler.CountAsync(d => d.SikayetId == sikayetId);
        }

        public async Task<bool> KullaniciDestekledimiAsync(int sikayetId, int userId)
        {
            return await _context.SikayetDestekler.AnyAsync(d => d.SikayetId == sikayetId && d.UserId == userId);
        }

        public async Task DestekEkleAsync(int sikayetId, int userId)
        {
            var zatenVarMi = await KullaniciDestekledimiAsync(sikayetId, userId);
            if (zatenVarMi) return;

            var destek = new SikayetDestek { SikayetId = sikayetId, UserId = userId };
            await _context.SikayetDestekler.AddAsync(destek);
            await _context.SaveChangesAsync();
        }

        public async Task DestekKaldirAsync(int sikayetId, int userId)
        {
            var destek = await _context.SikayetDestekler
                .FirstOrDefaultAsync(d => d.SikayetId == sikayetId && d.UserId == userId);

            if (destek != null)
            {
                _context.SikayetDestekler.Remove(destek);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<DurumGecmisi>> GetDurumGecmisiAsync(int sikayetId)
        {
            return await _context.DurumGecmisleri
                .Where(d => d.SikayetId == sikayetId)
                .Include(d => d.DegistirenUser)
                .OrderBy(d => d.Tarih)
                .ToListAsync();
        }
    }
}