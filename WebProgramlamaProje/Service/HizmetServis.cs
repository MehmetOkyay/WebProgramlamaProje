using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public class HizmetServis : IHizmetServis
    {
        List<Hizmet> hizmetListe = new List<Hizmet>();
        public Hizmet hizmetEkle(Hizmet hizmet)
        {
            if (hizmetListe.Count == 0)
                hizmet.id = 1;
            else
                hizmet.id = hizmetListe.Max(h => h.id) + 1;
            hizmetListe.Add(hizmet);
            return hizmet;
        }

        public void hizmetSil(int id)
        {
            var hizmet = hizmetListe.FirstOrDefault(h => h.id == id);
            if (hizmet != null)
            {
                hizmetListe.Remove(hizmet);
            }
        }

        public Hizmet hizmetGuncelle(Hizmet hizmet)
        {
            var mevcutHizmet = hizmetListe.FirstOrDefault(h => h.id == hizmet.id);
            if (mevcutHizmet != null)
            {
                mevcutHizmet.hizmetAdi = hizmet.hizmetAdi;
                mevcutHizmet.süreDakika = hizmet.süreDakika;
                mevcutHizmet.ücreti = hizmet.ücreti;
                mevcutHizmet.klinik = hizmet.klinik;
            }
            return mevcutHizmet;
        }

        public List<Hizmet> hizmetListele()
        {
            return hizmetListe;
        }

        public Hizmet hizmetGetir(int id)
        {
            return hizmetListe.FirstOrDefault(h => h.id == id);
        }
    }
}