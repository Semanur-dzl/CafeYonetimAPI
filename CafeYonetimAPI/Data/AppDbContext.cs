using CafeYonetimAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=DESKTOP-VJO5CIF\\SQLEXPRESS;Database=CafeYonetimDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        // 10 Veritabanı Tablomuz (DbSet Tanımlamaları)
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Stok> Stoklar { get; set; }
        public DbSet<Menu> Menuler { get; set; }
        public DbSet<MenuUrun> MenuUrunleri { get; set; }
        public DbSet<Masa> Masalar { get; set; }
        public DbSet<Personel> Personeller { get; set; }
        public DbSet<Siparis> Siparisler { get; set; }
        public DbSet<SiparisDetay> SiparisDetaylari { get; set; }
        public DbSet<Odeme> Odemeler { get; set; }
    }
}