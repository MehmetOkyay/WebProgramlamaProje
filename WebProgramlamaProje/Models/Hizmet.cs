using System.ComponentModel.DataAnnotations;

namespace WebProgramlamaProje.Models
{
    public class Hizmet
    {
        public int id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Hizmet Adı")]
        public string hizmetAdi { get; set; }

        [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalıdır.")]
        [Display(Name = "Süre (dk)")]
        public int sureDakika { get; set; }

        [Range(0, 100000, ErrorMessage = "Ücret 0 ile 100000 arasında olmalıdır.")]
        [Display(Name = "Ücret (TL)")]
        public int ucreti { get; set; }
        public Klinik? klinik { get; set; }
    }
}
