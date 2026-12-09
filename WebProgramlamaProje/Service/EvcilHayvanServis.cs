using WebProgramlamaProje.Models;

namespace WebProgramlamaProje.Service
{
    public class EvcilHayvanServis : IEvcilHayvanServis
    {
        private List<EvcilHayvan> evcilHayvanListe = new List<EvcilHayvan>();
        public EvcilHayvan evcilHayvanEkle (EvcilHayvan evcilHayvan)
        {
            if (evcilHayvanListe.Count == 0)
                evcilHayvan.id = 1;
            else
                evcilHayvan.id = evcilHayvanListe.Max(e => e.id) + 1;
            evcilHayvanListe.Add(evcilHayvan);
            return evcilHayvan;
        }

        public EvcilHayvan evcilHayvanGuncelle(EvcilHayvan evcilHayvan)
        {
            var mevcutEvcilHayvan = evcilHayvanListe.FirstOrDefault(e => e.id == evcilHayvan.id);
            if (mevcutEvcilHayvan != null)
            {
                mevcutEvcilHayvan.ad = evcilHayvan.ad;
                mevcutEvcilHayvan.hayvanSahibiId = evcilHayvan.hayvanSahibiId;
                mevcutEvcilHayvan.tur = evcilHayvan.tur;
                mevcutEvcilHayvan.irk = evcilHayvan.irk;
                mevcutEvcilHayvan.dogumTarhi = evcilHayvan.dogumTarhi;
                mevcutEvcilHayvan.cinsiyet = evcilHayvan.cinsiyet;
                mevcutEvcilHayvan.kilo = evcilHayvan.kilo;
                mevcutEvcilHayvan.asiKayitlari = evcilHayvan.asiKayitlari;
            }
            return mevcutEvcilHayvan;
        }

        public void evcilHayvanSil(int id)
        {
            var evcilHayvan = evcilHayvanListe.FirstOrDefault(e => e.id == id);
            if (evcilHayvan != null)
            {
                evcilHayvanListe.Remove(evcilHayvan);
            }
        }

        public List<EvcilHayvan> evcilHayvanListele()
        {
            return evcilHayvanListe;
        }

        public EvcilHayvan evcilHayvanGetir(int id)
        {
            return evcilHayvanListe.FirstOrDefault(e => e.id == id);
        }

        public List<AsiKaydi> asiKaydiListele(int evcilHayvanId)
        {
            var evcilHayvan = evcilHayvanListe.FirstOrDefault(e => e.id == evcilHayvanId);
            return evcilHayvan?.asiKayitlari ?? new List<AsiKaydi>();
        }

        public AsiKaydi asiKaydiEkle(int evcilHayvanId, AsiKaydi asiKaydi)
        {
            var evcilHayvan = evcilHayvanGetir(evcilHayvanId);
            if (evcilHayvan != null)
            {
                if (evcilHayvan.asiKayitlari.Count == 0)
                    asiKaydi.id = 1;
                else
                    asiKaydi.id = evcilHayvan.asiKayitlari.Max(a => a.id) + 1;
                evcilHayvan.asiKayitlari.Add(asiKaydi);
            }
            else
            {
                throw new Exception("Evcil Hayvan Bulunamadı.");
            }
            return asiKaydi;
        }

        public AsiKaydi asiKaydiGuncelle(int evcilHayvanId, AsiKaydi asiKaydi)
        {
            var evcilHayvan = evcilHayvanListe.FirstOrDefault(e => e.id == evcilHayvanId);
            if (evcilHayvan != null)
            {
                var mevcutAsiKaydi = evcilHayvan.asiKayitlari.FirstOrDefault(a => a.id == asiKaydi.id);
                if (mevcutAsiKaydi != null)
                {
                    mevcutAsiKaydi.asiAdi = asiKaydi.asiAdi;
                    mevcutAsiKaydi.asiTarihi = asiKaydi.asiTarihi;
                    mevcutAsiKaydi.sonrakiAsiTarihi = asiKaydi.sonrakiAsiTarihi;
                    mevcutAsiKaydi.aciklama = asiKaydi.aciklama;
                    mevcutAsiKaydi.klinik = asiKaydi.klinik;
                }
            }
            return asiKaydi;
        }   

        public void asiKaydiSil(int evcilHayvanId, int asiKaydiId)
        {
            var evcilHayvan = evcilHayvanListe.FirstOrDefault(e => e.id == evcilHayvanId);
            if (evcilHayvan != null)
            {
                var asiKaydi = evcilHayvan.asiKayitlari.FirstOrDefault(a => a.id == asiKaydiId);
                if (asiKaydi != null)
                {
                    evcilHayvan.asiKayitlari.Remove(asiKaydi);
                }
            }
        }
    }
}