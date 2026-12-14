namespace WebProgramlamaProje.Models
{
    public class HizmetRaporu
    {
        public int hizmetId { get; set; }
        public string hizmetAdi { get; set; } = "";
        public int randevuSayisi { get; set; }   
        public int tamamlananSayisi { get; set; }   
        public int toplamGelir { get; set; }
    }
}
