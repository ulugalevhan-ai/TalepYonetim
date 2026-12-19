using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TalepYonetim.Models;

namespace TalepYonetim.Controllers
{
    // Kategori işlemlerini sadece Yönetici yapabilir. Başka rol girmeye çalışırsa Erişim Engellendi sayfasına düşer.
    [Authorize(Roles = "Yonetici")]
    public class KategoriController : Controller
    {
        private readonly TalepYonetimContext _db;

        public KategoriController(TalepYonetimContext db)
        {
            _db = db;
        }

        // GET /Kategori -> kategori listesi (her kategorinin kaç talebi olduğunu da göstermek için Talepler'i Include ediyoruz)
        public async Task<IActionResult> Index()
        {
            var liste = await _db.Kategoriler
                .Include(k => k.Talepler)
                .OrderBy(k => k.KategoriAdi)
                .ToListAsync();
            return View(liste);
        }

        // GET /Kategori/Ekle
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        // POST /Kategori/Ekle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(string kategoriAdi)
        {
            kategoriAdi = (kategoriAdi ?? "").Trim();

            if (kategoriAdi.Length < 2)
                ModelState.AddModelError("kategoriAdi", "Kategori adı en az 2 karakter olmalıdır.");
            else if (await _db.Kategoriler.AnyAsync(k => k.KategoriAdi == kategoriAdi))
                ModelState.AddModelError("kategoriAdi", "Bu isimde bir kategori zaten var.");

            if (!ModelState.IsValid)
            {
                ViewData["KategoriAdi"] = kategoriAdi;
                return View();
            }

            _db.Kategoriler.Add(new Kategoriler { KategoriAdi = kategoriAdi });
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Kategori eklendi.";
            return RedirectToAction("Index");
        }

        // GET /Kategori/Duzenle/5
        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var kategori = await _db.Kategoriler.FindAsync(id);
            if (kategori == null)
                return NotFound();

            return View(kategori);
        }

        // POST /Kategori/Duzenle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(int id, string kategoriAdi)
        {
            var kategori = await _db.Kategoriler.FindAsync(id);
            if (kategori == null)
                return NotFound();

            kategoriAdi = (kategoriAdi ?? "").Trim();

            if (kategoriAdi.Length < 2)
                ModelState.AddModelError("kategoriAdi", "Kategori adı en az 2 karakter olmalıdır.");
            else if (await _db.Kategoriler.AnyAsync(k => k.KategoriAdi == kategoriAdi && k.KategoriId != id))
                ModelState.AddModelError("kategoriAdi", "Bu isimde bir kategori zaten var.");

            if (!ModelState.IsValid)
                return View(kategori);

            kategori.KategoriAdi = kategoriAdi;
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Kategori güncellendi.";
            return RedirectToAction("Index");
        }

        // POST /Kategori/Sil  (AJAX ile çağrılır, sayfa yenilenmez, JSON döner)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var kategori = await _db.Kategoriler
                .Include(k => k.Talepler)
                .FirstOrDefaultAsync(k => k.KategoriId == id);

            if (kategori == null)
                return Json(new { basarili = false, mesaj = "Kategori bulunamadı." });

            // Bu kategoriye bağlı talep varsa silmeye izin vermiyoruz (veritabanındaki FK de buna izin vermez)
            if (kategori.Talepler.Any())
                return Json(new { basarili = false, mesaj = "Bu kategoriye bağlı talepler olduğu için silinemez." });

            _db.Kategoriler.Remove(kategori);
            await _db.SaveChangesAsync();

            return Json(new { basarili = true, mesaj = "Kategori silindi." });
        }
    }
}
