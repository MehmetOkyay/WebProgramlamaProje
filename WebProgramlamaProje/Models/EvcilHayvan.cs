namespace WebProgramlamaProje.Models
{
    public class EvcilHayvan
    {
        public int id { get; set; }
        public string ad { get; set; }
        public int hayvanSahibiId { get; set; }
        public string tur { get; set; }
        public string irk { get; set; }
        public DateTime dogumTarhi { get; set; }
        public string cinsiyet { get; set; }
        public string kilo { get; set; }
        public List<AsiKaydi> asiKayitlari { get; set; } = new List<AsiKaydi>();
    }   
}
