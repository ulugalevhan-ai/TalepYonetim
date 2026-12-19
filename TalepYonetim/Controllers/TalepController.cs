using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TalepYonetim.Models;
using TalepYonetim.Models.ViewModels;

namespace TalepYonetim.Controllers
{
    // Talep işlemleri. Giriş yapmış herkes girebilir ama her rol farklı şey görür / yapar.
    [Authorize]
    public class TalepController : Controller
    {
        private readonly TalepYonetimContext _db;

        // Veritabanındaki CHECK kısıtıyla aynı değerler
        public static readonly string[] Durumlar = { "Açık", "Atandı", "İşlemde", "Bilgi Bekleniyor", "Kullanıcı Testinde", "Tamamlandı", "İptal Edildi" };

        // Bu durumlara gelen talep kapanmış sayılır, sadece Yönetici değiştirebilir
        public static readonly string[] SonDurumlar = { "Tamamlandı", "İptal Edildi" };
        public static readonly string[] Oncelikler = { "Düşük", "Orta", "Yüksek" };

        public TalepController(TalepYonetimContext db)
        {
            _db = db;
        }

        // Giriş yapan kullanıcının Id'si (girişte çereze yazdığımız NameIdentifier claim'inden okunur)
        private int AktifKullaniciId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Bu kullanıcı bu talebi görebilir mi?
        // Yönetici hepsini, Destek Uzmanı kendisine atananları, Talep Sahibi kendi açtıklarını görür.
        private bool ErisebilirMi(Talepler t)
        {
            if (User.IsInRole("Yonetici")) return true;
            if (User.IsInRole("DestekUzmani")) return t.AtananUzmanId == AktifKullaniciId;
            return t.OlusturanId == AktifKullaniciId;
        }

        // GET /Talep -> rolüne göre filtrelenmiş talep listesi
        public async Task<IActionResult> Index()
        {
            IQueryable<Talepler> sorgu = _db.Talepler
                .Include(t => t.Kategori)
                .Include(t => t.Olusturan)
                .Include(t => t.AtananUzman);

            if (User.IsInRole("TalepSahibi"))
                sorgu = sorgu.Where(t => t.OlusturanId == AktifKullaniciId);
            else if (User.IsInRole("DestekUzmani"))
                sorgu = sorgu.Where(t => t.AtananUzmanId == AktifKullaniciId);
            // Yönetici için filtre yok, hepsini görür

            var liste = await sorgu.OrderByDescending(t => t.OlusturmaTarihi).ToListAsync();
            return View(liste);
        }

        // GET /Talep/Olustur
        [HttpGet]
        [Authorize(Roles = "TalepSahibi")]
        public async Task<IActionResult> Olustur()
        {
            await KategoriListesiHazirla();
            return View(new TalepOlusturViewModel());
        }

        // POST /Talep/Olustur
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "TalepSahibi")]
        public async Task<IActionResult> Olustur(TalepOlusturViewModel model)
        {
            if (!Oncelikler.Contains(model.Oncelik))
                ModelState.AddModelError("Oncelik", "Geçersiz öncelik.");

            if (!ModelState.IsValid)
            {
                await KategoriListesiHazirla();
                return View(model);
            }

            var talep = new Talepler
            {
                Baslik = model.Baslik.Trim(),
                Aciklama = model.Aciklama.Trim(),
                KategoriId = model.KategoriId!.Value,
                Oncelik = model.Oncelik,
                Durum = "Açık",
                OlusturanId = AktifKullaniciId,
                OlusturmaTarihi = DateTime.Now
            };

            // İlk geçmiş kaydı: talep "Açık" olarak oluşturuldu
            talep.TalepGecmisi.Add(new TalepGecmisi
            {
                EskiDurum = null,
                YeniDurum = "Açık",
                DegistirenId = AktifKullaniciId,
                Tarih = DateTime.Now
            });

            _db.Talepler.Add(talep);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Talebiniz oluşturuldu.";
            return RedirectToAction("Detay", new { id = talep.TalepId });
        }

        // GET /Talep/Detay/5
        public async Task<IActionResult> Detay(int id)
        {
            var talep = await _db.Talepler
                .Include(t => t.Kategori)
                .Include(t => t.Olusturan)
                .Include(t => t.AtananUzman)
                .Include(t => t.Yorumlar).ThenInclude(y => y.Kullanici)
                .Include(t => t.TalepGecmisi).ThenInclude(g => g.Degistiren)
                .FirstOrDefaultAsync(t => t.TalepId == id);

            if (talep == null)
                return NotFound();

            if (!ErisebilirMi(talep))
                return Forbid();   // Erişim Engellendi sayfasına yönlendirir

            // Yönetici atama yapabilsin diye aktif destek uzmanlarının listesi
            if (User.IsInRole("Yonetici"))
            {
                var uzmanlar = await _db.Kullanicilar
                    .Where(k => k.Rol.RolAdi == "DestekUzmani" && k.AktifMi)
                    .OrderBy(k => k.AdSoyad)
                    .ToListAsync();
                ViewBag.Uzmanlar = new SelectList(uzmanlar, "KullaniciId", "AdSoyad", talep.AtananUzmanId);
            }

            ViewBag.Durumlar = DurumSecenekleri(talep);
            return View(talep);
        }

        // POST /Talep/DurumGuncelle -> üç rol de kullanabilir, ama her rol farklı durumları seçebilir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(int id, string yeniDurum)
        {
            var talep = await _db.Talepler.FindAsync(id);
            if (talep == null)
                return NotFound();

            if (!ErisebilirMi(talep))
                return Forbid();

            if (!DurumSecenekleri(talep).Contains(yeniDurum))
            {
                TempData["Hata"] = "Bu durumu seçme yetkiniz yok.";
                return RedirectToAction("Detay", new { id });
            }

            if (talep.Durum != yeniDurum)
            {
                // Her durum değişikliği geçmiş tablosuna yazılır (kim, ne zaman, neyden neye)
                _db.TalepGecmisi.Add(new TalepGecmisi
                {
                    TalepId = talep.TalepId,
                    EskiDurum = talep.Durum,
                    YeniDurum = yeniDurum,
                    DegistirenId = AktifKullaniciId,
                    Tarih = DateTime.Now
                });

                talep.Durum = yeniDurum;
                talep.GuncellemeTarihi = DateTime.Now;
                await _db.SaveChangesAsync();
                TempData["Mesaj"] = "Durum güncellendi.";
            }

            return RedirectToAction("Detay", new { id });
        }

        // POST /Talep/Ata -> sadece Yönetici, talebi bir destek uzmanına atar
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Yonetici")]
        public async Task<IActionResult> Ata(int id, int uzmanId)
        {
            var talep = await _db.Talepler.FindAsync(id);
            if (talep == null)
                return NotFound();

            // Seçilen kişi gerçekten aktif bir destek uzmanı mı?
            var uzmanMi = await _db.Kullanicilar
                .AnyAsync(k => k.KullaniciId == uzmanId && k.Rol.RolAdi == "DestekUzmani" && k.AktifMi);

            if (!uzmanMi)
            {
                TempData["Hata"] = "Geçerli bir destek uzmanı seçiniz.";
                return RedirectToAction("Detay", new { id });
            }

            talep.AtananUzmanId = uzmanId;
            talep.GuncellemeTarihi = DateTime.Now;

            // Talep henüz "Açık" ise atanınca durumu otomatik "Atandı" olur
            if (talep.Durum == "Açık")
            {
                _db.TalepGecmisi.Add(new TalepGecmisi
                {
                    TalepId = talep.TalepId,
                    EskiDurum = "Açık",
                    YeniDurum = "Atandı",
                    DegistirenId = AktifKullaniciId,
                    Tarih = DateTime.Now
                });
                talep.Durum = "Atandı";
            }

            await _db.SaveChangesAsync();
            TempData["Mesaj"] = "Talep atandı.";
            return RedirectToAction("Detay", new { id });
        }

        // Talep Sahibi kendi talebini sadece "Açık" durumdayken düzenleyip silebilir.
        // Uzman işe başladıktan sonra talep kilitlenir.
        private bool DuzenlenebilirMi(Talepler t)
        {
            return User.IsInRole("TalepSahibi") && t.OlusturanId == AktifKullaniciId && t.Durum == "Açık";
        }

        // GET /Talep/Duzenle/5
        [HttpGet]
        [Authorize(Roles = "TalepSahibi")]
        public async Task<IActionResult> Duzenle(int id)
        {
            var talep = await _db.Talepler.FindAsync(id);
            if (talep == null)
                return NotFound();

            if (!DuzenlenebilirMi(talep))
                return Forbid();

            // Veritabanı nesnesini form modeline aktar
            var model = new TalepOlusturViewModel
            {
                Baslik = talep.Baslik,
                Aciklama = talep.Aciklama,
                KategoriId = talep.KategoriId,
                Oncelik = talep.Oncelik
            };

            ViewBag.TalepId = id;
            await KategoriListesiHazirla();
            return View(model);
        }

        // POST /Talep/Duzenle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "TalepSahibi")]
        public async Task<IActionResult> Duzenle(int id, TalepOlusturViewModel model)
        {
            var talep = await _db.Talepler.FindAsync(id);
            if (talep == null)
                return NotFound();

            if (!DuzenlenebilirMi(talep))
                return Forbid();

            if (!Oncelikler.Contains(model.Oncelik))
                ModelState.AddModelError("Oncelik", "Geçersiz öncelik.");

            if (!ModelState.IsValid)
            {
                ViewBag.TalepId = id;
                await KategoriListesiHazirla();
                return View(model);
            }

            talep.Baslik = model.Baslik.Trim();
            talep.Aciklama = model.Aciklama.Trim();
            talep.KategoriId = model.KategoriId!.Value;
            talep.Oncelik = model.Oncelik;
            talep.GuncellemeTarihi = DateTime.Now;
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Talep güncellendi.";
            return RedirectToAction("Detay", new { id });
        }

        // POST /Talep/Sil (AJAX, JSON döner)
        // Yorumlar ve geçmiş kayıtları veritabanındaki ON DELETE CASCADE sayesinde otomatik silinir.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "TalepSahibi")]
        public async Task<IActionResult> Sil(int id)
        {
            var talep = await _db.Talepler.FindAsync(id);
            if (talep == null)
                return Json(new { basarili = false, mesaj = "Talep bulunamadı." });

            if (!DuzenlenebilirMi(talep))
                return Json(new { basarili = false, mesaj = "Sadece kendi açtığınız ve henüz işleme alınmamış talepleri silebilirsiniz." });

            _db.Talepler.Remove(talep);
            await _db.SaveChangesAsync();

            return Json(new { basarili = true, mesaj = "Talep silindi." });
        }

        // Kullanıcının bu talep için seçebileceği durumlar (rolüne ve talebin şu anki durumuna göre)
        //  - Yönetici: hepsi
        //  - Kapanmış talep (Tamamlandı / İptal Edildi): Yönetici dışında kimse değiştiremez
        //  - Destek Uzmanı: İşlemde, Bilgi Bekleniyor, Kullanıcı Testinde
        //  - Talep Sahibi: Tamamlandı, İptal Edildi. Bilgi bekleniyorsa veya testteyse İşlemde'ye geri çekebilir.
        private string[] DurumSecenekleri(Talepler t)
        {
            var secenekler = new List<string>();

            if (User.IsInRole("Yonetici"))
            {
                secenekler.AddRange(Durumlar);
            }
            else if (SonDurumlar.Contains(t.Durum))
            {
                // kapanmış talep, seçenek yok
            }
            else if (User.IsInRole("DestekUzmani"))
            {
                secenekler.AddRange(new[] { "İşlemde", "Bilgi Bekleniyor", "Kullanıcı Testinde" });
            }
            else if (User.IsInRole("TalepSahibi"))
            {
                if (t.Durum == "Bilgi Bekleniyor" || t.Durum == "Kullanıcı Testinde")
                    secenekler.Add("İşlemde");
                secenekler.Add("Tamamlandı");
                secenekler.Add("İptal Edildi");
            }

            // Şu anki durumu listede göstermeye gerek yok
            secenekler.Remove(t.Durum);
            return secenekler.ToArray();
        }

        private async Task KategoriListesiHazirla()
        {
            var kategoriler = await _db.Kategoriler.OrderBy(k => k.KategoriAdi).ToListAsync();
            ViewBag.Kategoriler = new SelectList(kategoriler, "KategoriId", "KategoriAdi");
        }
    }
}
