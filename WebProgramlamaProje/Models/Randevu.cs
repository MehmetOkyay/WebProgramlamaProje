using System.ComponentModel.DataAnnotations;

namespace WebProgramlamaProje.Models
{
    public class Randevu
    {
        public int id { get; set; }

        [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
        public string? aciklama { get; set; }
        public DateOnly randevuTarihi { get; set; }
        public TimeOnly baslangicZamani { get; set; }
        public TimeOnly bitisZamani { get; set; }
        public RandevuDurumu randevuDurumu { get; set; } = RandevuDurumu.Beklemede;

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir hayvan seçiniz.")]
        public int evcilHayvanId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir veteriner seçiniz.")]
        public int veterinerId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir hizmet seçiniz.")]
        public int hizmetId { get; set; }

        [StringLength(500, ErrorMessage = "Muayene notu en fazla 500 karakter olabilir.")]
        public string? randevuNotu { get; set; }
    }
}
