using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Dto
{
    public class SiparisDto
    {
        [Required]
        public int MasaId { get; set; }

        [Required]
        public int PersonelId { get; set; }

        [MaxLength(30)]
        public string Durum { get; set; } = "Hazırlanıyor";
    }
}