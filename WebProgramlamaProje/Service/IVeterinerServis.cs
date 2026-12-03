using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public interface IVeterinerServis
    {
        public Veteriner ekle(Veteriner veteriner);
        public Veteriner guncelle(Veteriner veteriner);
        public void sil(int id);
        public List<Veteriner> veterinerListele();
        public Veteriner veterinerGetir(int id);
        public List<Hizmet> hizmetListele(int veterinerId);
        public MusaitZamanlar musaitZamanEkle(int veterinerId, DateOnly tarih, TimeOnly baslangicSaati, TimeOnly bitisSaati);
        public List<MusaitZamanlar> gunlukMusaitZamanListele(int veterinerId, DateOnly tarih);
        public List<MusaitZamanlar> tumMusaitZamanlariniGetir(int veterinerId);
        public List<MusaitZamanlar> zamanAraligiMusaitZamanListele (int veterinerId, DateOnly baslangicTarihi, DateOnly bitisTarihi);
    }
}
