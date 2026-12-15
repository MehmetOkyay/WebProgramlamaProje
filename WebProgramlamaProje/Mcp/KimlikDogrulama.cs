using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Protocol;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace WebProgramlamaProje.Mcp
{
    public class KimlikDogrulama : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private UserManager<IdentityUser> kullaniciYoneticisi;

        public KimlikDogrulama(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, UserManager<IdentityUser> kullaniciYoneticisi) : base(options, logger, encoder)
        {
            this.kullaniciYoneticisi = kullaniciYoneticisi;
        }


        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            string baslik = Request.Headers["Authorization"].ToString();

            if (string.IsNullOrEmpty(baslik) || !baslik.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
                return AuthenticateResult.NoResult();

            try
            {
                var bytes = Convert.FromBase64String(baslik.Substring(6));
                var parcalar = Encoding.UTF8.GetString(bytes).Split(':', 2);
                if (parcalar.Length != 2)
                    return AuthenticateResult.Fail("Geçersiz başlık.");

                var kullanici = await kullaniciYoneticisi.FindByEmailAsync(parcalar[0]);
                if (kullanici == null || !await kullaniciYoneticisi.CheckPasswordAsync(kullanici, parcalar[1]))
                    return AuthenticateResult.Fail("E-posta veya şifre hatalı.");

                var claimler = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, kullanici.Id),
                    new Claim(ClaimTypes.Name, kullanici.UserName ?? "")
                };
                var roller = await kullaniciYoneticisi.GetRolesAsync(kullanici);
                foreach (var rol in roller)
                    claimler.Add(new Claim(ClaimTypes.Role, rol));

                var kimlik = new ClaimsIdentity(claimler, Scheme.Name);
                var bilet = new AuthenticationTicket(new ClaimsPrincipal(kimlik), Scheme.Name);
                return AuthenticateResult.Success(bilet);
            }
            catch
            {
                return AuthenticateResult.Fail("Geçersiz başlık.");
            }
        }

        protected override Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            Response.Headers["WWW-Authenticate"] = "Basic realm=\"VeterinerMcp\"";
            Response.StatusCode = 401;
            return Task.CompletedTask;
        }
    }
}
