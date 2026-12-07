using CafeYonetimAPI.Data;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;

namespace CafeYonetimAPI.UnitOfWorkPattern
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IRepository<Kategori> Kategoriler { get; }
        public IRepository<Urun> Urunler { get; }
        public IRepository<Stok> Stoklar { get; }
        public IRepository<Menu> Menuler { get; }
        public IRepository<MenuUrun> MenuUrunleri { get; }
        public IRepository<Masa> Masalar { get; }
        public IRepository<Personel> Personeller { get; }
        public IRepository<Siparis> Siparisler { get; }
        public IRepository<SiparisDetay> SiparisDetaylari { get; }
        public IRepository<Odeme> Odemeler { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Kategoriler = new Repository<Kategori>(_context);
            Urunler = new Repository<Urun>(_context);
            Stoklar = new Repository<Stok>(_context);
            Menuler = new Repository<Menu>(_context);
            MenuUrunleri = new Repository<MenuUrun>(_context);
            Masalar = new Repository<Masa>(_context);
            Personeller = new Repository<Personel>(_context);
            Siparisler = new Repository<Siparis>(_context);
            SiparisDetaylari = new Repository<SiparisDetay>(_context);
            Odemeler = new Repository<Odeme>(_context);
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}