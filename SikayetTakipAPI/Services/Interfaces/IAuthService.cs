using SikayetTakipAPI.Models.DTOs;

namespace SikayetTakipAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> RegisterAsync(RegisterDto dto);
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
        Task<LoginResponseDto> KullaniciOlusturAsync(KullaniciOlusturDto dto);
    }
}