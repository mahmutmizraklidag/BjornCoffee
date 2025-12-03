using System.ComponentModel.DataAnnotations;

namespace BjornCoffee.Entities
{
    public class Franchise
    {
        public int Id { get; set; }
        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Lütfen adınızı giriniz.")]
        public string Name { get; set; }
        [Display(Name = "Yaş")]
        [Required(ErrorMessage = "Lütfen yaşınızı giriniz.")]
        public string Age { get; set; }
        [Display(Name = "Telefon Numarası")]
        [Required(ErrorMessage = "Lütfen telefon numaranızı giriniz.")]
        public string Phone { get; set; }
        [Display(Name = "E-posta Adresi")]
        [Required(ErrorMessage = "Lütfen e-posta adresinizi giriniz.")]
        public string Email { get; set; }
        [Display(Name = "Adres")]
        [Required(ErrorMessage = "Lütfen adresinizi giriniz.")]
        public string Address { get; set; }
        [Display(Name = "Mevcut Gelir Kaynağınız")]
        public string? Income { get; set; }
        [Display(Name = "Yatırım Tutarı")]
        public string? InvestmentAmount { get; set; }
        [Display(Name = "Finansman Kaynağı")]
        public string? FundingSource { get; set; }
        [Display(Name = "Franchise İlgisi")]
        public string? Interest { get; set; }
        [Display(Name = "Şehir")]
        [Required(ErrorMessage = "Lütfen şehrinizi giriniz.")]
        public string City { get; set; }
        [Display(Name = "Eklemek İstediğiniz Notlar")]
        public string? Notes { get; set; }
        [Display(Name = "Dil")]
        [Required(ErrorMessage = "Lütfen bir dil seçiniz.")]
        public Language Language { get; set; }

    }
}
