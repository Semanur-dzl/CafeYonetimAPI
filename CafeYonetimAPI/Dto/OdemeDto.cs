using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Dto
{
    public class OdemeDto
    {
        [Required]
        public int SiparisId { get; set; }

        [Required]
        [MaxLength(50)]
        public string OdemeTuru { get; set; } = "Nakit";

        [Range(0.01, 100000, ErrorMessage = "Ödenen tutar 0'dan büyük olmalıdır.")]
        public decimal OdenenTutar { get; set; }
    }
}