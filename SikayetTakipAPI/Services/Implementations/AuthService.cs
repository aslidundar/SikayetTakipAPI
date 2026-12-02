using SikayetTakipAPI.Helpers;
using SikayetTakipAPI.Models.DTOs;
using SikayetTakipAPI.Models.Entities;
using SikayetTakipAPI.Repositories.Interfaces;
using SikayetTakipAPI.Services.Interfaces;

namespace SikayetTakipAPI.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtHelper _jwtHelper;

        public AuthService(IUserRepository userRepository, JwtHelper jwtHelper)
        {
            _userRepository = userRepository;
            _jwtHelper = jwtHelper;
        }

        public async Task<LoginResponseDto> RegisterAsync(RegisterDto dto)
        {
            // Email zaten kayıtlı mı kontrol et
            var mevcutUser = await _userRepository.GetByEmailAsync(dto.Email);
            if (mevcutUser != null)
            {
                throw new Exception("Bu email adresi zaten kayıtlı.");
            }

            var yeniUser = new User
            {
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                Email = dto.Email,
                SifreHash = BCrypt.Net.BCrypt.HashPassword(dto.Sifre),
                Rol = "Vatandas" // Güvenlik: herkese açık register her zaman Vatandaş oluşturur
            };

            await _userRepository.AddAsync(yeniUser);
            await _userRepository.SaveChangesAsync();

            var token = _jwtHelper.GenerateToken(yeniUser.Id, yeniUser.Email, yeniUser.Rol, $"{yeniUser.Ad} {yeniUser.Soyad}");

            return new LoginResponseDto
            {
                Token = token,
                Ad = yeniUser.Ad,
                Soyad = yeniUser.Soyad,
                Email = yeniUser.Email,
                Rol = yeniUser.Rol
            };
        }
        public async Task<LoginResponseDto> KullaniciOlusturAsync(KullaniciOlusturDto dto)
        {
            var mevcutUser = await _userRepository.GetByEmailAsync(dto.Email);
            if (mevcutUser != null)
            {
                throw new Exception("Bu email adresi zaten kayıtlı.");
            }

            if (dto.Rol != "SuperAdmin" && dto.Rol != "Personel")
            {
                throw new Exception("Geçersiz rol. Sadece SuperAdmin veya Personel oluşturulabilir.");
            }

            var yeniUser = new User
            {
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                Email = dto.Email,
                SifreHash = BCrypt.Net.BCrypt.HashPassword(dto.Sifre),
                Rol = dto.Rol
            };

            await _userRepository.AddAsync(yeniUser);
            await _userRepository.SaveChangesAsync();

            var token = _jwtHelper.GenerateToken(yeniUser.Id, yeniUser.Email, yeniUser.Rol, $"{yeniUser.Ad} {yeniUser.Soyad}");

            return new LoginResponseDto
            {
                Token = token,
                Ad = yeniUser.Ad,
                Soyad = yeniUser.Soyad,
                Email = yeniUser.Email,
                Rol = yeniUser.Rol
            };
        }
        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
            {
                throw new Exception("Email veya şifre hatalı.");
            }

            bool sifreDogruMu = BCrypt.Net.BCrypt.Verify(dto.Sifre, user.SifreHash);
            if (!sifreDogruMu)
            {
                throw new Exception("Email veya şifre hatalı.");
            }

            var token = _jwtHelper.GenerateToken(user.Id, user.Email, user.Rol, $"{user.Ad} {user.Soyad}");

            return new LoginResponseDto
            {
                Token = token,
                Ad = user.Ad,
                Soyad = user.Soyad,
                Email = user.Email,
                Rol = user.Rol
            };
        }
    }
}