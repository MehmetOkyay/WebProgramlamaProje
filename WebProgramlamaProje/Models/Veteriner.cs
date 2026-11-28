namespace WebProgramlamaProje.Models
{
    public class Veteriner
    {
        public int id { get; set; }
        public String uzmanlikAlani { get; set; }
        public List<Hizmet> hizmet { get; set; } = new List<Hizmet>();
        public List<String> müsaitSaatler { get; set; } = new List<String>();
    }
}
