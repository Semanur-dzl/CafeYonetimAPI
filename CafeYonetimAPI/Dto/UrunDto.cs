using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Dto
{
    public class UrunDto
    {
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [MaxLength(150)]
        public string UrunAdi { get; set; } = string.Empty;

        [Range(0.01, 100000, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
        public decimal Fiyat { get; set; }

        [MaxLength(300)]
        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;

        [Required]
        public int KategoriId { get; set; }

        // Ürün ilk eklenirken başlangıç stok miktarını da girebilelim
        public int BaslangicStokMiktari { get; set; } = 10;
    }
}