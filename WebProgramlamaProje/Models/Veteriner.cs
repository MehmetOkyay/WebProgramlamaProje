namespace WebProgramlamaProje.Models
{
    public class Veteriner
    {
        public int id { get; set; }
        public string ad { get; set; }
        public string soyad { get; set; }
        public String uzmanlikAlani { get; set; }
        public List<Hizmet> hizmet { get; set; } = new List<Hizmet>();
        public List<MusaitZamanlar> müsaitSaatler { get; set; } = new List<MusaitZamanlar>();
        public Klinik? Klinik { get; set; }
    }
}