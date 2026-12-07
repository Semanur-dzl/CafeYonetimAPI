using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeYonetimAPI.Models
{
    public class SiparisDetay
    {
        [Key]
        public int SiparisDetayId { get; set; }

        // Foreign Key 1: Siparis tablosu
        public int SiparisId { get; set; }
        public Siparis? Siparis { get; set; }

        // Foreign Key 2: Urun tablosu
        public int UrunId { get; set; }
        public Urun? Urun { get; set; }

        public int Adet { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal BirimFiyat { get; set; }
    }
}