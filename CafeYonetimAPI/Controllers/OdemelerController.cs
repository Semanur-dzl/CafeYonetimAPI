using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OdemelerController : ControllerBase
    {
        private readonly IRepository<Odeme> _odemeRepository;
        private readonly IRepository<Siparis> _siparisRepository;
        private readonly IRepository<Masa> _masaRepository;

        public OdemelerController(
            IRepository<Odeme> odemeRepository,
            IRepository<Siparis> siparisRepository,
            IRepository<Masa> masaRepository)
        {
            _odemeRepository = odemeRepository;
            _siparisRepository = siparisRepository;
            _masaRepository = masaRepository;
        }

        // GET: api/Odemeler (Tüm ödemeleri listele)
        [HttpGet]
        public async Task<IActionResult> TumOdemeleriGetir()
        {
            var odemeler = await _odemeRepository.GetAll().ToListAsync();
            return Ok(odemeler); // 200 OK
        }

        // GET: api/Odemeler/5 (ID ile ödeme getir)
        [HttpGet("{id}")]
        public async Task<IActionResult> OdemeGetir(int id)
        {
            var odeme = await _odemeRepository.GetByIdAsync(id);
            if (odeme == null)
            {
                return NotFound($"{id} numaralı ödeme kaydı bulunamadı."); // 404 Not Found
            }
            return Ok(odeme); // 200 OK
        }

        // POST: api/Odemeler (Ödeme al, siparişi 'Ödendi' ve masayı 'Boş' yap)
        [HttpPost]
        public async Task<IActionResult> OdemeAl([FromBody] OdemeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var siparis = await _siparisRepository.GetByIdAsync(dto.SiparisId);
            if (siparis == null)
            {
                return BadRequest($"{dto.SiparisId} numaralı sipariş bulunamadı."); // 400 Bad Request
            }

            var mevcutOdeme = await _odemeRepository.GetAsync(o => o.SiparisId == dto.SiparisId);
            if (mevcutOdeme != null)
            {
                return BadRequest($"{dto.SiparisId} numaralı siparişin ödemesi zaten alınmış."); // 400 Bad Request
            }

            var yeniOdeme = new Odeme
            {
                SiparisId = dto.SiparisId,
                OdemeTuru = dto.OdemeTuru,
                OdenenTutar = dto.OdenenTutar,
                OdemeTarihi = DateTime.Now
            };

            await _odemeRepository.AddAsync(yeniOdeme);

            // Siparişi kapat ve masayı tekrar boşalt
            siparis.Durum = "Ödendi";
            _siparisRepository.Update(siparis);

            var masa = await _masaRepository.GetByIdAsync(siparis.MasaId);
            if (masa != null)
            {
                masa.Durum = "Boş";
                _masaRepository.Update(masa);
            }

            await _odemeRepository.SaveAsync();

            return CreatedAtAction(nameof(OdemeGetir), new { id = yeniOdeme.OdemeId }, yeniOdeme); // 201 Created
        }

        // PUT: api/Odemeler/5 (Ödeme bilgisini güncelle)
        [HttpPut("{id}")]
        public async Task<IActionResult> OdemeGuncelle(int id, [FromBody] OdemeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var mevcutOdeme = await _odemeRepository.GetByIdAsync(id);
            if (mevcutOdeme == null)
            {
                return NotFound($"{id} numaralı ödeme kaydı bulunamadı."); // 404 Not Found
            }

            mevcutOdeme.SiparisId = dto.SiparisId;
            mevcutOdeme.OdemeTuru = dto.OdemeTuru;
            mevcutOdeme.OdenenTutar = dto.OdenenTutar;

            _odemeRepository.Update(mevcutOdeme);
            await _odemeRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: api/Odemeler/5 (Ödeme kaydını sil)
        [HttpDelete("{id}")]
        public async Task<IActionResult> OdemeSil(int id)
        {
            var mevcutOdeme = await _odemeRepository.GetByIdAsync(id);
            if (mevcutOdeme == null)
            {
                return NotFound($"{id} numaralı ödeme kaydı bulunamadı."); // 404 Not Found
            }

            _odemeRepository.Delete(mevcutOdeme);
            await _odemeRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }
    }
}