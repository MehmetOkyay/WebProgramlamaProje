using WebProgramlamaProje.Models;
using WebProgramlamaProje.Data;

namespace WebProgramlamaProje.Service
{
    public class HizmetServis : IHizmetServis
    {
        private AppDbContext context;

        public HizmetServis (AppDbContext context)
        {
            this.context = context;
        }
        
        public Hizmet hizmetEkle(Hizmet hizmet)
        {
            context.Hizmetler.Add(hizmet);
            context.SaveChanges();
            return hizmet;
        }

        public void hizmetSil(int id)
        {
            var hizmet = context.Hizmetler.FirstOrDefault(h => h.id == id);
            if (hizmet != null)
            {
                context.Hizmetler.Remove(hizmet);
                context.SaveChanges();
            }
        }

        public Hizmet hizmetGuncelle(Hizmet hizmet)
        {
            var mevcutHizmet = context.Hizmetler.FirstOrDefault(h => h.id == hizmet.id);
            if (mevcutHizmet != null)
            {
                mevcutHizmet.hizmetAdi = hizmet.hizmetAdi;
                mevcutHizmet.sureDakika = hizmet.sureDakika;
                mevcutHizmet.ucreti = hizmet.ucreti;
                
                context.SaveChanges();
            }
            return mevcutHizmet;
        }

        public List<Hizmet> hizmetListele()
        {
            return context.Hizmetler.ToList();
        }

        public Hizmet hizmetGetir(int id)
        {
            return context.Hizmetler.FirstOrDefault(h => h.id == id);
        }
    }
}