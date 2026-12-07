using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Dto
{
    public class MenuDto
    {
        [Required(ErrorMessage = "Menü adı zorunludur.")]
        [MaxLength(150)]
        public string MenuAdi { get; set; } = string.Empty;

        [Range(0.01, 100000, ErrorMessage = "Menü fiyatı 0'dan büyük olmalıdır.")]
        public decimal MenuFiyati { get; set; }

        public bool AktifMi { get; set; } = true;
    }
}