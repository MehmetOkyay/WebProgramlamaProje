using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public interface IEvcilHayvanServis
    {
        public EvcilHayvan ekle(EvcilHayvan evcilHayvan);
        public EvcilHayvan guncelle(EvcilHayvan evcilHayvan);
        public void sil(int id);
        public List<EvcilHayvan> evcilHayvanListele();
        public EvcilHayvan evcilHayvanGetir(int id);
        public List<AsiKaydi> asiKaydiListele(int evcilHayvanId);
        public AsiKaydi asiKaydiEkle(int evcilHayvanId, AsiKaydi asiKaydi);
        public AsiKaydi asiKaydiGuncelle(int evcilHayvanId, AsiKaydi asiKaydi);
        public void asiKaydiSil(int evcilHayvanId, int asiKaydiId);
    }
}
