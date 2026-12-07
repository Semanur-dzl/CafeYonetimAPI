using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.UnitOfWorkPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SiparisDetaylariController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public SiparisDetaylariController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> TumDetaylariGetir()
        {
            var detaylar = await _unitOfWork.SiparisDetaylari.GetAll()
                .Include(sd => sd.Urun)
                .Select(sd => new
                {
                    sd.SiparisDetayId,
                    sd.SiparisId,
                    sd.UrunId,
                    UrunAdi = sd.Urun != null ? sd.Urun.UrunAdi : "",
                    sd.Adet,
                    sd.BirimFiyat,
                    AraToplam = sd.Adet * sd.BirimFiyat
                })
                .ToListAsync();

            return Ok(detaylar);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> DetayGetir(int id)
        {
            var detay = await _unitOfWork.SiparisDetaylari.GetByIdAsync(id);
            if (detay == null)
                return NotFound($"{id} numaralı sipariş detayı bulunamadı.");

            return Ok(detay);
        }

        [HttpPost]
        public async Task<IActionResult> DetayEkle([FromBody] SiparisDetayDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var siparis = await _unitOfWork.Siparisler.GetByIdAsync(dto.SiparisId);
            if (siparis == null)
                return BadRequest($"{dto.SiparisId} numaralı sipariş bulunamadı.");

            var urun = await _unitOfWork.Urunler.GetByIdAsync(dto.UrunId);
            if (urun == null)
                return BadRequest($"{dto.UrunId} numaralı ürün bulunamadı.");

            var stok = await _unitOfWork.Stoklar.GetAsync(s => s.UrunId == dto.UrunId);
            if (stok != null)
            {
                if (stok.Miktar < dto.Adet)
                    return BadRequest($"Yetersiz stok! Mevcut stok: {stok.Miktar}");

                stok.Miktar -= dto.Adet;
                stok.SonGuncellemeTarihi = DateTime.Now;
                _unitOfWork.Stoklar.Update(stok);
            }

            var yeniDetay = new SiparisDetay
            {
                SiparisId = dto.SiparisId,
                UrunId = dto.UrunId,
                Adet = dto.Adet,
                BirimFiyat = urun.Fiyat
            };

            await _unitOfWork.SiparisDetaylari.AddAsync(yeniDetay);

            siparis.ToplamTutar += urun.Fiyat * dto.Adet;
            _unitOfWork.Siparisler.Update(siparis);

            await _unitOfWork.SaveAsync();

            return CreatedAtAction(nameof(DetayGetir), new { id = yeniDetay.SiparisDetayId }, yeniDetay);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> DetayGuncelle(int id, [FromBody] SiparisDetayDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var mevcutDetay = await _unitOfWork.SiparisDetaylari.GetByIdAsync(id);
            if (mevcutDetay == null)
                return NotFound($"{id} numaralı sipariş detayı bulunamadı.");

            var urun = await _unitOfWork.Urunler.GetByIdAsync(dto.UrunId);
            if (urun == null)
                return BadRequest($"{dto.UrunId} numaralı ürün bulunamadı.");

            var siparis = await _unitOfWork.Siparisler.GetByIdAsync(mevcutDetay.SiparisId);
            if (siparis != null)
            {
                siparis.ToplamTutar -= mevcutDetay.Adet * mevcutDetay.BirimFiyat;
                siparis.ToplamTutar += dto.Adet * urun.Fiyat;
                _unitOfWork.Siparisler.Update(siparis);
            }

            mevcutDetay.SiparisId = dto.SiparisId;
            mevcutDetay.UrunId = dto.UrunId;
            mevcutDetay.Adet = dto.Adet;
            mevcutDetay.BirimFiyat = urun.Fiyat;

            _unitOfWork.SiparisDetaylari.Update(mevcutDetay);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DetaySil(int id)
        {
            var mevcutDetay = await _unitOfWork.SiparisDetaylari.GetByIdAsync(id);
            if (mevcutDetay == null)
                return NotFound($"{id} numaralı sipariş detayı bulunamadı.");

            var siparis = await _unitOfWork.Siparisler.GetByIdAsync(mevcutDetay.SiparisId);
            if (siparis != null)
            {
                siparis.ToplamTutar -= mevcutDetay.Adet * mevcutDetay.BirimFiyat;
                if (siparis.ToplamTutar < 0) siparis.ToplamTutar = 0;
                _unitOfWork.Siparisler.Update(siparis);
            }

            _unitOfWork.SiparisDetaylari.Delete(mevcutDetay);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }
    }
}