using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TalepYonetim.Models;

namespace TalepYonetim.Controllers
{
    // [Authorize]: bu controller'daki sayfalara sadece giriş yapmış kullanıcılar girebilir.
    [Authorize]
    public class HomeController : Controller
    {
        private readonly TalepYonetimContext _db;

        public HomeController(TalepYonetimContext db)
        {
            _db = db;
        }

        // Ana sayfa = özet panel (dashboard). Sayılar kullanıcının rolüne göre hesaplanır.
        public async Task<IActionResult> Index()
        {
            var kullaniciId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            IQueryable<Talepler> sorgu = _db.Talepler;
            if (User.IsInRole("TalepSahibi"))
                sorgu = sorgu.Where(t => t.OlusturanId == kullaniciId);
            else if (User.IsInRole("DestekUzmani"))
                sorgu = sorgu.Where(t => t.AtananUzmanId == kullaniciId);

            // Duruma göre grupla ve say: { "Açık": 3, "İşlemde": 1, ... }
            var durumSayilari = await sorgu
                .GroupBy(t => t.Durum)
                .Select(g => new { Durum = g.Key, Sayi = g.Count() })
                .ToDictionaryAsync(x => x.Durum, x => x.Sayi);

            ViewBag.DurumSayilari = durumSayilari;
            ViewBag.Toplam = durumSayilari.Values.Sum();

            if (User.IsInRole("Yonetici"))
            {
                ViewBag.AtanmamisSayi = await _db.Talepler.CountAsync(t => t.AtananUzmanId == null);
                ViewBag.KullaniciSayisi = await _db.Kullanicilar.CountAsync();
            }

            // Son 5 talep
            var sonTalepler = await sorgu
                .Include(t => t.Kategori)
                .OrderByDescending(t => t.OlusturmaTarihi)
                .Take(5)
                .ToListAsync();

            return View(sonTalepler);
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
