namespace WebProgramlamaProje.Models
{
    public class MusaitZamanlar
    {
        public int id { get; set; }
        public int veterinerId { get; set; }    
        public Veteriner? veteriner { get; set; } = new Veteriner();
        public DateOnly tarih { get; set; }
        public TimeOnly baslangicSaati { get; set; }
        public TimeOnly bitisSaati { get; set; }
    }
}