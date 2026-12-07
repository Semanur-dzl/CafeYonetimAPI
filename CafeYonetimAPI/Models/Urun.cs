using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeYonetimAPI.Models
{
    public class Urun
    {
        [Key]
        public int UrunId { get; set; }

        [Required]
        [MaxLength(150)]
        public string UrunAdi { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Fiyat { get; set; }

        [MaxLength(300)]
        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;

        // Foreign Key: Kategoriler tablosuna bağlanır
        public int KategoriId { get; set; }
        public Kategori? Kategori { get; set; }

        // İlişkili tablolar
        public Stok? Stok { get; set; }
        public ICollection<MenuUrun>? MenuUrunleri { get; set; }
        public ICollection<SiparisDetay>? SiparisDetaylari { get; set; }
    }
}