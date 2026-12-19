using Microsoft.AspNetCore.Identity;
using TalepYonetim.Models;

namespace TalepYonetim.Data
{
    // Veritabanında hiç kullanıcı yoksa örnek kullanıcıları ekler.
    // Şifreler SQL script'inde değil burada eklenir, çünkü veritabanına açık metin değil hash yazılmalı.
    public static class DbSeeder
    {
        public static void Seed(TalepYonetimContext db)
        {
            if (db.Kullanicilar.Any())
                return; // Kullanıcı varsa tekrar ekleme

            var hasher = new PasswordHasher<Kullanicilar>();

            var ornekler = new List<(string AdSoyad, string Email, string Sifre, string Rol)>
            {
                ("Alev Han Özer",  "yonetici@talep.com", "Yonetici123!", "Yonetici"),
                ("Mehmet Yılmaz",  "mehmet@talep.com",   "Uzman123!",    "DestekUzmani"),
                ("Ali Çelik",      "ali@talep.com",      "Uzman123!",    "DestekUzmani"),
                ("Ayşe Kaya",      "ayse@talep.com",     "Talep123!",    "TalepSahibi"),
                ("Fatma Demir",    "fatma@talep.com",    "Talep123!",    "TalepSahibi"),
                ("Zeynep Arslan",  "zeynep@talep.com",   "Talep123!",    "TalepSahibi"),
            };

            foreach (var o in ornekler)
            {
                var rolId = db.Roller.Single(r => r.RolAdi == o.Rol).RolId;

                var kullanici = new Kullanicilar
                {
                    AdSoyad = o.AdSoyad,
                    Email = o.Email,
                    RolId = rolId,
                    AktifMi = true,
                    KayitTarihi = DateTime.Now
                };
                kullanici.SifreHash = hasher.HashPassword(kullanici, o.Sifre);

                db.Kullanicilar.Add(kullanici);
            }

            db.SaveChanges();
        }
    }
}
