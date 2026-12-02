using System.ComponentModel.DataAnnotations;

namespace SikayetTakipAPI.Models.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Ad { get; set; }

        [Required]
        [MaxLength(50)]
        public string Soyad { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public string SifreHash { get; set; }

        [Required]
        [MaxLength(20)]
        public string Rol { get; set; } // "SuperAdmin", "Personel", "Vatandas"

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigasyon
        public ICollection<Sikayet> OlusturulanSikayetler { get; set; }
        public ICollection<Sikayet> AtananSikayetler { get; set; }
    }
}