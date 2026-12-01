namespace WebProgramlamaProje.Models
{
    public class Hizmet
    {
        public int id { get; set; }
        public string hizmetAdi { get; set; }
        public int süreDakika { get; set; }
        public int ücreti { get; set; }
        public Klinik? klinik { get; set; }
    }
}
