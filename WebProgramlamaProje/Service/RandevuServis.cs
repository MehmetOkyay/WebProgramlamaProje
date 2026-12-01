using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public class RandevuServis
    {
        List<Randevu> randevuListe = new List<Randevu>();
        public RandevuDurumu randevuEkle(Randevu randevu)
        {
            if (randevuListe.Count == 0)
                randevu.id = 1;
            else
                randevu.id = randevuListe.Max(r => r.id) + 1;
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

        public Randevu randevuDuzenle(Randevu randevu)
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
