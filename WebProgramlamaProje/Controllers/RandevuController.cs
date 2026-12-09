using Microsoft.AspNetCore.Mvc;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    public class RandevuController : Controller
    {
        private IRandevuServis randevuServis;
        private IEvcilHayvanServis evcilHayvanServis;
        private IHizmetServis hizmetServis;
        private IVeterinerServis veterinerServis;   

        public RandevuController(IRandevuServis randevuServis, IEvcilHayvanServis evcilHayvanServis, IHizmetServis hizmetServis, IVeterinerServis veterinerServis)
        {
            this.randevuServis = randevuServis;
            this.evcilHayvanServis = evcilHayvanServis;
            this.hizmetServis = hizmetServis;
            this.veterinerServis = veterinerServis;
        }

        private void listeDoldur()
        {
            ViewBag.evcilHayvanlar = evcilHayvanServis.evcilHayvanListele();
            ViewBag.hizmetler = hizmetServis.hizmetListele();
            ViewBag.veterinerler = veterinerServis.veterinerListele();
        }
        public IActionResult Index()
        {
            listeDoldur();
            return View(randevuServis.randevuListele());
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
        public IActionResult randevuDuzenle(int id)
        {
            var randevu = randevuServis.randevuGetir(id);
            if (randevu == null)
                return NotFound();
            return View(randevu);
        }

        [HttpPost]
        public IActionResult randevuDuzenle(int id, Randevu randevu)
        {
            if (id != randevu.id)
                return NotFound();
            randevuServis.randevuGuncelle(randevu);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult randevuSil(int id)
        {
            randevuServis.randevuSil(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult onayla(int id)
        {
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
        public IActionResult tamamla(int id)
        {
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
        public IActionResult notEkle(int id, string randevuNotu)
        {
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
    }
}