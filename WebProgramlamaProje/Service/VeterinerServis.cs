using WebProgramlamaProje.Data;
using Microsoft.EntityFrameworkCore;
using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public class VeterinerServis : IVeterinerServis
    {
        private AppDbContext context;

        public VeterinerServis(AppDbContext context)
        {
            this.context = context;
        }

        public Veteriner veterinerEkle(Veteriner veteriner)
        {  
            context.Veterinerler.Add(veteriner);
            context.SaveChanges();
            return veteriner;
        }

        public Veteriner veterinerGuncelle(Veteriner veteriner)
        {
            var mevcutVeteriner = context.Veterinerler.FirstOrDefault(v => v.id == veteriner.id);
            if (mevcutVeteriner != null)
            {
                mevcutVeteriner.ad = veteriner.ad;
                mevcutVeteriner.soyad = veteriner.soyad;
                mevcutVeteriner.uzmanlikAlani = veteriner.uzmanlikAlani;
                mevcutVeteriner.kullaniciId = veteriner.kullaniciId;

                context.SaveChanges();
            }
            return mevcutVeteriner;
        }   

        public void veterinerSil(int id)
        {
            var veteriner = context.Veterinerler.FirstOrDefault(v => v.id == id);
            if (veteriner != null)
            {
                context.Veterinerler.Remove(veteriner);
                context.SaveChanges();
            }
        }

        public List<Veteriner> veterinerListele()
        {
            return context.Veterinerler.Include(v => v.hizmet).Include(v => v.müsaitSaatler).ToList();
        }

        public Veteriner veterinerGetir(int id)
        {
            return context.Veterinerler.Include(v => v.hizmet).Include(v => v.müsaitSaatler).FirstOrDefault(v => v.id == id);
        }

        public List<Hizmet> hizmetListele(int veterinerId)
        {
            var veteriner = veterinerGetir(veterinerId);
            if (veteriner != null)
            {
                return veteriner.hizmet;
            }
            throw new Exception("Veteriner bulunamadı");
        }

        public void hizmetEkle(int veterinerId, List<Hizmet> hizmetler)
        {
            var veteriner = veterinerGetir(veterinerId);
            if (veteriner != null)
            {
                veteriner.hizmet.Clear();
                veteriner.hizmet.AddRange(hizmetler);
                context.SaveChanges();
            }
            else
            {
                throw new Exception("Veteriner bulunamadı");
            }
        }  

        public MusaitZamanlar musaitZamanEkle(int veterinerId, DateOnly tarih, TimeOnly baslangicSaati, TimeOnly bitisSaati)
        {
            var veteriner = veterinerGetir(veterinerId);
            if (veteriner != null)
            {
                if (baslangicSaati < bitisSaati)
                {
                    var musaitZaman = new MusaitZamanlar
                    {
                        veterinerId = veterinerId,
                        tarih = tarih,
                        baslangicSaati = baslangicSaati,
                        bitisSaati = bitisSaati
                    };
                    context.MusaitZamanlar.Add(musaitZaman);
                    context.SaveChanges();
                    return musaitZaman;
                }
                throw new Exception("Başlangıç saati bitiş saatinden küçük olmalıdır");
            }
            throw new Exception("Veteriner bulunamadı");
        }

        public List<MusaitZamanlar> gunlukMusaitZamanListele(int veterinerId, DateOnly tarih)
        {
            var veteriner =  veterinerGetir(veterinerId);
            if (veteriner != null)
            {
                return context.MusaitZamanlar.Where(m => m.veterinerId == veterinerId && m.tarih == tarih).ToList();
            }
            throw new Exception("Veteriner bulunamadı");
        }

        public List<MusaitZamanlar> tumMusaitZamanlariniGetir(int veterinerId)
        {
            var veteriner = veterinerGetir(veterinerId);
            if (veteriner != null)
            {
                return veteriner.müsaitSaatler;
            }
            throw new Exception("Veteriner bulunamadı");
        }

        public List<MusaitZamanlar> zamanAraligiMusaitZamanListele(int veterinerId, DateOnly baslangicTarihi, DateOnly bitisTarihi)
        {
            var veteriner = veterinerGetir(veterinerId);
            if (veteriner != null)
            {
                return context.MusaitZamanlar.Where(m => m.veterinerId == veterinerId && m.tarih >= baslangicTarihi && m.tarih <= bitisTarihi).ToList();
            }
            throw new Exception("Veteriner bulunamadı");
        }

        public int? kullanicininVeterinerId(string kullaniciId)
        {
            var veteriner = context.Veterinerler.FirstOrDefault(v => v.kullaniciId == kullaniciId);
            return veteriner?.id;
        }
    }
}