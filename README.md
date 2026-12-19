# Talep Yönetim Sistemi

BLM5227 Web Programlama dersi projesi. Kurum çalışanlarının BT ekibine ilettiği donanım, yazılım, erişim yetkisi ve ağ taleplerinin takibi için ASP.NET Core MVC ile geliştirilmiş bir web uygulamasıdır.

**Öğrenci:** Alev Han Özer, 25574560

## Teknolojiler

- ASP.NET Core MVC (.NET 10), C#
- Microsoft SQL Server (LocalDB)
- Entity Framework Core 10, DB First (Scaffold-DbContext)
- Razor view'lar, Bootstrap 5
- JavaScript (DOM), jQuery, AJAX
- Cookie authentication, rol bazlı yetkilendirme

## Kurulum

1. `Veritabani/TalepYonetimDB.sql` dosyasını SQL Server'da `(localdb)\MSSQLLocalDB` üzerinde çalıştırın. Tablolar, ilişkiler, roller ve kategoriler oluşur.
2. `TalepYonetim.slnx` dosyasını Visual Studio ile açın.
3. Uygulamayı çalıştırın. Örnek kullanıcılar ilk çalıştırmada otomatik eklenir.

Bağlantı bilgisi `TalepYonetim/appsettings.json` içindedir.

## Test kullanıcıları

| E-posta | Şifre | Rol |
|---|---|---|
| yonetici@talep.com | Yonetici123! | Yönetici |
| mehmet@talep.com, ali@talep.com | Uzman123! | Destek Uzmanı |
| fatma@talep.com, zeynep@talep.com | Talep123! | Talep Sahibi |

`ayse@talep.com` hesabı pasif durumdadır; pasif kullanıcının giriş yapamadığını göstermek için bırakılmıştır.

## Klasör yapısı

- `Veritabani/` : veritabanı oluşturma script'leri (DB First)
- `TalepYonetim/Controllers/` : Hesap, Home, Talep, Kategori, Yorum, Kullanici
- `TalepYonetim/Models/` : Scaffold-DbContext ile üretilen sınıflar ve ViewModel'ler
- `TalepYonetim/Views/` : Razor view'lar
- `TalepYonetim/Data/DbSeeder.cs` : örnek kullanıcıları hash'lenmiş şifrelerle ekler
