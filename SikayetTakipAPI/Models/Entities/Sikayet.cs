using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SikayetTakipAPI.Models.Entities
{
    public class Sikayet
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Baslik { get; set; }

        [Required]
        public string Aciklama { get; set; }

        [MaxLength(200)]
        public string Konum { get; set; }

        public double? Enlem { get; set; }
        public double? Boylam { get; set; }

        [Required]
        [MaxLength(20)]
        public string Durum { get; set; } = "Yeni";

        public int DepartmanId { get; set; }
        [ForeignKey("DepartmanId")]
        public Departman Departman { get; set; }

        public int OlusturanUserId { get; set; }
        [ForeignKey("OlusturanUserId")]
        public User OlusturanUser { get; set; }

        public int? AtananPersonelId { get; set; }
        [ForeignKey("AtananPersonelId")]
        public User AtananPersonel { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime? GuncellenmeTarihi { get; set; }

        // Navigasyon
        public ICollection<DurumGecmisi> DurumGecmisleri { get; set; }
    }
}