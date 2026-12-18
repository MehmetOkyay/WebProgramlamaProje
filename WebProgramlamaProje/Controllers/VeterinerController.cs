using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebProgramlamaProje.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinerController : Controller
    {
        private IVeterinerServis veterinerServis;
        private IHizmetServis hizmetServis;
        private UserManager<IdentityUser> kullaniciYoneticisi;
        public VeterinerController(IVeterinerServis veterinerServis, IHizmetServis hizmetServis, UserManager<IdentityUser> kullaniciYoneticisi)
        {
            this.veterinerServis = veterinerServis;
            this.hizmetServis = hizmetServis;
            this.kullaniciYoneticisi = kullaniciYoneticisi;
        }

        public IActionResult Index()
        {
            return View(veterinerServis.veterinerListele());
        }

        [HttpGet]
        public IActionResult veterinerEkle()
        {
            kullaniciListesiDoldur();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult veterinerEkle(Veteriner veteriner)
        {
            if (!ModelState.IsValid) 
            {
                kullaniciListesiDoldur();
                return View(veteriner);
            }


            veterinerServis.veterinerEkle(veteriner);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult veterinerDuzenle(int id)
        {
            var veteriner = veterinerServis.veterinerGetir(id);
            if (veteriner == null)
                return NotFound();

            kullaniciListesiDoldur();
            return View(veteriner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult veterinerDuzenle(int id, Veteriner veteriner)
        {
            if (id != veteriner.id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                kullaniciListesiDoldur();
                return View(veteriner);
            }

            veterinerServis.veterinerGuncelle(veteriner);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult veterinerSil(int id)
        {
            veterinerServis.veterinerSil(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult tumMusaitZamanlar(int id)
        {
            var veteriner = veterinerServis.veterinerGetir(id);
            if (veteriner == null)
                return NotFound();

            ViewBag.Veteriner = veteriner;
            return View(veterinerServis.tumMusaitZamanlariniGetir(id));
        }

        [HttpGet]
        public IActionResult gunlukMusaitZamanlar(int id, DateOnly tarih)
        {
            var veteriner = veterinerServis.veterinerGetir(id);
            if (veteriner == null)
                return NotFound();

            ViewBag.Veteriner = veteriner;
            ViewBag.Tarih = tarih;
            return View(veterinerServis.gunlukMusaitZamanListele(id, tarih));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult musaitZamanEkle(int veterinerId, DateOnly tarih, TimeOnly baslangicSaati, TimeOnly bitisSaati)
        {
            try
            {
                veterinerServis.musaitZamanEkle(veterinerId, tarih, baslangicSaati, bitisSaati);
                return RedirectToAction("gunlukMusaitZamanlar", new { id = veterinerId, tarih = tarih });
            }
            catch (Exception ex)
            {
                TempData["HATA"] = ex.Message;
                return RedirectToAction("gunlukMusaitZamanlar", new { id = veterinerId, tarih = tarih });
            }
        }

        [HttpGet]
        public IActionResult veterinerHizmetler(int id)
        {
            var veteriner = veterinerServis.veterinerGetir(id);
            if (veteriner == null)
                return NotFound();
            ViewBag.tumHizmetler = hizmetServis.hizmetListele();   
            return View(veteriner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult veterinerHizmetler(int id, int[] hizmetIdler)
        {
            try
            {
                var hizmetler = new List<Hizmet>();
                for (int i = 0; hizmetIdler != null && i < hizmetIdler.Length; i++)
                {
                    var hizmet = hizmetServis.hizmetGetir(hizmetIdler[i]);
                    if (hizmet != null)
                        hizmetler.Add(hizmet);
                }
                veterinerServis.hizmetEkle(id, hizmetler);
                TempData["basarili"] = "Hizmetler Eklendi";
            }
            catch (Exception ex)
            {
                TempData["hata"] = "Hizmet Eklenemedi. " + ex.Message;
            }

            return RedirectToAction("Index");
        }


        private void kullaniciListesiDoldur()
        {
            var kullanicilar = kullaniciYoneticisi.GetUsersInRoleAsync("Veteriner").Result;
            ViewBag.veterinerKullanicilari = kullanicilar
                .Select(k => new SelectListItem { Value = k.Id, Text = k.Email })
                .ToList();
        }
    }
}