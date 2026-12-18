using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    [Authorize]
    public class RandevuController : Controller
    {
        private IRandevuServis randevuServis;
        private IEvcilHayvanServis evcilHayvanServis;
        private IHizmetServis hizmetServis;
        private IVeterinerServis veterinerServis;
        private UserManager<IdentityUser> kullaniciYoneticisi;

        public RandevuController(IRandevuServis randevuServis, IEvcilHayvanServis evcilHayvanServis, IHizmetServis hizmetServis, IVeterinerServis veterinerServis, UserManager<IdentityUser> kullaniciYoneticisi)
        {
            this.randevuServis = randevuServis;
            this.evcilHayvanServis = evcilHayvanServis;
            this.hizmetServis = hizmetServis;
            this.veterinerServis = veterinerServis;
            this.kullaniciYoneticisi = kullaniciYoneticisi;
        }

        private bool yetkiliMi()
        {
            return User.IsInRole("Admin") || User.IsInRole("Veteriner");
        }

        private string kullaniciId()
        {
            return kullaniciYoneticisi.GetUserId(User)!;
        }

        private void listeDoldur()
        {
            ViewBag.evcilHayvanlar = yetkiliMi() ? evcilHayvanServis.evcilHayvanListele() : evcilHayvanServis.kullanicininHayvanlariniListele(kullaniciId());
            ViewBag.hizmetler = hizmetServis.hizmetListele();
            ViewBag.veterinerler = veterinerServis.veterinerListele();
        }
        public IActionResult Index()
        {
            listeDoldur();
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
            return View(randevular);
        }

        [HttpGet]
        public IActionResult randevuEkle()
        {
            listeDoldur();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult randevuEkle(Randevu randevu)
        {
            if (!yetkiliMi() && evcilHayvanServis.kullanicininHayvaniniGetir(randevu.evcilHayvanId, kullaniciId()) == null)
                return Forbid();

            if (!ModelState.IsValid)
            {
                TempData["hata"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction("randevuEkle");
            }

            try
            {
                randevuServis.randevuEkle(randevu);
                TempData["basarili"] = "Randevu Talebi Alındı.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["hata"] = "Randevu Talebi Alınamadı. Hata: " + ex.Message;
                return RedirectToAction("randevuEkle");
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult randevuDuzenle(int id)
        {
            var randevu = randevuServis.randevuGetir(id);
            if (randevu == null)
                return NotFound();
            return View(randevu);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult randevuDuzenle(int id, Randevu randevu)
        {
            if (id != randevu.id)
                return NotFound();
            randevuServis.randevuGuncelle(randevu);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult randevuSil(int id)
        {
            randevuServis.randevuSil(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public IActionResult onayla(int id)
        {
            if (!randevuYonetebilirMi(id))  
                return Forbid();

            try
            {
                randevuServis.onayla(id);
                TempData["basarili"] = "Randevu Onaylandı";
            }
            catch (Exception ex) 
            {
                TempData["hata"] = "Randevu Onaylanamadı. Hata: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult iptal(int id)
        {
            if (!randevuYonetebilirMi(id) && !randevuServis.randevuKullanicininMi(id, kullaniciId())) 
                return Forbid();
            try
            {
                randevuServis.iptal(id);
                TempData["basarili"] = "Randevu İptal Edildi";
            }
            catch (Exception ex)
            {
                TempData["hata"] = "Randevu İptal Edilemedi. Hata: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public IActionResult tamamla(int id)
        {
            if (!randevuYonetebilirMi(id))
                return Forbid();

            try
            {
                randevuServis.tamamla(id);
                TempData["basarili"] = "Randevu Tamamlandı";
            }
            catch (Exception ex)
            {
                TempData["hata"] = "Randevu Tamamlanamadı. Hata: " + ex.Message;
            }
            return RedirectToAction("Index");
        }   

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
        public IActionResult notEkle(int id, string randevuNotu)
        {
            if (!randevuYonetebilirMi(id))
                return Forbid();

            try 
            {
                var randevu = randevuServis.randevuGetir(id);
                if (randevu == null) throw new Exception("Randevu bulunamadı.");
                randevu.randevuNotu = randevuNotu;
                randevuServis.randevuGuncelle(randevu);
                TempData["basarili"] = "Randevu Notu Eklendi";
            }
            catch (Exception ex)
            {
                TempData["hata"] = "Randevu Notu Eklenemedi. Hata: " + ex.Message;
            }   
            return RedirectToAction("Index");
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