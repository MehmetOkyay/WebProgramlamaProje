using System.ComponentModel.DataAnnotations;

namespace WebProgramlamaProje.Models
{
    public class Veteriner
    {
        public int id { get; set; }
        public string? kullaniciId { get; set; }

        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        [Display(Name = "Ad")]
        public string ad { get; set; }

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        [Display(Name = "Soyad")]
        public string soyad { get; set; }

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(100, ErrorMessage = "Uzmanlık alanı en fazla 100 karakter olabilir.")]
        [Display(Name = "Uzmanlık Alanı")]
        public String uzmanlikAlani { get; set; }
        public List<Hizmet> hizmet { get; set; } = new List<Hizmet>();
        public List<MusaitZamanlar> müsaitSaatler { get; set; } = new List<MusaitZamanlar>();
        public Klinik? Klinik { get; set; }
    }
}