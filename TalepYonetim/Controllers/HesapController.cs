using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TalepYonetim.Models;
using TalepYonetim.Models.ViewModels;

namespace TalepYonetim.Controllers
{
    // Sadece hesapla ilgili işler: giriş, kayıt, çıkış. (Her varlık / iş alanı için ayrı controller.)
    public class HesapController : Controller
    {
        private readonly TalepYonetimContext _db;
        private readonly PasswordHasher<Kullanicilar> _hasher = new();

        // TalepYonetimContext, Program.cs'te kaydettiğimiz için buraya otomatik gelir (dependency injection).
        public HesapController(TalepYonetimContext db)
        {
            _db = db;
        }

        // GET /Hesap/Giris  -> giriş formunu göster
        [HttpGet]
        public IActionResult Giris(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST /Hesap/Giris -> formdan gelen bilgiyi kontrol et
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(GirisViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            // Kullanıcıyı rolüyle birlikte getir (Include = ilişkili tabloyu da çek)
            var kullanici = await _db.Kullanicilar
                .Include(k => k.Rol)
                .FirstOrDefaultAsync(k => k.Email == model.Email);

            // Kullanıcı yoksa ya da girilen şifre kayıtlı hash ile uyuşmuyorsa hata
            if (kullanici == null ||
                _hasher.VerifyHashedPassword(kullanici, kullanici.SifreHash, model.Sifre) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View(model);
            }

            if (!kullanici.AktifMi)
            {
                ModelState.AddModelError("", "Hesabınız pasif durumda. Yöneticiyle iletişime geçin.");
                return View(model);
            }

            // Claim = kullanıcı hakkında çereze yazılan bilgiler. Role claim'i yetki kontrolünde kullanılır.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, kullanici.KullaniciId.ToString()),
                new Claim(ClaimTypes.Name, kullanici.AdSoyad),
                new Claim(ClaimTypes.Email, kullanici.Email),
                new Claim(ClaimTypes.Role, kullanici.Rol.RolAdi)
            };

            var kimlik = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(kimlik));

            // Sadece kendi sitemizdeki bir adrese geri dön (başka siteye yönlendirme saldırısını önler)
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // GET /Hesap/Kayit -> kayıt formunu göster
        [HttpGet]
        public IActionResult Kayit()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // POST /Hesap/Kayit -> yeni kullanıcıyı "TalepSahibi" rolüyle kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kayit(KayitViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _db.Kullanicilar.AnyAsync(k => k.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Bu e-posta ile kayıtlı bir kullanıcı zaten var.");
                return View(model);
            }

            var talepSahibiRolId = await _db.Roller
                .Where(r => r.RolAdi == "TalepSahibi")
                .Select(r => r.RolId)
                .SingleAsync();

            var yeni = new Kullanicilar
            {
                AdSoyad = model.AdSoyad,
                Email = model.Email,
                RolId = talepSahibiRolId,
                AktifMi = true,
                KayitTarihi = DateTime.Now
            };
            yeni.SifreHash = _hasher.HashPassword(yeni, model.Sifre);

            _db.Kullanicilar.Add(yeni);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Kaydınız oluşturuldu, giriş yapabilirsiniz.";
            return RedirectToAction("Giris");
        }

        // POST /Hesap/Cikis -> çerezi sil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Giris");
        }

        // Rolü yetmeyen bir sayfaya girmeye çalışan kullanıcı buraya düşer
        public IActionResult ErisimEngellendi()
        {
            return View();
        }
    }
}
