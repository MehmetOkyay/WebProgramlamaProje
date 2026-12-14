namespace WebProgramlamaProje.Models
{
    public class HayvanSahibi
    {
        public int id { get; set; }
        public String ad { get; set; }
        public String soyad { get; set; }
        public String? kullaniciId { get; set; }
        public List<EvcilHayvan> evcilHayvanlar { get; set; } = new List<EvcilHayvan>();
    }
}
