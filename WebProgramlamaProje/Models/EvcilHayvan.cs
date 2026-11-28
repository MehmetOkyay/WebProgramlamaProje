namespace WebProgramlamaProje.Models
{
    public class EvcilHayvan
    {
        public int id { get; set; }
        public string tur { get; set; }
        public string irk { get; set; }
        public DateTime dogumTarhi { get; set; }
        public string kilo { get; set; }
        public List<AsiKayitlari> asiKayitlari { get; set; } = new List<AsiKayitlari>();
    }   
}
