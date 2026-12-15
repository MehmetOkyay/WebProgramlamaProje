using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    public class HomeController : Controller
    {
        private IHizmetServis hizmetServis;
        private IVeterinerServis veterinerServis;

        public HomeController(IHizmetServis hizmetServis, IVeterinerServis veterinerServis)
        {
            this.hizmetServis = hizmetServis;
            this.veterinerServis = veterinerServis;
        }

        public IActionResult Index()
        {
            ViewBag.hizmetler = hizmetServis.hizmetListele();
            ViewBag.veterinerler = veterinerServis.veterinerListele();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
