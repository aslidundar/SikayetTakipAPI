namespace SikayetTakipAPI.Models.DTOs
{
    public class DurumGecmisiDto
    {
        public string EskiDurum { get; set; }
        public string YeniDurum { get; set; }
        public string Aciklama { get; set; }
        public string DegistirenAdSoyad { get; set; }
        public DateTime Tarih { get; set; }
    }
}