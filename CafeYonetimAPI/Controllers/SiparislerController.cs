using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.UnitOfWorkPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SiparislerController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public SiparislerController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> TumSiparisleriGetir()
        {
            var siparisler = await _unitOfWork.Siparisler.GetAll()
                .Include(s => s.Masa)
                .Include(s => s.Personel)
                .Include(s => s.SiparisDetaylari!)
                .ThenInclude(sd => sd.Urun)
                .Select(s => new
                {
                    s.SiparisId,
                    s.MasaId,
                    MasaNumarasi = s.Masa != null ? s.Masa.MasaNumarasi : "",
                    s.PersonelId,
                    PersonelAdi = s.Personel != null ? s.Personel.AdSoyad : "",
                    s.SiparisTarihi,
                    s.Durum,
                    s.ToplamTutar,
                    Detaylar = s.SiparisDetaylari!.Select(sd => new
                    {
                        sd.SiparisDetayId,
                        sd.UrunId,
                        UrunAdi = sd.Urun != null ? sd.Urun.UrunAdi : "",
                        sd.Adet,
                        sd.BirimFiyat
                    })
                })
                .ToListAsync();

            return Ok(siparisler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> SiparisGetir(int id)
        {
            var siparis = await _unitOfWork.Siparisler.GetByIdAsync(id);
            if (siparis == null)
                return NotFound($"{id} numaralı sipariş bulunamadı.");

            return Ok(siparis);
        }

        [HttpGet("durum")]
        public async Task<IActionResult> DurumaGoreSiparisler([FromQuery] string durum)
        {
            if (string.IsNullOrWhiteSpace(durum))
                return BadRequest("Durum bilgisi boş olamaz.");

            var siparisler = await _unitOfWork.Siparisler
                .GetAll(s => s.Durum.ToLower() == durum.ToLower())
                .ToListAsync();

            return Ok(siparisler);
        }

        [HttpPost]
        public async Task<IActionResult> SiparisOlustur([FromBody] SiparisDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var masa = await _unitOfWork.Masalar.GetByIdAsync(dto.MasaId);
            if (masa == null)
                return BadRequest($"{dto.MasaId} numaralı masa bulunamadı.");

            var personel = await _unitOfWork.Personeller.GetByIdAsync(dto.PersonelId);
            if (personel == null)
                return BadRequest($"{dto.PersonelId} numaralı personel bulunamadı.");

            var yeniSiparis = new Siparis
            {
                MasaId = dto.MasaId,
                PersonelId = dto.PersonelId,
                SiparisTarihi = DateTime.Now,
                Durum = dto.Durum,
                ToplamTutar = 0
            };

            await _unitOfWork.Siparisler.AddAsync(yeniSiparis);

            masa.Durum = "Dolu";
            _unitOfWork.Masalar.Update(masa);

            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(SiparisGetir), new { id = yeniSiparis.SiparisId }, yeniSiparis);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> SiparisGuncelle(int id, [FromBody] SiparisDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var mevcutSiparis = await _unitOfWork.Siparisler.GetByIdAsync(id);
            if (mevcutSiparis == null)
                return NotFound($"{id} numaralı sipariş bulunamadı.");

            mevcutSiparis.MasaId = dto.MasaId;
            mevcutSiparis.PersonelId = dto.PersonelId;
            mevcutSiparis.Durum = dto.Durum;

            _unitOfWork.Siparisler.Update(mevcutSiparis);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SiparisSil(int id)
        {
            var mevcutSiparis = await _unitOfWork.Siparisler.GetByIdAsync(id);
            if (mevcutSiparis == null)
                return NotFound($"{id} numaralı sipariş bulunamadı.");

            _unitOfWork.Siparisler.Delete(mevcutSiparis);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}