namespace WebProgramlamaProje.Models
{
    public class AsiKaydi
    {
        public int id { get; set; }
        public String asiAdi { get; set; }
        public DateTime asiTarihi { get; set; }
        public DateTime sonrakiAsiTarihi { get; set; }
        public string aciklama { get; set; }
        public Klinik? klinik { get; set; }
    }
}
