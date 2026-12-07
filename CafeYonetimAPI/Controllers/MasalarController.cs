using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasalarController : ControllerBase
    {
        private readonly IRepository<Masa> _masaRepository;

        public MasalarController(IRepository<Masa> masaRepository)
        {
            _masaRepository = masaRepository;
        }

        // GET: api/Masalar (Tüm masaları listele)
        [HttpGet]
        public async Task<IActionResult> TumMasalariGetir()
        {
            var masalar = await _masaRepository.GetAll().ToListAsync();
            return Ok(masalar); // 200 OK
        }

        // GET: api/Masalar/5 (ID ile masa getir)
        [HttpGet("{id}")]
        public async Task<IActionResult> MasaGetir(int id)
        {
            var masa = await _masaRepository.GetByIdAsync(id);
            if (masa == null)
            {
                return NotFound($"{id} numaralı masa bulunamadı."); // 404 Not Found
            }
            return Ok(masa); // 200 OK
        }

        // GET: api/Masalar/durum?durum=Boş (Duruma göre masaları filtrele: Boş, Dolu, Rezerve)
        [HttpGet("durum")]
        public async Task<IActionResult> DurumaGoreMasalar([FromQuery] string durum)
        {
            if (string.IsNullOrWhiteSpace(durum))
            {
                return BadRequest("Durum bilgisi boş olamaz."); // 400 Bad Request
            }

            var masalar = await _masaRepository
                .GetAll(m => m.Durum.ToLower() == durum.ToLower())
                .ToListAsync();

            return Ok(masalar); // 200 OK
        }

        // POST: api/Masalar (Yeni masa ekle)
        [HttpPost]
        public async Task<IActionResult> MasaEkle([FromBody] MasaDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var yeniMasa = new Masa
            {
                MasaNumarasi = dto.MasaNumarasi,
                Kapasite = dto.Kapasite,
                Durum = dto.Durum
            };

            await _masaRepository.AddAsync(yeniMasa);
            await _masaRepository.SaveAsync();

            return CreatedAtAction(nameof(MasaGetir), new { id = yeniMasa.MasaId }, yeniMasa); // 201 Created
        }

        // PUT: api/Masalar/5 (Mevcut masayı güncelle)
        [HttpPut("{id}")]
        public async Task<IActionResult> MasaGuncelle(int id, [FromBody] MasaDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var mevcutMasa = await _masaRepository.GetByIdAsync(id);
            if (mevcutMasa == null)
            {
                return NotFound($"{id} numaralı masa bulunamadı."); // 404 Not Found
            }

            mevcutMasa.MasaNumarasi = dto.MasaNumarasi;
            mevcutMasa.Kapasite = dto.Kapasite;
            mevcutMasa.Durum = dto.Durum;

            _masaRepository.Update(mevcutMasa);
            await _masaRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: api/Masalar/5 (Masayı sil)
        [HttpDelete("{id}")]
        public async Task<IActionResult> MasaSil(int id)
        {
            var mevcutMasa = await _masaRepository.GetByIdAsync(id);
            if (mevcutMasa == null)
            {
                return NotFound($"{id} numaralı masa bulunamadı."); // 404 Not Found
            }

            _masaRepository.Delete(mevcutMasa);
            await _masaRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }
    }
}