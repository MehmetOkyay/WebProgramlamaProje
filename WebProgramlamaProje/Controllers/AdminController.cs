using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using WebProgramlamaProje.Service;

namespace WebProgramlamaProje.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private UserManager<IdentityUser> kullaniciYoneticisi;
        private IRandevuServis randevuServis;

        public AdminController(UserManager<IdentityUser> kullaniciYoneticisi, IRandevuServis randevuServis)
        {
            this.kullaniciYoneticisi = kullaniciYoneticisi;
            this.randevuServis = randevuServis;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> kullanicilar()
        {
            var kullanicilar = kullaniciYoneticisi.Users.ToList();

            var roller = new Dictionary<string, string>();
            foreach(var kullanici in kullanicilar) 
            {
                var rolListe = await kullaniciYoneticisi.GetRolesAsync(kullanici);
                roller[kullanici.Id] = string.Join(",", rolListe);
            }

            ViewBag.roller = roller;
            ViewBag.kendiId = kullaniciYoneticisi.GetUserId(User);
            return View(kullanicilar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> rolDegistir(string kullaniciId, string rol)
        {
            var roller = new[] { "Admin", "Veteriner", "Üye" };
            if (!roller.Contains(rol))
            {
                TempData["hata"] = "Böyle bir rol yok";
                return RedirectToAction("kullanicilar");
            }

            var kullanici = await kullaniciYoneticisi.FindByIdAsync(kullaniciId);
            if (kullanici == null)
            {
                return NotFound();
            }

            var mevcutRoller = await kullaniciYoneticisi.GetRolesAsync(kullanici);
            await kullaniciYoneticisi.RemoveFromRolesAsync(kullanici, mevcutRoller);
            await kullaniciYoneticisi.AddToRoleAsync(kullanici, rol);

            TempData["basarili"] = kullanici.Email + " kullanıcısının rolü \"" + rol + "\" olarak değiştirildi.";
            return RedirectToAction("kullanicilar");
        }

        public IActionResult rapor()
        {
            return View(randevuServis.hizmetRaporu());
        }
    }
}
