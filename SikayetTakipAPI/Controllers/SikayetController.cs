using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SikayetTakipAPI.Models.DTOs;
using SikayetTakipAPI.Services.Interfaces;
using System.Security.Claims;

namespace SikayetTakipAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SikayetController : ControllerBase
    {
        private readonly ISikayetService _sikayetService;

        public SikayetController(ISikayetService sikayetService)
        {
            _sikayetService = sikayetService;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Personel")]
        public async Task<IActionResult> GetAll()
        {
            var sikayetler = await _sikayetService.GetAllAsync();
            return Ok(sikayetler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetCurrentUserId();
            var sikayet = await _sikayetService.GetByIdAsync(id, userId);
            if (sikayet == null)
                return NotFound(new { mesaj = "Şikayet bulunamadı." });

            var kullaniciRol = User.FindFirst(ClaimTypes.Role)?.Value;
            if (kullaniciRol == "Vatandas")
            {
                var sahibiMi = await _sikayetService.KullaniciSahibiMiAsync(id, userId);
                if (!sahibiMi)
                    return Forbid();
            }

            return Ok(sikayet);
        }

        [HttpGet("kullanici/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var kullaniciRol = User.FindFirst(ClaimTypes.Role)?.Value;

            if (kullaniciRol == "Vatandas" && GetCurrentUserId() != userId)
            {
                return Forbid();
            }

            var sikayetler = await _sikayetService.GetByUserIdAsync(userId);
            return Ok(sikayetler);
        }

        [HttpGet("personel/{personelId}")]
        [Authorize(Roles = "SuperAdmin,Personel")]
        public async Task<IActionResult> GetByPersonelId(int personelId)
        {
            var sikayetler = await _sikayetService.GetByPersonelIdAsync(personelId);
            return Ok(sikayetler);
        }

        [HttpGet("durum/{durum}")]
        [Authorize(Roles = "SuperAdmin,Personel")]
        public async Task<IActionResult> GetByDurum(string durum)
        {
            var sikayetler = await _sikayetService.GetByDurumAsync(durum);
            return Ok(sikayetler);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SikayetCreateDto dto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var sonuc = await _sikayetService.CreateAsync(dto, userId);
                return Ok(sonuc);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mesaj = ex.Message });
            }
        }

        
        [HttpPut("{id}/durum")]
        [Authorize(Roles = "SuperAdmin,Personel")]
        public async Task<IActionResult> DurumGuncelle(int id, [FromBody] SikayetDurumGuncelleDto dto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var sonuc = await _sikayetService.DurumGuncelleAsync(id, dto.YeniDurum, dto.Aciklama, userId);
                return Ok(sonuc);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mesaj = ex.Message });
            }
        }

        [HttpPut("{id}/ata")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Ata(int id, [FromBody] SikayetAtaDto dto)
        {
            try
            {
                var sonuc = await _sikayetService.AtaAsync(id, dto.PersonelId);
                return Ok(sonuc);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mesaj = ex.Message });
            }
        }

        [HttpPost("{id}/destekle")]
        public async Task<IActionResult> Destekle(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _sikayetService.DestekleAsync(id, userId);
                return Ok(new { mesaj = "Şikayet desteklendi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mesaj = ex.Message });
            }
        }

        [HttpDelete("{id}/destekle")]
        public async Task<IActionResult> DestekKaldir(int id)
        {
            var userId = GetCurrentUserId();
            await _sikayetService.DestekKaldirAsync(id, userId);
            return Ok(new { mesaj = "Destek kaldırıldı." });
        }

        [HttpGet("{id}/gecmis")]
        public async Task<IActionResult> GetDurumGecmisi(int id)
        {
            var gecmis = await _sikayetService.GetDurumGecmisiAsync(id);
            return Ok(gecmis);
        }

        [HttpGet("istatistik")]
        [Authorize(Roles = "SuperAdmin,Personel")]
        public async Task<IActionResult> Istatistik()
        {
            var tumSikayetler = await _sikayetService.GetAllAsync();
            var liste = tumSikayetler.ToList();

            var durumDagilimi = liste
                .GroupBy(s => s.Durum)
                .Select(g => new { durum = g.Key, sayi = g.Count() })
                .ToList();

            var departmanDagilimi = liste
                .GroupBy(s => s.DepartmanAdi)
                .Select(g => new { departman = g.Key, sayi = g.Count() })
                .ToList();

            var sonSikayetler = liste
                .OrderByDescending(s => s.OlusturmaTarihi)
                .Take(5)
                .ToList();

            return Ok(new
            {
                toplamSikayet = liste.Count,
                durumDagilimi,
                departmanDagilimi,
                sonSikayetler
            });
        }
    }
}