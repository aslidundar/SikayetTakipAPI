using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SikayetTakipAPI.Models.Entities
{
    public class DurumGecmisi
    {
        [Key]
        public int Id { get; set; }

        public int SikayetId { get; set; }
        [ForeignKey("SikayetId")]
        public Sikayet Sikayet { get; set; }

        [MaxLength(20)]
        public string EskiDurum { get; set; }

        [MaxLength(20)]
        public string YeniDurum { get; set; }

        [MaxLength(500)]
        public string Aciklama { get; set; }

        public int DegistirenUserId { get; set; }
        [ForeignKey("DegistirenUserId")]
        public User DegistirenUser { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}