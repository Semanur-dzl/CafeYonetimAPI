using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.UnitOfWorkPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OdemelerController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public OdemelerController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> TumOdemeleriGetir()
        {
            var odemeler = await _unitOfWork.Odemeler.GetAll().ToListAsync();
            return Ok(odemeler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> OdemeGetir(int id)
        {
            var odeme = await _unitOfWork.Odemeler.GetByIdAsync(id);
            if (odeme == null)
                return NotFound($"{id} numaralı ödeme kaydı bulunamadı.");

            return Ok(odeme);
        }

        [HttpPost]
        public async Task<IActionResult> OdemeAl([FromBody] OdemeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var siparis = await _unitOfWork.Siparisler.GetByIdAsync(dto.SiparisId);
            if (siparis == null)
                return BadRequest($"{dto.SiparisId} numaralı sipariş bulunamadı.");

            var mevcutOdeme = await _unitOfWork.Odemeler.GetAsync(o => o.SiparisId == dto.SiparisId);
            if (mevcutOdeme != null)
                return BadRequest($"{dto.SiparisId} numaralı siparişin ödemesi zaten alınmış.");

            var yeniOdeme = new Odeme
            {
                SiparisId = dto.SiparisId,
                OdemeTuru = dto.OdemeTuru,
                OdenenTutar = dto.OdenenTutar,
                OdemeTarihi = DateTime.Now
            };

            await _unitOfWork.Odemeler.AddAsync(yeniOdeme);

            siparis.Durum = "Ödendi";
            _unitOfWork.Siparisler.Update(siparis);

            var masa = await _unitOfWork.Masalar.GetByIdAsync(siparis.MasaId);
            if (masa != null)
            {
                masa.Durum = "Boş";
                _unitOfWork.Masalar.Update(masa);
            }

            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(OdemeGetir), new { id = yeniOdeme.OdemeId }, yeniOdeme);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> OdemeGuncelle(int id, [FromBody] OdemeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var mevcutOdeme = await _unitOfWork.Odemeler.GetByIdAsync(id);
            if (mevcutOdeme == null)
                return NotFound($"{id} numaralı ödeme kaydı bulunamadı.");

            mevcutOdeme.SiparisId = dto.SiparisId;
            mevcutOdeme.OdemeTuru = dto.OdemeTuru;
            mevcutOdeme.OdenenTutar = dto.OdenenTutar;

            _unitOfWork.Odemeler.Update(mevcutOdeme);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> OdemeSil(int id)
        {
            var mevcutOdeme = await _unitOfWork.Odemeler.GetByIdAsync(id);
            if (mevcutOdeme == null)
                return NotFound($"{id} numaralı ödeme kaydı bulunamadı.");

            _unitOfWork.Odemeler.Delete(mevcutOdeme);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}