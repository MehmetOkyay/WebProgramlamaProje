namespace WebProgramlamaProje.Models
{
    public class Klinik
    {
        public int id { get; set; }
        public string calismaSaati { get; set; }
        public List<Hizmet> hizmet { get; set; } = new List<Hizmet>();

    }
}
