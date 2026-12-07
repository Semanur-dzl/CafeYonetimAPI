using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SiparislerController : ControllerBase
    {
        private readonly IRepository<Siparis> _siparisRepository;
        private readonly IRepository<Masa> _masaRepository;
        private readonly IRepository<Personel> _personelRepository;

        public SiparislerController(
            IRepository<Siparis> siparisRepository,
            IRepository<Masa> masaRepository,
            IRepository<Personel> personelRepository)
        {
            _siparisRepository = siparisRepository;
            _masaRepository = masaRepository;
            _personelRepository = personelRepository;
        }

        // GET: api/Siparisler (Tüm siparişleri masa, personel ve detaylarıyla listele)
        [HttpGet]
        public async Task<IActionResult> TumSiparisleriGetir()
        {
            var siparisler = await _siparisRepository.GetAll()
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

            return Ok(siparisler); // 200 OK
        }

        // GET: api/Siparisler/5 (ID ile sipariş getir)
        [HttpGet("{id}")]
        public async Task<IActionResult> SiparisGetir(int id)
        {
            var siparis = await _siparisRepository.GetByIdAsync(id);
            if (siparis == null)
            {
                return NotFound($"{id} numaralı sipariş bulunamadı."); // 404 Not Found
            }
            return Ok(siparis); // 200 OK
        }

        // GET: api/Siparisler/durum?durum=Hazırlanıyor (Duruma göre filtrele)
        [HttpGet("durum")]
        public async Task<IActionResult> DurumaGoreSiparisler([FromQuery] string durum)
        {
            if (string.IsNullOrWhiteSpace(durum))
            {
                return BadRequest("Durum bilgisi boş olamaz."); // 400 Bad Request
            }

            var siparisler = await _siparisRepository
                .GetAll(s => s.Durum.ToLower() == durum.ToLower())
                .ToListAsync();

            return Ok(siparisler); // 200 OK
        }

        // POST: api/Siparisler (Yeni sipariş aç ve masayı 'Dolu' yap)
        [HttpPost]
        public async Task<IActionResult> SiparisOlustur([FromBody] SiparisDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var masa = await _masaRepository.GetByIdAsync(dto.MasaId);
            if (masa == null)
            {
                return BadRequest($"{dto.MasaId} numaralı masa bulunamadı."); // 400 Bad Request
            }

            var personel = await _personelRepository.GetByIdAsync(dto.PersonelId);
            if (personel == null)
            {
                return BadRequest($"{dto.PersonelId} numaralı personel bulunamadı."); // 400 Bad Request
            }

            var yeniSiparis = new Siparis
            {
                MasaId = dto.MasaId,
                PersonelId = dto.PersonelId,
                SiparisTarihi = DateTime.Now,
                Durum = dto.Durum,
                ToplamTutar = 0
            };

            await _siparisRepository.AddAsync(yeniSiparis);
            await _siparisRepository.SaveAsync();

            // Masanın durumunu otomatik 'Dolu' olarak güncelle
            masa.Durum = "Dolu";
            _masaRepository.Update(masa);
            await _masaRepository.SaveAsync();

            return CreatedAtAction(nameof(SiparisGetir), new { id = yeniSiparis.SiparisId }, yeniSiparis); // 201 Created
        }

        // PUT: api/Siparisler/5 (Sipariş durumunu/bilgilerini güncelle)
        [HttpPut("{id}")]
        public async Task<IActionResult> SiparisGuncelle(int id, [FromBody] SiparisDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var mevcutSiparis = await _siparisRepository.GetByIdAsync(id);
            if (mevcutSiparis == null)
            {
                return NotFound($"{id} numaralı sipariş bulunamadı."); // 404 Not Found
            }

            mevcutSiparis.MasaId = dto.MasaId;
            mevcutSiparis.PersonelId = dto.PersonelId;
            mevcutSiparis.Durum = dto.Durum;

            _siparisRepository.Update(mevcutSiparis);
            await _siparisRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: api/Siparisler/5 (Siparişi sil)
        [HttpDelete("{id}")]
        public async Task<IActionResult> SiparisSil(int id)
        {
            var mevcutSiparis = await _siparisRepository.GetByIdAsync(id);
            if (mevcutSiparis == null)
            {
                return NotFound($"{id} numaralı sipariş bulunamadı."); // 404 Not Found
            }

            _siparisRepository.Delete(mevcutSiparis);
            await _siparisRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }
    }
}