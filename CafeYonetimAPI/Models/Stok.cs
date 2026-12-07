using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Models
{
    public class Stok
    {
        [Key]
        public int StokId { get; set; }

        // Foreign Key: Urunler tablosu ile 1-1 ilişki
        public int UrunId { get; set; }
        public Urun? Urun { get; set; }

        public int Miktar { get; set; }

        public DateTime SonGuncellemeTarihi { get; set; } = DateTime.Now;
    }
}