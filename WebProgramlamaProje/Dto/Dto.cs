using System.ComponentModel.DataAnnotations;

namespace WebProgramlamaProje.Dto
{
    public class HizmetDto
    {
        public int id { get; set; }
        public string hizmetAdi { get; set; } = "";
        public int hizmetSuresi { get; set; }
        public int hizmetUcreti { get; set; }
    }

    public class HizmetEkleDto
    {
        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir.")]
        public string hizmetAdi { get; set; } = "";

        [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalıdır.")]
        public int hizmetSuresi { get; set; }

        [Range(0, 100000, ErrorMessage = "Ücret 0 ile 100000 arasında olmalıdır.")]
        public int hizmetUcreti { get; set; }
    }

    public class RandevuDto
    {
        public int id { get; set; }
        public DateOnly randevuTarihi { get; set; }
        public TimeOnly baslangicZamani { get; set; }
        public TimeOnly bitisZamani { get; set; }
        public string randevuDurumu { get; set; } = "";
        public string evcilHayvanAdi { get; set; } = "";
        public string veterinerAdSoyad { get; set; } = "";
        public string hizmetAdi { get; set; } = "";
    }

    public class RandevuOlusturmaDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir hayvan seçiniz.")]
        public int evcilHayvanId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir veteriner seçiniz.")]
        public int veterinerId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir hizmet seçiniz.")]
        public int hizmetId { get; set; }
        public DateOnly randevuTarihi { get; set; }
        public TimeOnly baslangicZamani { get; set; }
        [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
        public string? aciklama { get; set; }
    }
}
