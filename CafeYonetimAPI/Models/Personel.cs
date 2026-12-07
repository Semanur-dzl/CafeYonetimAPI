using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Models
{
    public class Personel
    {
        [Key]
        public int PersonelId { get; set; }

        [Required]
        [MaxLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Gorev { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Telefon { get; set; } = string.Empty;

        // Bir personel birden fazla sipariş alabilir (1-N İlişki)
        public ICollection<Siparis>? Siparisler { get; set; }
    }
}