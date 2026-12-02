namespace SikayetTakipAPI.Models.DTOs
{
    public class SikayetResponseDto
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string Konum { get; set; }
        public double? Enlem { get; set; }
        public double? Boylam { get; set; }
        public string Durum { get; set; }
        public string DepartmanAdi { get; set; }
        public string OlusturanAdSoyad { get; set; }
        public string AtananPersonelAdSoyad { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime? GuncellenmeTarihi { get; set; }
        public int DestekSayisi { get; set; }
        public bool KullaniciDestekledi { get; set; }
    }
}