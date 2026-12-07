using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenulerController : ControllerBase
    {
        private readonly IRepository<Menu> _menuRepository;

        public MenulerController(IRepository<Menu> menuRepository)
        {
            _menuRepository = menuRepository;
        }

        // GET: api/Menuler (Tüm menüleri içindeki ürünlerle birlikte listele)
        [HttpGet]
        public async Task<IActionResult> TumMenuleriGetir()
        {
            var menuler = await _menuRepository.GetAll()
                .Include(m => m.MenuUrunleri!)
                .ThenInclude(mu => mu.Urun)
                .Select(m => new
                {
                    m.MenuId,
                    m.MenuAdi,
                    m.MenuFiyati,
                    m.AktifMi,
                    Urunler = m.MenuUrunleri!.Select(mu => new
                    {
                        mu.MenuUrunId,
                        mu.UrunId,
                        UrunAdi = mu.Urun != null ? mu.Urun.UrunAdi : "",
                        mu.Adet
                    })
                })
                .ToListAsync();

            return Ok(menuler); // 200 OK
        }

        // GET: api/Menuler/5 (ID ile menü getir)
        [HttpGet("{id}")]
        public async Task<IActionResult> MenuGetir(int id)
        {
            var menu = await _menuRepository.GetByIdAsync(id);
            if (menu == null)
            {
                return NotFound($"{id} numaralı menü bulunamadı."); // 404 Not Found
            }
            return Ok(menu); // 200 OK
        }

        // GET: api/Menuler/ara?isim=Kahvaltı (İsme göre menü arama)
        [HttpGet("ara")]
        public async Task<IActionResult> MenuAra([FromQuery] string isim)
        {
            if (string.IsNullOrWhiteSpace(isim))
            {
                return BadRequest("Aranacak menü adı boş olamaz."); // 400 Bad Request
            }

            var sonuclar = await _menuRepository
                .GetAll(m => m.MenuAdi.ToLower().Contains(isim.ToLower()))
                .ToListAsync();

            return Ok(sonuclar); // 200 OK
        }

        // POST: api/Menuler (Yeni menü ekle)
        [HttpPost]
        public async Task<IActionResult> MenuEkle([FromBody] MenuDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var yeniMenu = new Menu
            {
                MenuAdi = dto.MenuAdi,
                MenuFiyati = dto.MenuFiyati,
                AktifMi = dto.AktifMi
            };

            await _menuRepository.AddAsync(yeniMenu);
            await _menuRepository.SaveAsync();

            return CreatedAtAction(nameof(MenuGetir), new { id = yeniMenu.MenuId }, yeniMenu); // 201 Created
        }

        // PUT: api/Menuler/5 (Mevcut menüyü güncelle)
        [HttpPut("{id}")]
        public async Task<IActionResult> MenuGuncelle(int id, [FromBody] MenuDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var mevcutMenu = await _menuRepository.GetByIdAsync(id);
            if (mevcutMenu == null)
            {
                return NotFound($"{id} numaralı menü bulunamadı."); // 404 Not Found
            }

            mevcutMenu.MenuAdi = dto.MenuAdi;
            mevcutMenu.MenuFiyati = dto.MenuFiyati;
            mevcutMenu.AktifMi = dto.AktifMi;

            _menuRepository.Update(mevcutMenu);
            await _menuRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: api/Menuler/5 (Menü sil)
        [HttpDelete("{id}")]
        public async Task<IActionResult> MenuSil(int id)
        {
            var mevcutMenu = await _menuRepository.GetByIdAsync(id);
            if (mevcutMenu == null)
            {
                return NotFound($"{id} numaralı menü bulunamadı."); // 404 Not Found
            }

            _menuRepository.Delete(mevcutMenu);
            await _menuRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }
    }
}