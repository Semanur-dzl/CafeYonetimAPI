using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeYonetimAPI.Models
{
    public class Siparis
    {
        [Key]
        public int SiparisId { get; set; }

        // Foreign Key 1: Masa tablosu
        public int MasaId { get; set; }
        public Masa? Masa { get; set; }

        // Foreign Key 2: Personel tablosu
        public int PersonelId { get; set; }
        public Personel? Personel { get; set; }

        public DateTime SiparisTarihi { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(30)]
        public string Durum { get; set; } = "Hazırlanıyor";

        [Column(TypeName = "decimal(10,2)")]
        public decimal ToplamTutar { get; set; }

        // İlişkili tablolar
        public ICollection<SiparisDetay>? SiparisDetaylari { get; set; }
        public Odeme? Odeme { get; set; }
    }
}