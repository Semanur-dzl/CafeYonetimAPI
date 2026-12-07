using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Models
{
    public class Masa
    {
        [Key]
        public int MasaId { get; set; }

        [Required]
        [MaxLength(50)]
        public string MasaNumarasi { get; set; } = string.Empty;

        public int Kapasite { get; set; }

        [Required]
        [MaxLength(30)]
        public string Durum { get; set; } = "Boş";

        // Bir masaya farklı zamanlarda birden fazla sipariş açılabilir (1-N İlişki)
        public ICollection<Siparis>? Siparisler { get; set; }
    }
}