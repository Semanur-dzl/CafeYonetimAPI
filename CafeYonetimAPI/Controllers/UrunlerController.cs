using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrunlerController : ControllerBase
    {
        private readonly IRepository<Urun> _urunRepository;
        private readonly IRepository<Kategori> _kategoriRepository;
        private readonly IRepository<Stok> _stokRepository;

        public UrunlerController(
            IRepository<Urun> urunRepository,
            IRepository<Kategori> kategoriRepository,
            IRepository<Stok> stokRepository)
        {
            _urunRepository = urunRepository;
            _kategoriRepository = kategoriRepository;
            _stokRepository = stokRepository;
        }

        // GET: api/Urunler (Tüm ürünleri kategori bilgisiyle birlikte listele)
        [HttpGet]
        public async Task<IActionResult> TumUrunleriGetir()
        {
            var urunler = await _urunRepository.GetAll()
                .Include(u => u.Kategori)
                .Select(u => new
                {
                    u.UrunId,
                    u.UrunAdi,
                    u.Fiyat,
                    u.Aciklama,
                    u.AktifMi,
                    u.KategoriId,
                    KategoriAdi = u.Kategori != null ? u.Kategori.KategoriAdi : ""
                })
                .ToListAsync();

            return Ok(urunler); // 200 OK
        }

        // GET: api/Urunler/5 (ID ile ürün getir)
        [HttpGet("{id}")]
        public async Task<IActionResult> UrunGetir(int id)
        {
            var urun = await _urunRepository.GetByIdAsync(id);
            if (urun == null)
            {
                return NotFound($"{id} numaralı ürün bulunamadı."); // 404 Not Found
            }
            return Ok(urun); // 200 OK
        }

        // GET: api/Urunler/ara?isim=Latte (İsme göre ürün arama)
        [HttpGet("ara")]
        public async Task<IActionResult> UrunAra([FromQuery] string isim)
        {
            if (string.IsNullOrWhiteSpace(isim))
            {
                return BadRequest("Aranacak ürün adı boş olamaz."); // 400 Bad Request
            }

            var urunler = await _urunRepository
                .GetAll(u => u.UrunAdi.ToLower().Contains(isim.ToLower()))
                .ToListAsync();

            return Ok(urunler); // 200 OK
        }

        // GET: api/Urunler/kategori/1 (Kategoriye göre ürünleri filtrele)
        [HttpGet("kategori/{kategoriId}")]
        public async Task<IActionResult> KategoriyeGoreUrunler(int kategoriId)
        {
            var urunler = await _urunRepository
                .GetAll(u => u.KategoriId == kategoriId)
                .ToListAsync();

            return Ok(urunler); // 200 OK
        }

        // POST: api/Urunler (Yeni ürün ekle ve otomatik stok kaydı oluştur)
        [HttpPost]
        public async Task<IActionResult> UrunEkle([FromBody] UrunDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var kategori = await _kategoriRepository.GetByIdAsync(dto.KategoriId);
            if (kategori == null)
            {
                return BadRequest($"{dto.KategoriId} numaralı kategori mevcut değil."); // 400 Bad Request
            }

            var yeniUrun = new Urun
            {
                UrunAdi = dto.UrunAdi,
                Fiyat = dto.Fiyat,
                Aciklama = dto.Aciklama,
                AktifMi = dto.AktifMi,
                KategoriId = dto.KategoriId
            };

            await _urunRepository.AddAsync(yeniUrun);
            await _urunRepository.SaveAsync();

            // Ürüne bağlı ilk stok kaydını otomatik oluştur
            var yeniStok = new Stok
            {
                UrunId = yeniUrun.UrunId,
                Miktar = dto.BaslangicStokMiktari,
                SonGuncellemeTarihi = DateTime.Now
            };

            await _stokRepository.AddAsync(yeniStok);
            await _stokRepository.SaveAsync();

            return CreatedAtAction(nameof(UrunGetir), new { id = yeniUrun.UrunId }, new
            {
                yeniUrun.UrunId,
                yeniUrun.UrunAdi,
                yeniUrun.Fiyat,
                yeniUrun.KategoriId,
                BaslangicStok = yeniStok.Miktar
            }); // 201 Created
        }

        // PUT: api/Urunler/5 (Mevcut ürünü güncelle)
        [HttpPut("{id}")]
        public async Task<IActionResult> UrunGuncelle(int id, [FromBody] UrunDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var mevcutUrun = await _urunRepository.GetByIdAsync(id);
            if (mevcutUrun == null)
            {
                return NotFound($"{id} numaralı ürün bulunamadı."); // 404 Not Found
            }

            mevcutUrun.UrunAdi = dto.UrunAdi;
            mevcutUrun.Fiyat = dto.Fiyat;
            mevcutUrun.Aciklama = dto.Aciklama;
            mevcutUrun.AktifMi = dto.AktifMi;
            mevcutUrun.KategoriId = dto.KategoriId;

            _urunRepository.Update(mevcutUrun);
            await _urunRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: api/Urunler/5 (Ürünü sil)
        [HttpDelete("{id}")]
        public async Task<IActionResult> UrunSil(int id)
        {
            var mevcutUrun = await _urunRepository.GetByIdAsync(id);
            if (mevcutUrun == null)
            {
                return NotFound($"{id} numaralı ürün bulunamadı."); // 404 Not Found
            }

            _urunRepository.Delete(mevcutUrun);
            await _urunRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }
    }
}