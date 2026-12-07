using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CafeYonetimAPI.Models
{
    public class Menu
    {
        [Key]
        public int MenuId { get; set; }

        [Required]
        [MaxLength(150)]
        public string MenuAdi { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal MenuFiyati { get; set; }

        public bool AktifMi { get; set; } = true;

        // Bir menüde birden fazla ürün kalemi bulunabilir
        public ICollection<MenuUrun>? MenuUrunleri { get; set; }
    }
}