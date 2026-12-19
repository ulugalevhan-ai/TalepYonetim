using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TalepYonetim.Models;

namespace TalepYonetim.Controllers
{
    // Yorum ekleme. Sadece AJAX ile çağrılır, View döndürmez, JSON döndürür.
    [Authorize]
    public class YorumController : Controller
    {
        private readonly TalepYonetimContext _db;

        public YorumController(TalepYonetimContext db)
        {
            _db = db;
        }

        // POST /Yorum/Ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(int talepId, string metin)
        {
            metin = (metin ?? "").Trim();
            if (metin.Length == 0 || metin.Length > 1000)
                return Json(new { basarili = false, mesaj = "Yorum 1 ile 1000 karakter arasında olmalıdır." });

            var talep = await _db.Talepler.FindAsync(talepId);
            if (talep == null)
                return Json(new { basarili = false, mesaj = "Talep bulunamadı." });

            var kullaniciId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Sadece talebi görebilen kişi yorum yapabilir (TalepController'daki kuralın aynısı)
            var izinli = User.IsInRole("Yonetici")
                      || (User.IsInRole("DestekUzmani") && talep.AtananUzmanId == kullaniciId)
                      || (User.IsInRole("TalepSahibi") && talep.OlusturanId == kullaniciId);
            if (!izinli)
                return Json(new { basarili = false, mesaj = "Bu talebe yorum yapma yetkiniz yok." });

            var yorum = new Yorumlar
            {
                TalepId = talepId,
                KullaniciId = kullaniciId,
                Metin = metin,
                OlusturmaTarihi = DateTime.Now
            };
            _db.Yorumlar.Add(yorum);
            await _db.SaveChangesAsync();

            // Sayfa yenilenmeden listeye eklenebilsin diye yeni yorumun bilgilerini geri gönderiyoruz
            return Json(new
            {
                basarili = true,
                adSoyad = User.Identity!.Name,
                tarih = yorum.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"),
                metin = yorum.Metin
            });
        }
    }
}
