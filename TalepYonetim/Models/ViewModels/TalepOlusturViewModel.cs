using System.ComponentModel.DataAnnotations;

namespace TalepYonetim.Models.ViewModels
{
    // Yeni talep formunun verisi. Durum, oluşturan kişi, tarih gibi alanlar formdan alınmaz, controller'da atanır.
    public class TalepOlusturViewModel
    {
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Başlık 5 ile 200 karakter arasında olmalıdır.")]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; } = "";

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [MinLength(10, ErrorMessage = "Açıklama en az 10 karakter olmalıdır.")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } = "";

        [Required(ErrorMessage = "Kategori seçiniz.")]
        [Display(Name = "Kategori")]
        public int? KategoriId { get; set; }

        [Required(ErrorMessage = "Öncelik seçiniz.")]
        [Display(Name = "Öncelik")]
        public string Oncelik { get; set; } = "Orta";
    }
}
