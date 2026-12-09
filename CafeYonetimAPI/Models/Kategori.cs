using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Models
{
    public class Kategori
    {
        [Key]
        public int KategoriId { get; set; }

        [Required]
        [MaxLength(100)]
        public string KategoriAdi { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;

        
        public ICollection<Urun>? Urunler { get; set; }
    }
}