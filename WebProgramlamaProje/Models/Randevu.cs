namespace WebProgramlamaProje.Models
{
    public class Randevu
    {
        public int id { get; set; }
        public string aciklama { get; set; }
        public DateOnly randevuTarihi { get; set; }
        public TimeOnly baslangicZamani { get; set; }
        public TimeOnly bitisZamani { get; set; }
        public RandevuDurumu randevuDurumu { get; set; } = RandevuDurumu.Beklemede;
        public int evcilHayvanId { get; set; }
        public int veterinerId { get; set; } 
        public int hizmetId { get; set; }
        public string? randevuNotu { get; set; }
    }
}
