namespace WebProgramlamaProje.Models
{
    public class Randevu
    {
        public int id { get; set; }
        public string aciklama { get; set; }
        public DateTime randevuTarihi { get; set; }
        public EvcilHayvan evcilHayvan { get; set; }
        public Veteriner veteriner { get; set; } 
    }
}
