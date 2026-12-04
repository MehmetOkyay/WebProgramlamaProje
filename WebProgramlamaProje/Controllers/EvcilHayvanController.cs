using Microsoft.AspNetCore.Mvc;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    public class EvcilHayvanController : Controller
    {
        private IEvcilHayvanServis evcilHayvanServis;
        public EvcilHayvanController(IEvcilHayvanServis evcilHayvanServis)
        {
            this.evcilHayvanServis = evcilHayvanServis;
        }

        public IActionResult Index()
        {
            return View(evcilHayvanServis.evcilHayvanListele());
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
            if (!ModelState.IsValid)
                return View(evcilHayvan);

            evcilHayvanServis.evcilHayvanEkle(evcilHayvan);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult evcilHayvanDuzenle(int id)
        {
            var evcilHayvan = evcilHayvanServis.evcilHayvanGetir(id);
            if (evcilHayvan == null)
                return NotFound();
            return View(evcilHayvan);
        }
        [HttpPost]
        public IActionResult evcilHayvanDuzenle(int id, EvcilHayvan evcilHayvan)
        {
            if (id != evcilHayvan.id)
                return NotFound();
            evcilHayvanServis.evcilHayvanGuncelle(evcilHayvan);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult evcilHayvanSil(int id)
        {
            evcilHayvanServis.evcilHayvanSil(id);
            return RedirectToAction("Index");
        }
    }
}
