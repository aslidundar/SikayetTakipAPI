namespace SikayetTakipAPI.Models.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
    }
}