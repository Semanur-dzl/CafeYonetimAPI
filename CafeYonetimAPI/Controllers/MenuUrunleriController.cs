using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuUrunleriController : ControllerBase
    {
        private readonly IRepository<MenuUrun> _menuUrunRepository;
        private readonly IRepository<Menu> _menuRepository;
        private readonly IRepository<Urun> _urunRepository;

        public MenuUrunleriController(
            IRepository<MenuUrun> menuUrunRepository,
            IRepository<Menu> menuRepository,
            IRepository<Urun> urunRepository)
        {
            _menuUrunRepository = menuUrunRepository;
            _menuRepository = menuRepository;
            _urunRepository = urunRepository;
        }

        // GET: api/MenuUrunleri (Tüm menü-ürün eşleşmelerini listele)
        [HttpGet]
        public async Task<IActionResult> TumMenuUrunleriniGetir()
        {
            var liste = await _menuUrunRepository.GetAll()
                .Include(mu => mu.Menu)
                .Include(mu => mu.Urun)
                .Select(mu => new
                {
                    mu.MenuUrunId,
                    mu.MenuId,
                    MenuAdi = mu.Menu != null ? mu.Menu.MenuAdi : "",
                    mu.UrunId,
                    UrunAdi = mu.Urun != null ? mu.Urun.UrunAdi : "",
                    mu.Adet
                })
                .ToListAsync();

            return Ok(liste); // 200 OK
        }

        // GET: api/MenuUrunleri/5 (ID ile getir)
        [HttpGet("{id}")]
        public async Task<IActionResult> MenuUrunGetir(int id)
        {
            var kayit = await _menuUrunRepository.GetByIdAsync(id);
            if (kayit == null)
            {
                return NotFound($"{id} numaralı menü-ürün kaydı bulunamadı."); // 404 Not Found
            }
            return Ok(kayit); // 200 OK
        }

        // POST: api/MenuUrunleri (Bir menüye ürün ekle)
        [HttpPost]
        public async Task<IActionResult> MenuUrunEkle([FromBody] MenuUrunDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var menu = await _menuRepository.GetByIdAsync(dto.MenuId);
            if (menu == null)
            {
                return BadRequest($"{dto.MenuId} numaralı menü bulunamadı."); // 400 Bad Request
            }

            var urun = await _urunRepository.GetByIdAsync(dto.UrunId);
            if (urun == null)
            {
                return BadRequest($"{dto.UrunId} numaralı ürün bulunamadı."); // 400 Bad Request
            }

            var yeniMenuUrun = new MenuUrun
            {
                MenuId = dto.MenuId,
                UrunId = dto.UrunId,
                Adet = dto.Adet
            };

            await _menuUrunRepository.AddAsync(yeniMenuUrun);
            await _menuUrunRepository.SaveAsync();

            return CreatedAtAction(nameof(MenuUrunGetir), new { id = yeniMenuUrun.MenuUrunId }, yeniMenuUrun); // 201 Created
        }

        // PUT: api/MenuUrunleri/5 (Menüdeki ürün adedini/bilgisini güncelle)
        [HttpPut("{id}")]
        public async Task<IActionResult> MenuUrunGuncelle(int id, [FromBody] MenuUrunDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var mevcut = await _menuUrunRepository.GetByIdAsync(id);
            if (mevcut == null)
            {
                return NotFound($"{id} numaralı menü-ürün kaydı bulunamadı."); // 404 Not Found
            }

            mevcut.MenuId = dto.MenuId;
            mevcut.UrunId = dto.UrunId;
            mevcut.Adet = dto.Adet;

            _menuUrunRepository.Update(mevcut);
            await _menuUrunRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: api/MenuUrunleri/5 (Menüden ürünü çıkar)
        [HttpDelete("{id}")]
        public async Task<IActionResult> MenuUrunSil(int id)
        {
            var mevcut = await _menuUrunRepository.GetByIdAsync(id);
            if (mevcut == null)
            {
                return NotFound($"{id} numaralı menü-ürün kaydı bulunamadı."); // 404 Not Found
            }

            _menuUrunRepository.Delete(mevcut);
            await _menuUrunRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }
    }
}