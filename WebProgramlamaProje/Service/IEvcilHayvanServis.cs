using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public interface IEvcilHayvanServis
    {
        public EvcilHayvan evcilHayvanEkle(EvcilHayvan evcilHayvan);
        public EvcilHayvan evcilHayvanGuncelle(EvcilHayvan evcilHayvan);
        public void  evcilHayvanSil(int id);
        public List<EvcilHayvan> evcilHayvanListele();
        public EvcilHayvan evcilHayvanGetir(int id);
        public List<AsiKaydi> asiKaydiListele(int evcilHayvanId);
        public AsiKaydi asiKaydiEkle(int evcilHayvanId, AsiKaydi asiKaydi);
        public AsiKaydi asiKaydiGuncelle(int evcilHayvanId, AsiKaydi asiKaydi);
        public void asiKaydiSil(int evcilHayvanId, int asiKaydiId);
        public int? hayvanSahibiId(string kullaniciId);
        public List<EvcilHayvan> kullanicininHayvanlariniListele(string kullaniciId);
        public EvcilHayvan? kullanicininHayvaniniGetir(int id, string kullaniciId);
    }
}
