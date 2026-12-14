using WebProgramlamaProje.Models;
using WebProgramlamaProje.Data;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace WebProgramlamaProje.Service
{
    public class EvcilHayvanServis : IEvcilHayvanServis
    {
        private AppDbContext context;
        public EvcilHayvanServis(AppDbContext context)
        {
            this.context = context;
        }
        public EvcilHayvan evcilHayvanEkle (EvcilHayvan evcilHayvan)
        {
            context.EvcilHayvanlar.Add(evcilHayvan);
            context.SaveChanges();
            return evcilHayvan;
        }

        public EvcilHayvan evcilHayvanGuncelle(EvcilHayvan evcilHayvan)
        {
            var mevcutEvcilHayvan = context.EvcilHayvanlar.FirstOrDefault(e => e.id == evcilHayvan.id);
            if (mevcutEvcilHayvan != null)
            {
                mevcutEvcilHayvan.ad = evcilHayvan.ad;
                mevcutEvcilHayvan.hayvanSahibiId = evcilHayvan.hayvanSahibiId;
                mevcutEvcilHayvan.tur = evcilHayvan.tur;
                mevcutEvcilHayvan.irk = evcilHayvan.irk;
                mevcutEvcilHayvan.dogumTarihi = evcilHayvan.dogumTarihi;
                mevcutEvcilHayvan.cinsiyet = evcilHayvan.cinsiyet;
                mevcutEvcilHayvan.kilo = evcilHayvan.kilo;
                
                context.SaveChanges();
            }
            return mevcutEvcilHayvan;
        }

        public void evcilHayvanSil(int id)
        {
            var evcilHayvan = context.EvcilHayvanlar.FirstOrDefault(e => e.id == id);
            if (evcilHayvan != null)
            {
                context.EvcilHayvanlar.Remove(evcilHayvan);
                context.SaveChanges();
            }
        }

        public List<EvcilHayvan> evcilHayvanListele()
        {
            return context.EvcilHayvanlar.Include(e => e.asiKayitlari).ToList();
        }

        public EvcilHayvan evcilHayvanGetir(int id)
        {
            return context.EvcilHayvanlar.Include(e => e.asiKayitlari).FirstOrDefault(e => e.id == id);
        }

        public List<AsiKaydi> asiKaydiListele(int evcilHayvanId)
        {
            var evcilHayvan = evcilHayvanGetir(evcilHayvanId);
            return evcilHayvan?.asiKayitlari ?? new List<AsiKaydi>();
        }

        public AsiKaydi asiKaydiEkle(int evcilHayvanId, AsiKaydi asiKaydi)
        {
            var evcilHayvan = evcilHayvanGetir(evcilHayvanId);
            if (evcilHayvan != null)
            {
                evcilHayvan.asiKayitlari.Add(asiKaydi);
                context.SaveChanges();
            }
            else
                throw new Exception("Evcil Hayvan Bulunamadı.");
            
            return asiKaydi;
        }

        public AsiKaydi asiKaydiGuncelle(int evcilHayvanId, AsiKaydi asiKaydi)
        {
            var evcilHayvan = evcilHayvanGetir(evcilHayvanId);

            if (evcilHayvan != null)
            {
                var mevcutAsiKaydi = evcilHayvan.asiKayitlari.FirstOrDefault(a => a.id == asiKaydi.id);
                if (mevcutAsiKaydi != null)
                {
                    mevcutAsiKaydi.asiAdi = asiKaydi.asiAdi;
                    mevcutAsiKaydi.asiTarihi = asiKaydi.asiTarihi;
                    mevcutAsiKaydi.sonrakiAsiTarihi = asiKaydi.sonrakiAsiTarihi;
                    mevcutAsiKaydi.aciklama = asiKaydi.aciklama;
                    
                    context.SaveChanges();
                }
            }
            return asiKaydi;
        }   

        public void asiKaydiSil(int evcilHayvanId, int asiKaydiId)
        {
            var evcilHayvan = evcilHayvanGetir(evcilHayvanId);
            var asiKaydi = context.AsiKayitlari.FirstOrDefault(a => a.id == asiKaydiId);
            if (evcilHayvan != null)
            {
                if (asiKaydi != null)
                {
                    context.AsiKayitlari.Remove(asiKaydi);
                    context.SaveChanges();
                }
            }
        }

        public int? hayvanSahibiId(string kullaniciId)
        {
            var sahip = context.HayvanSahipleri.FirstOrDefault(h => h.kullaniciId == kullaniciId);

            return sahip?.id;
        }

        public List<EvcilHayvan> kullanicininHayvanlariniListele(string kullaniciId)
        {
            return context.EvcilHayvanlar.Include(e => e.asiKayitlari).Where(e => context.HayvanSahipleri.Any(h => h.id == e.hayvanSahibiId && h.kullaniciId == kullaniciId)).ToList();
        }

        public EvcilHayvan? kullanicininHayvaniniGetir(int id, string kullaniciId)
        {
            return context.EvcilHayvanlar.Include(e => e.asiKayitlari).FirstOrDefault(e => e.id == id && context.HayvanSahipleri.Any(h => h.id == e.hayvanSahibiId && h.kullaniciId == kullaniciId));
        }
    }  
}