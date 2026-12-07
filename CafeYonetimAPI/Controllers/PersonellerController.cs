using CafeYonetimAPI.Dto;
using CafeYonetimAPI.Models;
using CafeYonetimAPI.RepositoryPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeYonetimAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonellerController : ControllerBase
    {
        private readonly IRepository<Personel> _personelRepository;

        public PersonellerController(IRepository<Personel> personelRepository)
        {
            _personelRepository = personelRepository;
        }

        // GET: api/Personeller (Tüm personelleri listele)
        [HttpGet]
        public async Task<IActionResult> TumPersonelleriGetir()
        {
            var personeller = await _personelRepository.GetAll().ToListAsync();
            return Ok(personeller); // 200 OK
        }

        // GET: api/Personeller/5 (ID ile personel getir)
        [HttpGet("{id}")]
        public async Task<IActionResult> PersonelGetir(int id)
        {
            var personel = await _personelRepository.GetByIdAsync(id);
            if (personel == null)
            {
                return NotFound($"{id} numaralı personel bulunamadı."); // 404 Not Found
            }
            return Ok(personel); // 200 OK
        }

        // GET: api/Personeller/ara?isim=Ahmet (İsme göre personel arama)
        [HttpGet("ara")]
        public async Task<IActionResult> PersonelAra([FromQuery] string isim)
        {
            if (string.IsNullOrWhiteSpace(isim))
            {
                return BadRequest("Aranacak personel adı boş olamaz."); // 400 Bad Request
            }

            var sonuclar = await _personelRepository
                .GetAll(p => p.AdSoyad.ToLower().Contains(isim.ToLower()))
                .ToListAsync();

            return Ok(sonuclar); // 200 OK
        }

        // POST: api/Personeller (Yeni personel ekle)
        [HttpPost]
        public async Task<IActionResult> PersonelEkle([FromBody] PersonelDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var yeniPersonel = new Personel
            {
                AdSoyad = dto.AdSoyad,
                Gorev = dto.Gorev,
                Telefon = dto.Telefon
            };

            await _personelRepository.AddAsync(yeniPersonel);
            await _personelRepository.SaveAsync();

            return CreatedAtAction(nameof(PersonelGetir), new { id = yeniPersonel.PersonelId }, yeniPersonel); // 201 Created
        }

        // PUT: api/Personeller/5 (Personel bilgilerini güncelle)
        [HttpPut("{id}")]
        public async Task<IActionResult> PersonelGuncelle(int id, [FromBody] PersonelDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // 400 Bad Request
            }

            var mevcutPersonel = await _personelRepository.GetByIdAsync(id);
            if (mevcutPersonel == null)
            {
                return NotFound($"{id} numaralı personel bulunamadı."); // 404 Not Found
            }

            mevcutPersonel.AdSoyad = dto.AdSoyad;
            mevcutPersonel.Gorev = dto.Gorev;
            mevcutPersonel.Telefon = dto.Telefon;

            _personelRepository.Update(mevcutPersonel);
            await _personelRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: api/Personeller/5 (Personeli sil)
        [HttpDelete("{id}")]
        public async Task<IActionResult> PersonelSil(int id)
        {
            var mevcutPersonel = await _personelRepository.GetByIdAsync(id);
            if (mevcutPersonel == null)
            {
                return NotFound($"{id} numaralı personel bulunamadı."); // 404 Not Found
            }

            _personelRepository.Delete(mevcutPersonel);
            await _personelRepository.SaveAsync();

            return NoContent(); // 204 No Content
        }
    }
}