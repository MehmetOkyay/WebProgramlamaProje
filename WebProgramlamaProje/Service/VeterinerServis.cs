using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public class VeterinerServis : IVeterinerServis
    {
        List<Veteriner> veterinerListe = new List<Veteriner>();

        public Veteriner veterinerEkle(Veteriner veteriner)
        {
            if (veterinerListe.Count == 0)
                veteriner.id = 1;
            else
                veteriner.id = veterinerListe.Max(v => v.id) + 1;

            veterinerListe.Add(veteriner);
            return veteriner;
        }

        public Veteriner veterinerGuncelle(Veteriner veteriner)
        {
            var mevcutVeteriner = veterinerListe.FirstOrDefault(v => v.id == veteriner.id);
            if (mevcutVeteriner != null)
            {
                mevcutVeteriner.ad = veteriner.ad;
                mevcutVeteriner.soyad = veteriner.soyad;
                mevcutVeteriner.uzmanlikAlani = veteriner.uzmanlikAlani;
                mevcutVeteriner.hizmet = veteriner.hizmet;
                mevcutVeteriner.müsaitSaatler = veteriner.müsaitSaatler;
                mevcutVeteriner.Klinik = veteriner.Klinik;
            }
            return mevcutVeteriner;
        }   

        public void veterinerSil(int id)
        {
            var veteriner = veterinerListe.FirstOrDefault(v => v.id == id);
            if (veteriner != null)
            {
                veterinerListe.Remove(veteriner);
            }
        }

        public List<Veteriner> veterinerListele()
        {
            return veterinerListe;
        }

        public Veteriner veterinerGetir(int id)
        {
            return veterinerListe.FirstOrDefault(v => v.id == id);
        }

        public List<Hizmet> hizmetListele(int veterinerId)
        {
            var veteriner = veterinerListe.FirstOrDefault(v => v.id == veterinerId);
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
            }
            else
            {
                throw new Exception("Veteriner bulunamadı");
            }
        }  

        public MusaitZamanlar musaitZamanEkle(int veterinerId, DateOnly tarih, TimeOnly baslangicSaati, TimeOnly bitisSaati)
        {
            var veteriner = veterinerListe.FirstOrDefault(v => v.id == veterinerId);
            if (veteriner != null)
            {
                var musaitZaman = new MusaitZamanlar
                {
                    id = veteriner.müsaitSaatler.Count > 0 ? veteriner.müsaitSaatler.Max(m => m.id) + 1 : 1,
                    tarih = tarih,
                    baslangicSaati = baslangicSaati,
                    bitisSaati = bitisSaati
                };
                veteriner.müsaitSaatler.Add(musaitZaman);
                return musaitZaman;
            }
            throw new Exception("Veteriner bulunamadı");
        }

        public List<MusaitZamanlar> gunlukMusaitZamanListele(int veterinerId, DateOnly tarih)
        {
            var veteriner = veterinerListe.FirstOrDefault(v => v.id == veterinerId);
            if (veteriner != null)
            {
                return veteriner.müsaitSaatler.Where(m => m.tarih == tarih).ToList();
            }
            throw new Exception("Veteriner bulunamadı");
        }

        public List<MusaitZamanlar> tumMusaitZamanlariniGetir(int veterinerId)
        {
            var veteriner = veterinerListe.FirstOrDefault(v => v.id == veterinerId);
            if (veteriner != null)
            {
                return veteriner.müsaitSaatler;
            }
            throw new Exception("Veteriner bulunamadı");
        }

        public List<MusaitZamanlar> zamanAraligiMusaitZamanListele(int veterinerId, DateOnly baslangicTarihi, DateOnly bitisTarihi)
        {
            var veteriner = veterinerListe.FirstOrDefault(v => v.id == veterinerId);
            if (veteriner != null)
            {
                return veteriner.müsaitSaatler.Where(m => m.tarih >= baslangicTarihi && m.tarih <= bitisTarihi).ToList();
            }
            throw new Exception("Veteriner bulunamadı");
        }
    }
}