using System.ComponentModel.DataAnnotations;

namespace TalepYonetim.Models.ViewModels
{
    // Yöneticinin yeni kullanıcı eklerken kullandığı form. Kayıt formundan farkı: rol seçilebiliyor.
    public class KullaniciEkleViewModel
    {
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = "";

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Geçici Şifre")]
        public string Sifre { get; set; } = "";

        [Required(ErrorMessage = "Rol seçiniz.")]
        [Display(Name = "Rol")]
        public int? RolId { get; set; }
    }
}
