using System.ComponentModel.DataAnnotations;

namespace SikayetTakipAPI.Models.Entities
{
    public class Departman
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Ad { get; set; }

        [MaxLength(100)]
        public string Kategori { get; set; }

        // Navigasyon
        public ICollection<Sikayet> Sikayetler { get; set; }
    }
}