using System.ComponentModel.DataAnnotations;

namespace BjornCoffee.Entities
{
    public class Slider
    {
        public int Id { get; set; }
        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Lütfen başlık giriniz.")]
        public string Description { get; set; }
        [Display(Name = "Resim")]
        public string? Image { get; set; }

        [Display(Name = "Dil")]
        [Required(ErrorMessage = "Lütfen bir dil seçiniz.")]
        public Language Language { get; set; }
    }
}
