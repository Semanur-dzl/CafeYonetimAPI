using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Dto
{
    public class StokDto
    {
        [Required]
        public int UrunId { get; set; }

        [Range(0, 100000, ErrorMessage = "Stok miktarı negatif olamaz.")]
        public int Miktar { get; set; }
    }
}