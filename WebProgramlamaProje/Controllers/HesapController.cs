using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using WebProgramlamaProje.Data;
using WebProgramlamaProje.Models;


namespace WebProgramlamaProje.Controllers
{
    public class HesapController : Controller
    {
        private UserManager<IdentityUser> kullaniciYoneticisi;
        private SignInManager<IdentityUser> girisYoneticisi;
        private AppDbContext context;

        public HesapController(UserManager<IdentityUser> kullaniciYoneticisi, SignInManager<IdentityUser> girisYoneticisi, AppDbContext context)
        {
            this.kullaniciYoneticisi = kullaniciYoneticisi;
            this.girisYoneticisi = girisYoneticisi;
            this.context = context;
        }

        [HttpGet]
        public IActionResult kayitOl()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> kayitOl(string ad, string soyad, string email, string sifre)
        {
            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(sifre))
            {
                ViewBag.hata = "Tüm alanları doldurunuz.";
                return View();
            }

            var kullanici = new IdentityUser { UserName = email, Email = email };
            var sonuc = await kullaniciYoneticisi.CreateAsync(kullanici, sifre);

            if (!sonuc.Succeeded)
            {
                ViewBag.hata = string.Join(" ", sonuc.Errors.Select(e => e.Description));
                return View();
            }

            await kullaniciYoneticisi.AddToRoleAsync(kullanici, "Üye");

            context.HayvanSahipleri.Add(new HayvanSahibi { ad = ad, soyad = soyad, kullaniciId = kullanici.Id });
            context.SaveChanges();

            await girisYoneticisi.SignInAsync(kullanici, false);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult girisYap(string? returnUrl)
        {
            ViewBag.returnUrl = returnUrl;
            return View();
        }

        [HttpPost] 
        public async Task<IActionResult> girisYap(string email, string sifre, string? returnUrl)
        {
            var sonuc = await girisYoneticisi.PasswordSignInAsync(email, sifre, false, false);

            if (sonuc.Succeeded)
            {
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index", "Home");
            }

            ViewBag.hata = "Kullanıcı adı veya şifre hatalı";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> cikisYap()
        {
            await girisYoneticisi.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult erisimEngellendi()
        {
            return View();
        }
    }
}
