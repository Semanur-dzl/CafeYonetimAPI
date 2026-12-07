using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeYonetimAPI.Models
{
    public class Odeme
    {
        [Key]
        public int OdemeId { get; set; }

        // Foreign Key: Siparis tablosu ile 1-1 ilişki
        public int SiparisId { get; set; }
        public Siparis? Siparis { get; set; }

        [Required]
        [MaxLength(50)]
        public string OdemeTuru { get; set; } = "Nakit";

        [Column(TypeName = "decimal(10,2)")]
        public decimal OdenenTutar { get; set; }

        public DateTime OdemeTarihi { get; set; } = DateTime.Now;
    }
}