using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    [Authorize(Roles = "Üye")]
    public class EvcilHayvanController : Controller
    {
        private IEvcilHayvanServis evcilHayvanServis;
        private UserManager<IdentityUser> kullaniciYoneticisi;
        public EvcilHayvanController(IEvcilHayvanServis evcilHayvanServis, UserManager<IdentityUser> kullaniciYoneticisi)
        {
            this.evcilHayvanServis = evcilHayvanServis;
            this.kullaniciYoneticisi = kullaniciYoneticisi;
        }

        public IActionResult Index()
        {
            var kullaniciId = kullaniciYoneticisi.GetUserId(User);
            return View(evcilHayvanServis.kullanicininHayvanlariniListele(kullaniciId));
        }

        [HttpGet]
        public IActionResult evcilHayvanEkle()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult evcilHayvanEkle(EvcilHayvan evcilHayvan)
        {
            if (evcilHayvan.dogumTarihi > DateTime.Today)
                ModelState.AddModelError("dogumTarihi", "Doğum tarihi gelecekte olamaz");
            
            if (!ModelState.IsValid)
            {
                TempData["hata"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction("Index");
            }

            var kullaniciId = kullaniciYoneticisi.GetUserId(User)!;
            var sahipId = evcilHayvanServis.hayvanSahibiId(kullaniciId);
            if (sahipId == null)
                return Forbid();

            evcilHayvan.hayvanSahibiId = sahipId.Value; 
            evcilHayvanServis.evcilHayvanEkle(evcilHayvan);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult evcilHayvanDuzenle(int id)
        {
            var kullaniciId = kullaniciYoneticisi.GetUserId(User)!;                             
            var evcilHayvan = evcilHayvanServis.kullanicininHayvaniniGetir(id, kullaniciId);    

            if (evcilHayvan == null)
                return Forbid();

            return View(evcilHayvan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult evcilHayvanDuzenle(int id, EvcilHayvan evcilHayvan)
        {
            var kullaniciId = kullaniciYoneticisi.GetUserId(User)!;
            var mevcut = evcilHayvanServis.kullanicininHayvaniniGetir(id, kullaniciId);
            if (mevcut == null)
                return Forbid();

            if (evcilHayvan.dogumTarihi > DateTime.Today)
                ModelState.AddModelError("dogumTarihi", "Doğum tarihi gelecekte olamaz.");

            if (!ModelState.IsValid)
                return View(evcilHayvan);

            evcilHayvan.id = id;
            evcilHayvan.hayvanSahibiId = mevcut.hayvanSahibiId;  
            evcilHayvanServis.evcilHayvanGuncelle(evcilHayvan);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult evcilHayvanSil(int id)
        {
            var kullaniciId = kullaniciYoneticisi.GetUserId(User)!;                              
            if (evcilHayvanServis.kullanicininHayvaniniGetir(id, kullaniciId) == null)           
                return Forbid();

            evcilHayvanServis.evcilHayvanSil(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult asiEkle(int hayvanId, AsiKaydi asi)
        {
            var kullaniciId = kullaniciYoneticisi.GetUserId(User);

            if (evcilHayvanServis.kullanicininHayvaniniGetir(hayvanId, kullaniciId) == null)
                return Forbid();

            if (asi.sonrakiAsiTarihi != default && asi.sonrakiAsiTarihi < asi.asiTarihi)
                ModelState.AddModelError("sonrakiAsiTarihi", "Sonraki aşı tarihi mevcut aşı tarihinden önce olamaz.");

            if (!ModelState.IsValid)
            {
                TempData["hata"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction("Index");
            }

            try
            {
                evcilHayvanServis.asiKaydiEkle(hayvanId, asi);
                TempData["basarili"] = "Aşı Kaydı Eklendi.";
            }
            catch (Exception ex)
            {
                TempData["hata"] = "Aşı Kaydı Eklenemedi. Hata: " + ex.Message;
            }
            
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult asiDuzenle(int hayvanId, int asiId)
        {
            var kullaniciId = kullaniciYoneticisi.GetUserId(User)!;
            var hayvan = evcilHayvanServis.kullanicininHayvaniniGetir(hayvanId, kullaniciId);
            if (hayvan == null)
                return Forbid();

            var asi = hayvan.asiKayitlari.FirstOrDefault(a => a.id == asiId);
            if (asi == null)
                return NotFound();

            ViewBag.hayvanId = hayvanId;
            return View(asi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult asiDuzenle(int hayvanId, int asiId, AsiKaydi asi)
        {
            var kullaniciId = kullaniciYoneticisi.GetUserId(User)!;
            if (evcilHayvanServis.kullanicininHayvaniniGetir(hayvanId, kullaniciId) == null)
                return Forbid();

            if (asi.sonrakiAsiTarihi != default && asi.sonrakiAsiTarihi < asi.asiTarihi)
                ModelState.AddModelError("sonrakiAsiTarihi", "Sonraki aşı tarihi mevcut aşı tarihinden önce olamaz.");

            if (!ModelState.IsValid)
            {
                ViewBag.hayvanId = hayvanId;
                return View(asi);
            }

            asi.id = asiId;
            evcilHayvanServis.asiKaydiGuncelle(hayvanId, asi);
            TempData["basarili"] = "Aşı kaydı güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult asiSil(int hayvanId, int asiId)
        {
            var kullaniciId = kullaniciYoneticisi.GetUserId(User)!;
            if (evcilHayvanServis.kullanicininHayvaniniGetir(hayvanId, kullaniciId) == null)
                return Forbid();

            evcilHayvanServis.asiKaydiSil(hayvanId, asiId);
            TempData["basarili"] = "Aşı kaydı silindi.";
            return RedirectToAction("Index");
        }
    }
}
