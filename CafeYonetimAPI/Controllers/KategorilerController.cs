using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers 
{
    [Route("api/[controller]")] //Güncelledi
    [ApiController]
    public class KategorilerController : ControllerBase
    {
        private readonly IRepository<Kategori> _kategoriRepository;

        public KategorilerController(IRepository<Kategori> kategoriRepository)
        {
            _kategoriRepository = kategoriRepository;
        }

        
        [HttpGet]
        public async Task<IActionResult> TumKategorileriGetir()
        {
            var kategoriler = await _kategoriRepository.GetAll().ToListAsync();
            return Ok(kategoriler); 
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> KategoriGetir(int id)
        {
            var kategori = await _kategoriRepository.GetByIdAsync(id);
            if (kategori == null)
            {
                return NotFound($"{id} numaralı kategori bulunamadı."); 
            }
            return Ok(kategori); 
        }

        
        [HttpGet("ara")]
        public async Task<IActionResult> KategoriAra([FromQuery] string isim)
        {
            if (string.IsNullOrWhiteSpace(isim))
            {
                return BadRequest("Aranacak kelime boş olamaz."); 
            }

            var sonuclar = await _kategoriRepository
                .GetAll(k => k.KategoriAdi.ToLower().Contains(isim.ToLower()))
                .ToListAsync();

            return Ok(sonuclar); 
        }

        
        [HttpPost]
        public async Task<IActionResult> KategoriEkle([FromBody] KategoriDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }

            var yeniKategori = new Kategori
            {
                KategoriAdi = dto.KategoriAdi,
                Aciklama = dto.Aciklama,
                AktifMi = dto.AktifMi
            };

            await _kategoriRepository.AddAsync(yeniKategori);
            await _kategoriRepository.SaveAsync();

            return CreatedAtAction(nameof(KategoriGetir), new { id = yeniKategori.KategoriId }, yeniKategori); 
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> KategoriGuncelle(int id, [FromBody] KategoriDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }

            var mevcutKategori = await _kategoriRepository.GetByIdAsync(id);
            if (mevcutKategori == null)
            {
                return NotFound($"{id} numaralı kategori bulunamadı.");
            }

            mevcutKategori.KategoriAdi = dto.KategoriAdi;
            mevcutKategori.Aciklama = dto.Aciklama;
            mevcutKategori.AktifMi = dto.AktifMi;

            _kategoriRepository.Update(mevcutKategori);
            await _kategoriRepository.SaveAsync();

            return NoContent(); 
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> KategoriSil(int id)
        {
            var mevcutKategori = await _kategoriRepository.GetByIdAsync(id);
            if (mevcutKategori == null)
            {
                return NotFound($"{id} numaralı kategori bulunamadı."); 
            }

            _kategoriRepository.Delete(mevcutKategori);
            await _kategoriRepository.SaveAsync();

            return NoContent(); 
        }
    }
}