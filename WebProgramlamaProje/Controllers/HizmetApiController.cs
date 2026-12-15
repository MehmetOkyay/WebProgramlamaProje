using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WebProgramlamaProje.Dto;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    [ApiController]                 
    [Route("api/hizmetler")]
    [Authorize]
    public class HizmetApiController : ControllerBase
    {
        private IHizmetServis hizmetServis;

        public HizmetApiController(IHizmetServis hizmetServis)
        {
            this.hizmetServis = hizmetServis;
        }


        [HttpGet]
        public ActionResult<List<HizmetDto>> listele(string? ara)
        {
            var liste = hizmetServis.hizmetListele().Where(h => string.IsNullOrEmpty(ara) || h.hizmetAdi.ToLower().Contains(ara.ToLower()))
                .OrderBy(h => h.hizmetAdi).Select(h => new HizmetDto
                {
                    id = h.id,
                    hizmetAdi = h.hizmetAdi,
                    hizmetSuresi = h.sureDakika,
                    hizmetUcreti = h.ucreti
                }).ToList();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public ActionResult<HizmetDto> getir (int id)
        {
            var hizmet = hizmetServis.hizmetGetir(id);
            if (hizmet == null)
                return NotFound();

            return Ok(new HizmetDto
            {
                id = hizmet.id,
                hizmetAdi = hizmet.hizmetAdi,
                hizmetSuresi = hizmet.sureDakika,
                hizmetUcreti = hizmet.ucreti
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public ActionResult<HizmetDto> ekle(HizmetEkleDto dto)
        {
            var yeni = hizmetServis.hizmetEkle(new Hizmet
            {
                hizmetAdi = dto.hizmetAdi,
                sureDakika = dto.hizmetSuresi,
                ucreti = dto.hizmetUcreti
            });

            var sonuc = new HizmetDto
            {
                id = yeni.id,
                hizmetAdi = yeni.hizmetAdi,
                hizmetSuresi = yeni.sureDakika,
                hizmetUcreti = yeni.ucreti
            };

            return CreatedAtAction(nameof(getir), new { id = yeni.id }, sonuc);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public ActionResult<HizmetDto> guncelle(int id, HizmetEkleDto dto)
        {
            var hizmet = hizmetServis.hizmetGetir(id);
            if (hizmet == null)
            {
                return NotFound();
            }

            hizmet.hizmetAdi = dto.hizmetAdi;
            hizmet.sureDakika = dto.hizmetSuresi;
            hizmet.ucreti = dto.hizmetUcreti;
            hizmetServis.hizmetGuncelle(hizmet);

            return Ok(new HizmetDto
            {
                id = hizmet.id,
                hizmetAdi = hizmet.hizmetAdi,
                hizmetUcreti = hizmet.ucreti,
                hizmetSuresi = hizmet.sureDakika
            });

        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult sil (int id)
        {
            var hizmet = hizmetServis.hizmetGetir(id);
            if (hizmet == null)
            {
                return NotFound();
            }

            hizmetServis.hizmetSil(id);
            return NoContent();
        }
    }
}
