using Microsoft.AspNetCore.Mvc;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    public class RandevuController : Controller
    {
        private IRandevuServis randevuServis;
        public RandevuController(IRandevuServis randevuServis)
        {
            this.randevuServis = randevuServis;
        }
        public IActionResult Index()
        {
            return View(randevuServis.randevuListele());
        }

        [HttpGet]
        public IActionResult randevuEkle()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult randevuEkle(Randevu randevu)
        {
            if (!ModelState.IsValid)
                return View(randevu);
            randevuServis.randevuEkle(randevu);
            return RedirectToAction("Index");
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
    }
}