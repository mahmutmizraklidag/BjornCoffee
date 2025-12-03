using System.ComponentModel.DataAnnotations;

namespace BjornCoffee.Entities
{
    public class Branches
    {
        public int Id { get; set; }
        [Display(Name = "Şube Adı")]
        public string Name { get; set; }

        [Display(Name = "Fotoğraf")]
        public string? Image { get; set; }
        [Display(Name = "Adres")]
        public string? Address { get; set; }
        [Display(Name = "Telefon Numarası")]
        public string? Phone { get; set; }
        [Display(Name = "E-posta Adresi")]
        public string? Email { get; set; }
        [Display(Name = "Harita Linki")]
        public string? mapLink { get; set; }
        [Display(Name = "Dil")]
        [Required(ErrorMessage = "Lütfen bir dil seçiniz.")]
        public Language Language { get; set; }
    }
}
