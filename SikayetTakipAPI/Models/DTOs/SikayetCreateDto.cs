namespace SikayetTakipAPI.Models.DTOs
{
    public class SikayetCreateDto
    {
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string Konum { get; set; }
        public double? Enlem { get; set; }
        public double? Boylam { get; set; }
        public int DepartmanId { get; set; }
    }
}