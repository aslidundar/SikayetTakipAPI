using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SikayetTakipAPI.Models.DTOs;
using SikayetTakipAPI.Repositories.Interfaces;
using SikayetTakipAPI.Services.Interfaces;

namespace SikayetTakipAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserRepository _userRepository;

        public AuthController(IAuthService authService, IUserRepository userRepository)
        {
            _authService = authService;
            _userRepository = userRepository;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                var result = await _authService.RegisterAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mesaj = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mesaj = ex.Message });
            }
        }

        [HttpGet("personel-listesi")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> PersonelListesi()
        {
            var personeller = await _userRepository.GetByRolAsync("Personel");

            var sonuc = personeller.Select(p => new
            {
                id = p.Id,
                adSoyad = $"{p.Ad} {p.Soyad}",
                email = p.Email
            });

            return Ok(sonuc);
        }
        [HttpPost("kullanici-olustur")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> KullaniciOlustur([FromBody] KullaniciOlusturDto dto)
        {
            try
            {
                var result = await _authService.KullaniciOlusturAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mesaj = ex.Message });
            }
        }
    }
        
}