using Microsoft.AspNetCore.Mvc;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    public class HizmetController : Controller
    {
        private IHizmetServis hizmetServis;
        public HizmetController(IHizmetServis hizmetServis)
        {
            this.hizmetServis = hizmetServis;
        }

        public IActionResult Index()
        {
            return View(hizmetServis.hizmetListele());
        }

        [HttpGet]
        public IActionResult hizmetEkle()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult hizmetEkle(Hizmet hizmet)
        {
            if (!ModelState.IsValid)
                return View(hizmet);       
            hizmetServis.hizmetEkle(hizmet);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult hizmetDuzenle(int id)
        {
            var hizmet = hizmetServis.hizmetGetir(id);
            if (hizmet == null)
                return NotFound();
            return View(hizmet);
        }
        [HttpPost]
        public IActionResult hizmetDuzenle(int id, Hizmet hizmet)
        {
            if (id != hizmet.id)
                return NotFound();

            hizmetServis.hizmetGuncelle(hizmet);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult hizmetSil(int id)
        {
            hizmetServis.hizmetSil(id);
            return RedirectToAction("Index");
        }
    }
}