using System.ComponentModel.DataAnnotations;

namespace WebProgramlamaProje.Models
{
    public class EvcilHayvan
    {
        public int id { get; set; }

        [Required(ErrorMessage = "Hayvanın adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        [Display(Name = "Ad")]
        public string ad { get; set; }
        public int hayvanSahibiId { get; set; }

        [Required(ErrorMessage = "Tür zorunludur.")]
        [StringLength(50, ErrorMessage = "Tür en fazla 50 karakter olabilir.")]
        [Display(Name = "Tür")]
        public string tur { get; set; }

        [Required(ErrorMessage = "Irk zorunludur.")]
        [StringLength(50, ErrorMessage = "Irk en fazla 50 karakter olabilir.")]
        [Display(Name = "Irk")]
        public string irk { get; set; }

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [Display(Name = "Doğum Tarihi")]
        public DateTime dogumTarihi { get; set; }

        [Required(ErrorMessage = "Cinsiyet zorunludur.")]
        [Display(Name = "Cinsiyet")]
        public string cinsiyet { get; set; }

        [Required(ErrorMessage = "Kilo zorunludur.")]
        [RegularExpression(@"^\d+([.,]\d+)?$", ErrorMessage = "Kilo bir sayı olmalıdır (örn. 4,5).")]
        [Display(Name = "Kilo (kg)")]
        public string kilo { get; set; }
        public List<AsiKaydi> asiKayitlari { get; set; } = new List<AsiKaydi>();
    }   
}
