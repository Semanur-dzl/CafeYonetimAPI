using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Dto
{
    public class KategoriDto
    {
        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [MaxLength(100)]
        public string KategoriAdi { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Aciklama { get; set; }

        public bool AktifMi { get; set; } = true;
    }
}