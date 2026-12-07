using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Dto
{
    public class MasaDto
    {
        [Required(ErrorMessage = "Masa numarası zorunludur.")]
        [MaxLength(50)]
        public string MasaNumarasi { get; set; } = string.Empty;

        [Range(1, 30, ErrorMessage = "Kapasite 1 ile 30 arasında olmalıdır.")]
        public int Kapasite { get; set; }

        [Required]
        [MaxLength(30)]
        public string Durum { get; set; } = "Boş";
    }
}