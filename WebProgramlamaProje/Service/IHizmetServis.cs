using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public interface IHizmetServis
    {
        public Hizmet hizmetEkle(Hizmet hizmet);
        public void hizmetSil(int id);
        public Hizmet hizmetGuncelle(Hizmet hizmet);
        public List<Hizmet> hizmetListele();
        public Hizmet hizmetGetir(int id);
    }
}
