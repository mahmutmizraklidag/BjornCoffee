using System.ComponentModel.DataAnnotations;

namespace BjornCoffee.Entities
{
    public class JobApplication
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Yaşadığı şehir zorunludur.")]
        [Display(Name = "Yaşadığı Şehir")]
        public string City { get; set; }

        [Required(ErrorMessage = "Askerlik durumu zorunludur.")]
        [Display(Name = "Askerlik Durumu")]
        public string MilitaryStatus { get; set; }

        [Required(ErrorMessage = "Eğitim durumu zorunludur.")]
        [Display(Name = "Eğitim Durumu")]
        public string EducationStatus { get; set; }

        // 📌 Yeni Eklenenler

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [MinLength(10, ErrorMessage = "Telefon numarası en az 10 haneli olmalıdır.")]
        [RegularExpression(@"^(05\d{9})$", ErrorMessage = "Telefon 05xxxxxxxxx formatında olmalıdır.")]
        [Display(Name = "Telefon Numarası")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Email adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
        public string Email { get; set; }
        [Display(Name = "CV Dosya Yolu")]

        public string? CvFilePath { get; set; }
    }
}
