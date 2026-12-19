using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TalepYonetim.Models;
using TalepYonetim.Models.ViewModels;

namespace TalepYonetim.Controllers
{
    // Kullanıcı yönetimi: sadece Yönetici. Uzman ve Yönetici hesapları buradan açılır.
    [Authorize(Roles = "Yonetici")]
    public class KullaniciController : Controller
    {
        private readonly TalepYonetimContext _db;
        private readonly PasswordHasher<Kullanicilar> _hasher = new();

        public KullaniciController(TalepYonetimContext db)
        {
            _db = db;
        }

        private int AktifKullaniciId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /Kullanici
        public async Task<IActionResult> Index()
        {
            var liste = await _db.Kullanicilar
                .Include(k => k.Rol)
                .OrderBy(k => k.RolId).ThenBy(k => k.AdSoyad)
                .ToListAsync();

            ViewBag.Roller = await _db.Roller.OrderBy(r => r.RolId).ToListAsync();
            ViewBag.AktifKullaniciId = AktifKullaniciId;
            return View(liste);
        }

        // GET /Kullanici/Ekle
        [HttpGet]
        public async Task<IActionResult> Ekle()
        {
            await RolListesiHazirla();
            return View(new KullaniciEkleViewModel());
        }

        // POST /Kullanici/Ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(KullaniciEkleViewModel model)
        {
            if (await _db.Kullanicilar.AnyAsync(k => k.Email == model.Email))
                ModelState.AddModelError("Email", "Bu e-posta ile kayıtlı bir kullanıcı zaten var.");

            if (model.RolId != null && !await _db.Roller.AnyAsync(r => r.RolId == model.RolId))
                ModelState.AddModelError("RolId", "Geçersiz rol.");

            if (!ModelState.IsValid)
            {
                await RolListesiHazirla();
                return View(model);
            }

            var yeni = new Kullanicilar
            {
                AdSoyad = model.AdSoyad.Trim(),
                Email = model.Email.Trim(),
                RolId = model.RolId!.Value,
                AktifMi = true,
                KayitTarihi = DateTime.Now
            };
            yeni.SifreHash = _hasher.HashPassword(yeni, model.Sifre);

            _db.Kullanicilar.Add(yeni);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Kullanıcı eklendi.";
            return RedirectToAction("Index");
        }

        // POST /Kullanici/RolDegistir (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RolDegistir(int id, int rolId)
        {
            if (id == AktifKullaniciId)
                return Json(new { basarili = false, mesaj = "Kendi rolünüzü değiştiremezsiniz." });

            var kullanici = await _db.Kullanicilar.FindAsync(id);
            if (kullanici == null || !await _db.Roller.AnyAsync(r => r.RolId == rolId))
                return Json(new { basarili = false, mesaj = "Kullanıcı veya rol bulunamadı." });

            kullanici.RolId = rolId;
            await _db.SaveChangesAsync();
            return Json(new { basarili = true, mesaj = kullanici.AdSoyad + " için rol güncellendi. Değişiklik bir sonraki girişte geçerli olur." });
        }

        // POST /Kullanici/AktiflikDegistir (AJAX) -> aktif ise pasif, pasif ise aktif yapar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AktiflikDegistir(int id)
        {
            if (id == AktifKullaniciId)
                return Json(new { basarili = false, mesaj = "Kendi hesabınızı pasif yapamazsınız." });

            var kullanici = await _db.Kullanicilar.FindAsync(id);
            if (kullanici == null)
                return Json(new { basarili = false, mesaj = "Kullanıcı bulunamadı." });

            kullanici.AktifMi = !kullanici.AktifMi;
            await _db.SaveChangesAsync();
            return Json(new { basarili = true, aktifMi = kullanici.AktifMi });
        }

        private async Task RolListesiHazirla()
        {
            var roller = await _db.Roller.OrderBy(r => r.RolId).ToListAsync();
            ViewBag.Roller = new SelectList(roller, "RolId", "RolAdi");
        }
    }
}
