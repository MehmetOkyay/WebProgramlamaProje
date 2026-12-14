using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public interface IRandevuServis
    {
        public RandevuDurumu randevuEkle(Randevu randevu);
        public void randevuSil(int id);
        public Randevu randevuGuncelle(Randevu randevu);
        public RandevuDurumu onayla(int id);
        public RandevuDurumu iptal(int id);
        public RandevuDurumu tamamla(int id);
        public List<Randevu> randevuListele();
        public Randevu randevuGetir(int id);
        public void randevuNotuEkle(int id, string not);
        public List<Randevu> kullaniciRandevulariListele(string kullaniciId);
        public bool randevuKullanicininMi(int randevuId, string kullaniciId);
        public List<HizmetRaporu> hizmetRaporu();
    }
}