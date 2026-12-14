using System.ComponentModel.DataAnnotations;

namespace WebProgramlamaProje.Models
{
    public class AsiKaydi
    {
        public int id { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Aşı adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Aşı Adı")]
        public String asiAdi { get; set; }

        [Display(Name = "Aşı Tarihi")]
        [Required(ErrorMessage = "Aşı tarihi zorunludur.")]
        public DateTime asiTarihi { get; set; }

        [Display(Name = "Sonraki Aşı Tarihi")]
        [Required(ErrorMessage = "Sonraki aşı tarihi zorunludur.")]
        public DateTime sonrakiAsiTarihi { get; set; }

        [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? aciklama { get; set; }
        public Klinik? klinik { get; set; }
    }
}
