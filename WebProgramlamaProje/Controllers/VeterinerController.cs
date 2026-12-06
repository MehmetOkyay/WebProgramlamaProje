using Microsoft.AspNetCore.Mvc;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    public class VeterinerController : Controller
    {
        private IVeterinerServis veterinerServis;
        public VeterinerController(IVeterinerServis veterinerServis)
        {
            this.veterinerServis = veterinerServis;
        }

        public IActionResult Index()
        {
            return View(veterinerServis.veterinerListele());
        }

        [HttpGet]
        public IActionResult veterinerEkle()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult veterinerEkle(Veteriner veteriner)
        {
            if (!ModelState.IsValid)
                return View(veteriner);

            veterinerServis.veterinerEkle(veteriner);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult veterinerDuzenle(int id)
        {
            var veteriner = veterinerServis.veterinerGetir(id);
            if (veteriner == null)
                return NotFound();
            return View(veteriner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult veterinerDuzenle(int id, Veteriner veteriner)
        {
            if (id != veteriner.id)
                return NotFound();
            veterinerServis.veterinerGuncelle(veteriner);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult veterinerSil(int id)
        {
            veterinerServis.veterinerSil(id);
            return RedirectToAction("Index");
        }
    }
}