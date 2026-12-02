using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SikayetTakipAPI.Models.Entities
{
    public class SikayetDestek
    {
        [Key]
        public int Id { get; set; }

        public int SikayetId { get; set; }
        [ForeignKey("SikayetId")]
        public Sikayet Sikayet { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}