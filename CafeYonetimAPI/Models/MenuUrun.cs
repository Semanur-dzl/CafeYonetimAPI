using System.ComponentModel.DataAnnotations;

namespace CafeYonetimAPI.Models
{
    public class MenuUrun
    {
        [Key]
        public int MenuUrunId { get; set; }

        // Foreign Key 1: Menu tablosu
        public int MenuId { get; set; }
        public Menu? Menu { get; set; }

        // Foreign Key 2: Urun tablosu
        public int UrunId { get; set; }
        public Urun? Urun { get; set; }

        public int Adet { get; set; } = 1;
    }
}