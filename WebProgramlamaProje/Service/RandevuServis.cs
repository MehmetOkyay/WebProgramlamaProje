using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public class RandevuServis : IRandevuServis
    {
        private IHizmetServis hizmetServis;
        private IVeterinerServis veterinerServis;
        public RandevuServis(IHizmetServis hizmetServis, IVeterinerServis veterinerServis)
        {
            this.hizmetServis = hizmetServis;
            this.veterinerServis = veterinerServis;
        }

        List<Randevu> randevuListe = new List<Randevu>();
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

            bool cakismaVarMi = randevuListe.Any(r => r.veterinerId == randevu.veterinerId && r.randevuTarihi == randevu.randevuTarihi &&
                ((randevu.baslangicZamani >= r.baslangicZamani && randevu.baslangicZamani < r.bitisZamani) ||
                (randevu.bitisZamani > r.baslangicZamani && randevu.bitisZamani <= r.bitisZamani) ||
                (randevu.baslangicZamani < r.baslangicZamani && randevu.bitisZamani > r.bitisZamani)));
            if (cakismaVarMi)
                throw new Exception("Seçilen saatler başka bir randevu ile çakışıyor");

            if (randevuListe.Count == 0)
                randevu.id = 1;
            else
                randevu.id = randevuListe.Max(r => r.id) + 1;

            randevu.randevuDurumu = RandevuDurumu.Beklemede;
            randevuListe.Add(randevu);
            return RandevuDurumu.Beklemede;
        }

        public void randevuSil(int id)
        {
            var randevu = randevuListe.FirstOrDefault(r => r.id == id);
            if (randevu != null)
            {
                randevuListe.Remove(randevu);
            }
        }

        public Randevu randevuGuncelle(Randevu randevu)
        {
            var mevcutRandevu = randevuListe.FirstOrDefault(r => r.id == randevu.id);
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
            }
            return mevcutRandevu;
        }

        public RandevuDurumu onayla(int id)
        {
            var randevu = randevuListe.FirstOrDefault(r => r.id == id);

            if (randevu == null)
                throw new Exception("Randevu bulunamadı");

            else if (randevu.randevuDurumu != RandevuDurumu.Beklemede)
                throw new Exception("Beklemede olmayan randevu onaylanamaz");

            randevu.randevuDurumu = RandevuDurumu.Onaylandi;   
            return randevu.randevuDurumu;
        }   

        public RandevuDurumu iptal(int id)
        {
            var randevu = randevuListe.FirstOrDefault(r => r.id == id);

            if (randevu == null)
                throw new Exception("Randevu bulunamadı");
            else if (randevu.randevuDurumu == RandevuDurumu.Tamamlandi || randevu.randevuDurumu == RandevuDurumu.IptalEdildi)
                throw new Exception("Tamamlanan veya iptal edilen randevu iptal edilemez");

            randevu.randevuDurumu = RandevuDurumu.IptalEdildi;
            return randevu.randevuDurumu;
        }

        public RandevuDurumu tamamla(int id)
        {
            var randevu = randevuListe.FirstOrDefault(r => r.id == id);

            if (randevu == null)
                throw new Exception("Randevu bulunamadı");
            else if (randevu.randevuDurumu != RandevuDurumu.Onaylandi)
                throw new Exception("Onaylanmayan randevu tamamlanamaz");

            randevu.randevuDurumu = RandevuDurumu.Tamamlandi;
            return RandevuDurumu.Tamamlandi;
        }

        public List<Randevu> randevuListele()
        {
            return randevuListe;
        }

        public Randevu randevuGetir(int id)
        {
            return randevuListe.FirstOrDefault(r => r.id == id);
        }

        public void randevuNotuEkle(int id, string not)
        {
            var randevu = randevuListe.FirstOrDefault(r => r.id == id);
            if (randevu != null)
            {
                randevu.randevuNotu = not;
            }
        }
    }
}
