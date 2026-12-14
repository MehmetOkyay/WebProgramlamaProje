using WebProgramlamaProje.Models;
using WebProgramlamaProje.Data;

namespace WebProgramlamaProje.Service
{
    public class RandevuServis : IRandevuServis
    {
        private IHizmetServis hizmetServis;
        private IVeterinerServis veterinerServis;
        private AppDbContext context;
        public RandevuServis(IHizmetServis hizmetServis, IVeterinerServis veterinerServis, AppDbContext context)
        {
            this.hizmetServis = hizmetServis;
            this.veterinerServis = veterinerServis;
            this.context = context;
        }

        public RandevuDurumu randevuEkle(Randevu randevu)
        {
            var hizmet = hizmetServis.hizmetGetir(randevu.hizmetId);
            if (hizmet == null)
                throw new Exception("Hizmet bulunamadı");

            randevu.bitisZamani = randevu.baslangicZamani.AddMinutes(hizmet.sureDakika);

            var musaitZamanlar = veterinerServis.gunlukMusaitZamanListele(randevu.veterinerId, randevu.randevuTarihi);

            if (randevu.randevuTarihi < DateOnly.FromDateTime(DateTime.Now))
                throw new Exception("Geçmiş tarihlerde randevu oluşturulamaz");

            bool musaitMi = musaitZamanlar.Any(m => randevu.baslangicZamani >= m.baslangicSaati && randevu.bitisZamani <= m.bitisSaati);
            if (!musaitMi)
                throw new Exception("Seçilen saatler veterinerin müsait zamanları arasında değil");

            var gunlukRandevular = context.Randevular.Where(r => r.veterinerId == randevu.veterinerId && r.randevuTarihi == randevu.randevuTarihi && r.randevuDurumu != RandevuDurumu.IptalEdildi).ToList();

            bool cakismaVarMi = gunlukRandevular.Any(r => !(randevu.bitisZamani <= r.baslangicZamani || randevu.baslangicZamani >= r.bitisZamani));
            if (cakismaVarMi)
                throw new Exception("Seçilen saatler başka bir randevu ile çakışıyor");

            randevu.randevuDurumu = RandevuDurumu.Beklemede;
            context.Randevular.Add(randevu);
            context.SaveChanges();
            return RandevuDurumu.Beklemede;
        }

        public void randevuSil(int id)
        {
            var randevu = context.Randevular.FirstOrDefault(r => r.id == id);
            if (randevu != null)
            {
                context.Randevular.Remove(randevu);
                context.SaveChanges();
            }
        }

        public Randevu randevuGuncelle(Randevu randevu)
        {
            var mevcutRandevu = context.Randevular.FirstOrDefault(r => r.id == randevu.id);
            if (mevcutRandevu != null)
            {
                mevcutRandevu.aciklama = randevu.aciklama;
                mevcutRandevu.randevuTarihi = randevu.randevuTarihi;
                mevcutRandevu.baslangicZamani = randevu.baslangicZamani;
                mevcutRandevu.bitisZamani = randevu.bitisZamani;
                mevcutRandevu.randevuDurumu = randevu.randevuDurumu;
                mevcutRandevu.evcilHayvanId = randevu.evcilHayvanId;
                mevcutRandevu.veterinerId = randevu.veterinerId;
                mevcutRandevu.hizmetId = randevu.hizmetId;
                mevcutRandevu.randevuNotu = randevu.randevuNotu;

                context.SaveChanges();
            }
            return mevcutRandevu;
        }

        public RandevuDurumu onayla(int id)
        {
            var randevu = context.Randevular.FirstOrDefault(r => r.id == id);

            if (randevu == null)
                throw new Exception("Randevu bulunamadı");

            else if (randevu.randevuDurumu != RandevuDurumu.Beklemede)
                throw new Exception("Beklemede olmayan randevu onaylanamaz");

            randevu.randevuDurumu = RandevuDurumu.Onaylandi;
            context.SaveChanges();
            return randevu.randevuDurumu;
        }

        public RandevuDurumu iptal(int id)
        {
            var randevu = context.Randevular.FirstOrDefault(r => r.id == id);

            if (randevu == null)
                throw new Exception("Randevu bulunamadı");
            else if (randevu.randevuDurumu == RandevuDurumu.Tamamlandi || randevu.randevuDurumu == RandevuDurumu.IptalEdildi)
                throw new Exception("Tamamlanan veya iptal edilen randevu iptal edilemez");

            randevu.randevuDurumu = RandevuDurumu.IptalEdildi;
            context.SaveChanges();
            return randevu.randevuDurumu;
        }

        public RandevuDurumu tamamla(int id)
        {
            var randevu = context.Randevular.FirstOrDefault(r => r.id == id);

            if (randevu == null)
                throw new Exception("Randevu bulunamadı");
            else if (randevu.randevuDurumu != RandevuDurumu.Onaylandi)
                throw new Exception("Onaylanmayan randevu tamamlanamaz");

            randevu.randevuDurumu = RandevuDurumu.Tamamlandi;
            context.SaveChanges();
            return RandevuDurumu.Tamamlandi;
        }

        public List<Randevu> randevuListele()
        {
            return context.Randevular.ToList();
        }

        public Randevu randevuGetir(int id)
        {
            return context.Randevular.FirstOrDefault(r => r.id == id);
        }

        public void randevuNotuEkle(int id, string not)
        {
            var randevu = context.Randevular.FirstOrDefault(r => r.id == id);
            if (randevu != null)
            {
                randevu.randevuNotu = not;
                context.SaveChanges();
            }
        }

        public List<Randevu> kullaniciRandevulariListele(string kullaniciId)
        {
            return context.Randevular.Where(r => context.EvcilHayvanlar.Any(e => e.id == r.evcilHayvanId && context.HayvanSahipleri.Any(h => h.id == e.hayvanSahibiId && h.kullaniciId == kullaniciId))).ToList();
        }

        public bool randevuKullanicininMi(int randevuId, string kullaniciId)
        {
            return kullaniciRandevulariListele(kullaniciId).Any(r => r.id == randevuId);
        }

        public List<HizmetRaporu> hizmetRaporu()
        {
            return context.Hizmetler.Select(h => new HizmetRaporu
            {
                hizmetId = h.id,
                hizmetAdi = h.hizmetAdi,
                randevuSayisi = context.Randevular.Count(r => r.hizmetId == h.id && r.randevuDurumu != RandevuDurumu.IptalEdildi),
                tamamlananSayisi = context.Randevular.Count(r => r.hizmetId == h.id && r.randevuDurumu == RandevuDurumu.Tamamlandi),
                toplamGelir = context.Randevular.Count(r => r.hizmetId == h.id && r.randevuDurumu == RandevuDurumu.Tamamlandi) * h.ucreti
            }).ToList();
        }
    }
}