using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Dto
{
    public class PersonelDto
    {
        [Required(ErrorMessage = "Personel adı ve soyadı zorunludur.")]
        [MaxLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Görev bilgisi zorunludur.")]
        [MaxLength(50)]
        public string Gorev { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Telefon { get; set; } = string.Empty;
    }
}