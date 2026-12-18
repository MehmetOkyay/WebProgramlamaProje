using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using WebProgramlamaProje.Dto;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;


namespace WebProgramlamaProje.Controllers
{
    [ApiController]
    [Route("api/randevular")]
    [Authorize]
    public class RandevuApiController : ControllerBase
    {
        private IRandevuServis randevuServis;
        private IEvcilHayvanServis evcilHayvanServis;
        private IVeterinerServis veterinerServis;
        private IHizmetServis hizmetServis;


        public RandevuApiController(IRandevuServis randevuServis, IEvcilHayvanServis evcilHayvanServis, IVeterinerServis veterinerServis, IHizmetServis hizmetServis)
        {
            this.randevuServis = randevuServis;
            this.evcilHayvanServis = evcilHayvanServis;
            this.veterinerServis = veterinerServis;
            this.hizmetServis = hizmetServis;
        }

        private string kullaniciId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        }

        private bool yetkiliMi()
        {
            return User.IsInRole("Admin") || User.IsInRole("Veteriner");
        }

        private List<RandevuDto> dtoyaCevir(List<Randevu> randevular)
        {
            var hayvanlar = evcilHayvanServis.evcilHayvanListele().ToDictionary(h => h.id, h => h.ad);
            var veterinerler = veterinerServis.veterinerListele().ToDictionary(v => v.id, v => v.ad + " " + v.soyad);
            var hizmetler = hizmetServis.hizmetListele().ToDictionary(h => h.id, h => h.hizmetAdi);

            return randevular.Select(r => new RandevuDto
            {
                id = r.id,
                randevuTarihi = r.randevuTarihi,
                baslangicZamani = r.baslangicZamani,
                bitisZamani = r.bitisZamani,
                randevuDurumu = r.randevuDurumu.ToString(),
                evcilHayvanAdi = hayvanlar.GetValueOrDefault(r.evcilHayvanId, ""),
                veterinerAdSoyad = veterinerler.GetValueOrDefault(r.veterinerId, ""),
                hizmetAdi = hizmetler.GetValueOrDefault(r.hizmetId, "")
            }).ToList();
        }

        [HttpGet]
        public ActionResult<List<RandevuDto>> listele(string? durum, DateOnly? tarih)
        {
            List<Randevu> randevular;   
            if (User.IsInRole("Admin"))
                randevular = randevuServis.randevuListele();
            else if (User.IsInRole("Veteriner"))
            {
                var vid = benimVeterinerId();
                randevular = randevuServis.randevuListele().Where(r => vid != null && r.veterinerId == vid).ToList();
            }
            else
                randevular = randevuServis.kullaniciRandevulariListele(kullaniciId());

            if (!string.IsNullOrEmpty(durum))
            {
                if (!Enum.TryParse<RandevuDurumu>(durum, true, out var istenenDurum))
                    return BadRequest(new { hata = "Geçersiz durum." });


                randevular = randevular.Where(r => r.randevuDurumu == istenenDurum).ToList();
            }
            
                if (tarih != null)
                    randevular = randevular.Where(r => r.randevuTarihi == tarih).ToList();
     
                var sonuc = dtoyaCevir(randevular.OrderBy(r => r.randevuTarihi).ThenBy(r => r.baslangicZamani).ToList());
                return Ok(sonuc);
        }

        [HttpGet("{id}")]
        public ActionResult<RandevuDto> getir(int id)
        {
            var randevu = randevuServis.randevuGetir(id);
            if (randevu == null)
                return NotFound();


            if (!randevuYonetebilirMi(id) && !randevuServis.randevuKullanicininMi(id, kullaniciId()))     
                return Forbid();

            return Ok(dtoyaCevir(new List<Randevu> { randevu })[0]);
        }

        [HttpPost]
        [Authorize(Roles = "Üye")]
        public ActionResult<RandevuDto> olustur(RandevuOlusturmaDto dto)
        {
            var hayvan = evcilHayvanServis.kullanicininHayvaniniGetir(dto.evcilHayvanId, kullaniciId());
            if (hayvan == null)
                return Forbid();

            var randevu = new Randevu
            {
                evcilHayvanId = dto.evcilHayvanId,
                veterinerId = dto.veterinerId,
                hizmetId = dto.hizmetId,
                randevuTarihi = dto.randevuTarihi,
                baslangicZamani = dto.baslangicZamani,
                aciklama = dto.aciklama
            };

            try
            {
                randevuServis.randevuEkle(randevu);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("çakış"))
                    return Conflict(new { hata = ex.Message });

                return BadRequest(new {hata = ex.Message });
            }

            var sonuc = dtoyaCevir(new List<Randevu> { randevu })[0];
            return CreatedAtAction(nameof(getir), new { id = randevu.id }, sonuc);
        }

        [HttpPut("{id}/onayla")]
        [Authorize(Roles = "Admin,Veteriner")]
        public IActionResult onayla(int id)
        {
            if (randevuServis.randevuGetir(id) == null)
                return NotFound();

            if (!randevuYonetebilirMi(id))  
                return Forbid();

            try
            {
                var durum = randevuServis.onayla(id);
                return Ok(new { id, randevuDurumu = durum.ToString() });           
            }
            catch (Exception ex)
            {
                return Conflict(new { hata = ex.Message });                        
            }
        }

        [HttpPut("{id}/tamamla")]
        [Authorize(Roles = "Admin,Veteriner")]
        public IActionResult tamamla(int id)
        {
            if (randevuServis.randevuGetir(id) == null)
                return NotFound();

            if (!randevuYonetebilirMi(id))   
                return Forbid();


            try
            {
                var durum = randevuServis.tamamla(id);
                return Ok(new { id, randevuDurumu = durum.ToString()});
            }
            catch (Exception ex)
            {
                return Conflict(new { hata = ex.Message });
            }
        }

        [HttpPut("{id}/iptal")]
        public IActionResult iptal(int id)
        {
            if (randevuServis.randevuGetir(id) == null)
                return NotFound();

            if (!randevuYonetebilirMi(id) && !randevuServis.randevuKullanicininMi(id, kullaniciId())) 
                return Forbid();

            try
            {
                var durum = randevuServis.iptal(id);
                return Ok(new { id, randevuDurumu = durum.ToString() });
            }
            catch (Exception ex)
            {
                return Conflict(new { hata = ex.Message });
            }
        }

        private int? benimVeterinerId()
        {
            return veterinerServis.kullanicininVeterinerId(kullaniciId());
        }

        private bool randevuYonetebilirMi(int randevuId)
        {
            if (User.IsInRole("Admin"))
                return true;

            if (User.IsInRole("Veteriner"))
            {
                var randevu = randevuServis.randevuGetir(randevuId);
                var vid = benimVeterinerId();
                return randevu != null && vid != null && randevu.veterinerId == vid;
            }
            return false;
        }
    }
}
