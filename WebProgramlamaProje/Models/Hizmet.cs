namespace WebProgramlamaProje.Models
{
    public class Hizmet
    {
        public int id { get; set; }
        public string hizmetAdi { get; set; }
        public int sureDakika { get; set; }
        public int ucreti { get; set; }
        public Klinik? klinik { get; set; }
    }
}
