using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KategorilerController : ControllerBase
    {
        private readonly IRepository<Kategori> _kategoriRepository;

        public KategorilerController(IRepository<Kategori> kategoriRepository)
        {
            _kategoriRepository = kategoriRepository;
        }

        // GET: api/Kategoriler (Tüm kategorileri listele)
        [HttpGet]
        public async Task<IActionResult> TumKategorileriGetir()
        {
            var kategoriler = await _kategoriRepository.GetAll().ToListAsync();
            return Ok(kategoriler); // 200 OK
        }

        // GET: api/Kategoriler/5 (ID ile kategori getir)
        [HttpGet("{id}")]
        public async Task<IActionResult> KategoriGetir(int id)
        {
            var kategori = await _kategoriRepository.GetByIdAsync(id);
            if (kategori == null)
            {
                return NotFound($"{id} numaralı kategori bulunamadı."); // 404 Not Found
            }
            return Ok(kategori); // 200 OK
        }

        // GET: api/Kategoriler/ara?isim=Sıcak (İsme göre arama)
        [HttpGet("ara")]
        public async Task<IActionResult> KategoriAra([FromQuery] string isim)
        {
            if (string.IsNullOrWhiteSpace(isim))
            {
                return BadRequest("Aranacak kelime boş olamaz."); // 400 Bad Request
            }

            var sonuclar = await _kategoriRepository
                .GetAll(k => k.KategoriAdi.ToLower().Contains(isim.ToLower()))
                .ToListAsync();

            return Ok(sonuclar); // 200 OK
        }

        // POST: api/Kategoriler (Yeni kategori ekle)
        [HttpPost]
        public async Task<IActionResult> KategoriEkle([FromBody] KategoriDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var yeniKategori = new Kategori
            {
                KategoriAdi = dto.KategoriAdi,
                Aciklama = dto.Aciklama,
                AktifMi = dto.AktifMi
            };

            await _kategoriRepository.AddAsync(yeniKategori);
            await _kategoriRepository.SaveAsync();

            return CreatedAtAction(nameof(KategoriGetir), new { id = yeniKategori.KategoriId }, yeniKategori); // 201 Created
        }

        // PUT: api/Kategoriler/5 (Mevcut kategoriyi güncelle)
        [HttpPut("{id}")]
        public async Task<IActionResult> KategoriGuncelle(int id, [FromBody] KategoriDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var mevcutKategori = await _kategoriRepository.GetByIdAsync(id);
            if (mevcutKategori == null)
            {
                return NotFound($"{id} numaralı kategori bulunamadı."); // 404 Not Found
            }

            mevcutKategori.KategoriAdi = dto.KategoriAdi;
            mevcutKategori.Aciklama = dto.Aciklama;
            mevcutKategori.AktifMi = dto.AktifMi;

            _kategoriRepository.Update(mevcutKategori);
            await _kategoriRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: api/Kategoriler/5 (Kategori sil)
        [HttpDelete("{id}")]
        public async Task<IActionResult> KategoriSil(int id)
        {
            var mevcutKategori = await _kategoriRepository.GetByIdAsync(id);
            if (mevcutKategori == null)
            {
                return NotFound($"{id} numaralı kategori bulunamadı."); // 404 Not Found
            }

            _kategoriRepository.Delete(mevcutKategori);
            await _kategoriRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }
    }
}