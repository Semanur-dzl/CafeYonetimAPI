using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoklarController : ControllerBase
    {
        private readonly IRepository<Stok> _stokRepository;
        private readonly IRepository<Urun> _urunRepository;

        public StoklarController(IRepository<Stok> stokRepository, IRepository<Urun> urunRepository)
        {
            _stokRepository = stokRepository;
            _urunRepository = urunRepository;
        }

        // GET: api/Stoklar (Tüm stokları ürün adıyla birlikte listele)
        [HttpGet]
        public async Task<IActionResult> TumStoklariGetir()
        {
            var stoklar = await _stokRepository.GetAll()
                .Include(s => s.Urun)
                .Select(s => new
                {
                    s.StokId,
                    s.UrunId,
                    UrunAdi = s.Urun != null ? s.Urun.UrunAdi : "",
                    s.Miktar,
                    s.SonGuncellemeTarihi
                })
                .ToListAsync();

            return Ok(stoklar); // 200 OK
        }

        // GET: api/Stoklar/5 (ID ile stok getir)
        [HttpGet("{id}")]
        public async Task<IActionResult> StokGetir(int id)
        {
            var stok = await _stokRepository.GetByIdAsync(id);
            if (stok == null)
            {
                return NotFound($"{id} numaralı stok kaydı bulunamadı."); // 404 Not Found
            }
            return Ok(stok); // 200 OK
        }

        // POST: api/Stoklar (Manuel stok kaydı ekle - mükerrer kontrolü ile)
        [HttpPost]
        public async Task<IActionResult> StokEkle([FromBody] StokDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var urun = await _urunRepository.GetByIdAsync(dto.UrunId);
            if (urun == null)
            {
                return BadRequest($"{dto.UrunId} numaralı ürün bulunamadı."); // 400 Bad Request
            }

            var mevcutStok = await _stokRepository.GetAsync(s => s.UrunId == dto.UrunId);
            if (mevcutStok != null)
            {
                return BadRequest($"{dto.UrunId} numaralı ürünün zaten bir stok kaydı mevcut. Güncellemek için PUT metodunu kullanın."); // 400 Bad Request
            }

            var yeniStok = new Stok
            {
                UrunId = dto.UrunId,
                Miktar = dto.Miktar,
                SonGuncellemeTarihi = DateTime.Now
            };

            await _stokRepository.AddAsync(yeniStok);
            await _stokRepository.SaveAsync();

            return CreatedAtAction(nameof(StokGetir), new { id = yeniStok.StokId }, yeniStok); // 201 Created
        }

        // PUT: api/Stoklar/5 (Stok miktarını güncelle)
        [HttpPut("{id}")]
        public async Task<IActionResult> StokGuncelle(int id, [FromBody] StokDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var mevcutStok = await _stokRepository.GetByIdAsync(id);
            if (mevcutStok == null)
            {
                return NotFound($"{id} numaralı stok kaydı bulunamadı."); // 404 Not Found
            }

            mevcutStok.UrunId = dto.UrunId;
            mevcutStok.Miktar = dto.Miktar;
            mevcutStok.SonGuncellemeTarihi = DateTime.Now;

            _stokRepository.Update(mevcutStok);
            await _stokRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: api/Stoklar/5 (Stok kaydını sil)
        [HttpDelete("{id}")]
        public async Task<IActionResult> StokSil(int id)
        {
            var mevcutStok = await _stokRepository.GetByIdAsync(id);
            if (mevcutStok == null)
            {
                return NotFound($"{id} numaralı stok kaydı bulunamadı."); // 404 Not Found
            }

            _stokRepository.Delete(mevcutStok);
            await _stokRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }
    }
}