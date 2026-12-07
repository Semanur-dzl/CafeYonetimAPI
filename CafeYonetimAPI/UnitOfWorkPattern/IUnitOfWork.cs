using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;

namespace CafeYonetimAPI.UnitOfWorkPattern
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Kategori> Kategoriler { get; }
        IRepository<Urun> Urunler { get; }
        IRepository<Stok> Stoklar { get; }
        IRepository<Menu> Menuler { get; }
        IRepository<MenuUrun> MenuUrunleri { get; }
        IRepository<Masa> Masalar { get; }
        IRepository<Personel> Personeller { get; }
        IRepository<Siparis> Siparisler { get; }
        IRepository<SiparisDetay> SiparisDetaylari { get; }
        IRepository<Odeme> Odemeler { get; }

        Task<int> SaveAsync();
    }
}