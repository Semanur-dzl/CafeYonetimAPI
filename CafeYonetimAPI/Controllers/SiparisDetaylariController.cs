using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SiparisDetaylariController : ControllerBase
    {
        private readonly IRepository<SiparisDetay> _detayRepository;
        private readonly IRepository<Siparis> _siparisRepository;
        private readonly IRepository<Urun> _urunRepository;
        private readonly IRepository<Stok> _stokRepository;

        public SiparisDetaylariController(
            IRepository<SiparisDetay> detayRepository,
            IRepository<Siparis> siparisRepository,
            IRepository<Urun> urunRepository,
            IRepository<Stok> stokRepository)
        {
            _detayRepository = detayRepository;
            _siparisRepository = siparisRepository;
            _urunRepository = urunRepository;
            _stokRepository = stokRepository;
        }

        // GET: api/SiparisDetaylari (Tüm sipariş kalemlerini listele)
        [HttpGet]
        public async Task<IActionResult> TumDetaylariGetir()
        {
            var detaylar = await _detayRepository.GetAll()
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

            return Ok(detaylar); // 200 OK
        }

        // GET: api/SiparisDetaylari/5 (ID ile detay getir)
        [HttpGet("{id}")]
        public async Task<IActionResult> DetayGetir(int id)
        {
            var detay = await _detayRepository.GetByIdAsync(id);
            if (detay == null)
            {
                return NotFound($"{id} numaralı sipariş detayı bulunamadı."); // 404 Not Found
            }
            return Ok(detay); // 200 OK
        }

        // POST: api/SiparisDetaylari (Siparişe ürün ekle, stoktan düş, toplam tutarı güncelle)
        [HttpPost]
        public async Task<IActionResult> DetayEkle([FromBody] SiparisDetayDto dto)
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

            var urun = await _urunRepository.GetByIdAsync(dto.UrunId);
            if (urun == null)
            {
                return BadRequest($"{dto.UrunId} numaralı ürün bulunamadı."); // 400 Bad Request
            }

            // Stok kontrolü ve düşümü
            var stok = await _stokRepository.GetAsync(s => s.UrunId == dto.UrunId);
            if (stok != null)
            {
                if (stok.Miktar < dto.Adet)
                {
                    return BadRequest($"Yetersiz stok! Mevcut stok: {stok.Miktar}"); // 400 Bad Request
                }
                stok.Miktar -= dto.Adet;
                stok.SonGuncellemeTarihi = DateTime.Now;
                _stokRepository.Update(stok);
            }

            var yeniDetay = new SiparisDetay
            {
                SiparisId = dto.SiparisId,
                UrunId = dto.UrunId,
                Adet = dto.Adet,
                BirimFiyat = urun.Fiyat
            };

            await _detayRepository.AddAsync(yeniDetay);

            // Ana siparişin toplam tutarını otomatik artır
            siparis.ToplamTutar += urun.Fiyat * dto.Adet;
            _siparisRepository.Update(siparis);

            await _detayRepository.SaveAsync();

            return CreatedAtAction(nameof(DetayGetir), new { id = yeniDetay.SiparisDetayId }, yeniDetay); // 201 Created
        }

        // PUT: api/SiparisDetaylari/5 (Sipariş kalemini güncelle)
        [HttpPut("{id}")]
        public async Task<IActionResult> DetayGuncelle(int id, [FromBody] SiparisDetayDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var mevcutDetay = await _detayRepository.GetByIdAsync(id);
            if (mevcutDetay == null)
            {
                return NotFound($"{id} numaralı sipariş detayı bulunamadı."); // 404 Not Found
            }

            var urun = await _urunRepository.GetByIdAsync(dto.UrunId);
            if (urun == null)
            {
                return BadRequest($"{dto.UrunId} numaralı ürün bulunamadı."); // 400 Bad Request
            }

            var siparis = await _siparisRepository.GetByIdAsync(mevcutDetay.SiparisId);
            if (siparis != null)
            {
                // Eski ara toplamı çıkar, yeni ara toplamı ekle
                siparis.ToplamTutar -= mevcutDetay.Adet * mevcutDetay.BirimFiyat;
                siparis.ToplamTutar += dto.Adet * urun.Fiyat;
                _siparisRepository.Update(siparis);
            }

            mevcutDetay.SiparisId = dto.SiparisId;
            mevcutDetay.UrunId = dto.UrunId;
            mevcutDetay.Adet = dto.Adet;
            mevcutDetay.BirimFiyat = urun.Fiyat;

            _detayRepository.Update(mevcutDetay);
            await _detayRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: api/SiparisDetaylari/5 (Sipariş kalemini sil ve toplam tutardan düş)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DetaySil(int id)
        {
            var mevcutDetay = await _detayRepository.GetByIdAsync(id);
            if (mevcutDetay == null)
            {
                return NotFound($"{id} numaralı sipariş detayı bulunamadı."); // 404 Not Found
            }

            var siparis = await _siparisRepository.GetByIdAsync(mevcutDetay.SiparisId);
            if (siparis != null)
            {
                siparis.ToplamTutar -= mevcutDetay.Adet * mevcutDetay.BirimFiyat;
                if (siparis.ToplamTutar < 0) siparis.ToplamTutar = 0;
                _siparisRepository.Update(siparis);
            }

            _detayRepository.Delete(mevcutDetay);
            await _detayRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }
    }
}