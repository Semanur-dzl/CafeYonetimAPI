using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Dto
{
    public class MenuUrunDto
    {
        [Required]
        public int MenuId { get; set; }

        [Required]
        public int UrunId { get; set; }

        [Range(1, 100, ErrorMessage = "Adet en az 1 olmalıdır.")]
        public int Adet { get; set; } = 1;
    }
}