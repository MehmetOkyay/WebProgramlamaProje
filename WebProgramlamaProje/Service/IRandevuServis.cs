using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public interface IRandevuServis
    {
        public RandevuDurumu randevuOlustur(int evcilHayvanId, int veterinerId, int hayvanSahibiId, DateTime randevuTarihi);
        public void randevuSil(int id);
        public void randevuDuzenle(Randevu randevu);
        public RandevuDurumu onayla(int id);
        public RandevuDurumu iptal(int id);
        public RandevuDurumu tamamla(int id);
        public List<Randevu> randevuListele();
        public Randevu randevuGetir(int id);
        public void randevuNotuEkle(int id, string not);
    }
}