using System.ComponentModel.DataAnnotations;

namespace TalepYonetim.Models.ViewModels
{
    // Giriş formunun verisi. Veritabanı tablosu değil, sadece formu taşıyan sınıf.
    public class GirisViewModel
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; } = "";
    }
}
