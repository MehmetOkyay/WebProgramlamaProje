using System.ComponentModel;
using System.Security.Claims;
using ModelContextProtocol.Server;
using WebProgramlamaProje.Models;
using WebProgramlamaProje.Service;


namespace WebProgramlamaProje.Mcp
{
    [McpServerToolType]
    public class VeterinerAraclari
    {
        private readonly IRandevuServis randevuServis;
        private readonly IEvcilHayvanServis evcilHayvanServis;
        private readonly IVeterinerServis veterinerServis;
        private readonly IHizmetServis hizmetServis;
        private readonly IHttpContextAccessor httpContextAccessor;

        public VeterinerAraclari(IRandevuServis randevuServis, IEvcilHayvanServis evcilHayvanServis, IVeterinerServis veterinerServis, IHizmetServis hizmetServis, IHttpContextAccessor httpContextAccessor)
        {
            this.randevuServis = randevuServis;
            this.evcilHayvanServis = evcilHayvanServis;
            this.veterinerServis = veterinerServis;
            this.hizmetServis = hizmetServis;
            this.httpContextAccessor = httpContextAccessor;
        }

        private string kullaniciId()
        {
            return httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        }

        [McpServerTool(Name = "hayvanlarimi_listele")]
        [Description("Giriş yapan kullanıcının kendi evcil hayvanlarını listeler.")]
        public object hayvanlarimiListele()
        {
            return evcilHayvanServis.kullanicininHayvanlariniListele(kullaniciId()).Select(h => new { h.id, h.ad, h.tur, h.irk }).ToList();
        }

        [McpServerTool(Name = "hizmetleri_listele")]
        [Description("Kliniğin sunduğu hizmetleri süre (dakika) ve ücret (TL) ile listeler.")]
        public object hizmetleriListele()
        {
            return hizmetServis.hizmetListele().Select(h => new { h.id, h.hizmetAdi, h.sureDakika, h.ucreti }).ToList();
        }

        [McpServerTool(Name = "veterinerleri_listele")]
        [Description("Kliniğin veterinerlerini listeler.")]
        public object veterinerleriListele()
        {
            return veterinerServis.veterinerListele().Select(v => new { v.id, adSoyad = v.ad + " " + v.soyad, v.uzmanlikAlani }).ToList();
        }

        [McpServerTool(Name = "musait_zamanlari_getir")]
        [Description("Bir veterinerin belirli bir günkü müsait saat aralıklarını getirir. Tarih formatı: yyyy-MM-dd")]
        public object musaitZamanlariGetir([Description("Veteriner id")] int veterinerId,[Description("Tarih, örn. 2026-12-21")] string tarih)
        {
            if (!DateOnly.TryParse(tarih, out var gun))
                return "Tarih geçersiz. Örnek: 2026-12-21";

            return veterinerServis.gunlukMusaitZamanListele(veterinerId, gun).Select(m => new { baslangic = m.baslangicSaati.ToString("HH:mm"), bitis = m.bitisSaati.ToString("HH:mm") }).ToList();
        }

        [McpServerTool(Name = "randevularimi_listele")]
        [Description("Giriş yapan kullanıcının kendi randevularını listeler. İsteğe bağlı durum: Beklemede, Onaylandi, IptalEdildi, Tamamlandi")]
        public object randevularimiListele([Description("İsteğe bağlı durum filtresi")] string? durum = null)
        {
            var randevular = randevuServis.kullaniciRandevulariListele(kullaniciId());

            if (!string.IsNullOrEmpty(durum))
            {
                if (!Enum.TryParse<RandevuDurumu>(durum, true, out var istenenDurum))
                    return "Geçersiz durum. Beklemede, Onaylandi, IptalEdildi veya Tamamlandi yazın.";
                randevular = randevular.Where(r => r.randevuDurumu == istenenDurum).ToList();
            }

            var hayvanlar = evcilHayvanServis.evcilHayvanListele().ToDictionary(h => h.id, h => h.ad);
            var veterinerler = veterinerServis.veterinerListele().ToDictionary(v => v.id, v => v.ad + " " + v.soyad);
            var hizmetler = hizmetServis.hizmetListele().ToDictionary(h => h.id, h => h.hizmetAdi);

            return randevular.OrderBy(r => r.randevuTarihi).ThenBy(r => r.baslangicZamani)
                .Select(r => new
                {
                    r.id,
                    tarih = r.randevuTarihi.ToString("yyyy-MM-dd"),
                    baslangic = r.baslangicZamani.ToString("HH:mm"),
                    bitis = r.bitisZamani.ToString("HH:mm"),
                    durum = r.randevuDurumu.ToString(),
                    hayvan = hayvanlar.GetValueOrDefault(r.evcilHayvanId, ""),
                    veteriner = veterinerler.GetValueOrDefault(r.veterinerId, ""),
                    hizmet = hizmetler.GetValueOrDefault(r.hizmetId, "")
                }).ToList();
        }


        [McpServerTool(Name = "asi_takvimi")]
        [Description("Kullanıcının kendi evcil hayvanının geçmiş ve yaklaşan aşılarını döner.")]
        public object asiTakvimi([Description("Evcil hayvanın adı")] string hayvanAdi)
        {
            var hayvan = evcilHayvanServis.kullanicininHayvanlariniListele(kullaniciId())
                .FirstOrDefault(h => string.Equals(h.ad, hayvanAdi, StringComparison.OrdinalIgnoreCase));

            if (hayvan == null)
                return "Bu isimde size ait bir hayvan bulunamadı.";

            var bugun = DateTime.Today;

            var gecmis = hayvan.asiKayitlari
                .Where(a => a.asiTarihi.Date <= bugun)
                .OrderBy(a => a.asiTarihi)
                .Select(a => new { a.asiAdi, tarih = a.asiTarihi.ToString("yyyy-MM-dd") })
                .ToList();

            var yaklasan = hayvan.asiKayitlari
                .Where(a => a.sonrakiAsiTarihi != default && a.sonrakiAsiTarihi.Date >= bugun)
                .OrderBy(a => a.sonrakiAsiTarihi)
                .Select(a => new
                {
                    a.asiAdi,
                    sonrakiDoz = a.sonrakiAsiTarihi.ToString("yyyy-MM-dd"),
                    kalanGun = (a.sonrakiAsiTarihi.Date - bugun).Days
                })
                .ToList();

            return new { hayvan = hayvan.ad, gecmisAsilar = gecmis, yaklasanAsilar = yaklasan };
        }


        [McpServerTool(Name = "randevu_olustur")]
        [Description("Kullanıcının kendi hayvanı için yeni randevu oluşturur. Randevu 'Beklemede' durumunda açılır.")]
        public object randevuOlustur([Description("Hayvanın id'si (kullanıcıya ait olmalı)")] int evcilHayvanId, [Description("Veteriner id")] int veterinerId, [Description("Hizmet id")] int hizmetId, [Description("Tarih, örn. 2026-12-21")] string tarih, [Description("Başlangıç saati, örn. 10:00")] string baslangicSaati, [Description("İsteğe bağlı açıklama")] string? aciklama = null)
        {
            if (!DateOnly.TryParse(tarih, out var gun))
                return "Tarih geçersiz. Örnek: 2026-12-21";
            if (!TimeOnly.TryParse(baslangicSaati, out var saat))
                return "Saat geçersiz. Örnek: 10:00";

            var hayvan = evcilHayvanServis.kullanicininHayvaniniGetir(evcilHayvanId, kullaniciId());
            if (hayvan == null)
                return "Bu hayvan size ait değil veya bulunamadı.";

            var randevu = new Randevu
            {
                evcilHayvanId = evcilHayvanId,
                veterinerId = veterinerId,
                hizmetId = hizmetId,
                randevuTarihi = gun,
                baslangicZamani = saat,
                aciklama = aciklama
            };

            try
            {
                randevuServis.randevuEkle(randevu);  
            }
            catch (Exception ex)
            {
                return "Randevu oluşturulamadı: " + ex.Message;
            }

            return new
            {
                mesaj = "Randevu oluşturuldu, onay bekliyor.",
                randevuId = randevu.id,
                bitis = randevu.bitisZamani.ToString("HH:mm")
            };
        }

        [McpServerTool(Name = "randevu_iptal_et")]
        [Description("Kullanıcının kendi randevusunu iptal eder.")]
        public object randevuIptalEt([Description("Randevu id")] int randevuId)
        {
            if (!randevuServis.randevuKullanicininMi(randevuId, kullaniciId()))
                return "Bu randevu size ait değil veya bulunamadı.";

            try
            {
                var durum = randevuServis.iptal(randevuId);
                return new { mesaj = "Randevu iptal edildi.", randevuId, durum = durum.ToString() };
            }
            catch (Exception ex)
            {
                return "Randevu iptal edilemedi: " + ex.Message;
            }
        }

    }
}
