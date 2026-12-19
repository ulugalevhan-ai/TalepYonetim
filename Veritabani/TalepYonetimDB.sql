/* =========================================================
   Talep Yönetim Sistemi - Veritabanı Script'i (DB First)
   BLM5227 Web Programlama - Alev Han Özer (25574560)
   Çalıştırma: Visual Studio > Görünüm > SQL Server Nesne Gezgini
   > (localdb)\MSSQLLocalDB > sağ tık > Yeni Sorgu > yapıştır > Çalıştır
   ========================================================= */

CREATE DATABASE TalepYonetimDB;
GO
USE TalepYonetimDB;
GO

/* 1) ROLLER: Sistemdeki 3 rol */
CREATE TABLE Roller (
    RolId   INT IDENTITY(1,1) PRIMARY KEY,
    RolAdi  NVARCHAR(50) NOT NULL UNIQUE
);

/* 2) KULLANICILAR: Her kullanıcının tek bir rolü var (Rol 1 - N Kullanıcı) */
CREATE TABLE Kullanicilar (
    KullaniciId   INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad       NVARCHAR(100) NOT NULL,
    Email         NVARCHAR(100) NOT NULL UNIQUE,
    SifreHash     NVARCHAR(256) NOT NULL,          -- şifre açık metin değil, hash olarak tutulur
    RolId         INT NOT NULL,
    AktifMi       BIT NOT NULL DEFAULT 1,
    KayitTarihi   DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Kullanicilar_Roller FOREIGN KEY (RolId) REFERENCES Roller(RolId)
);

/* 3) KATEGORİLER: Donanım, Yazılım, Erişim/Yetki... */
CREATE TABLE Kategoriler (
    KategoriId   INT IDENTITY(1,1) PRIMARY KEY,
    KategoriAdi  NVARCHAR(50) NOT NULL UNIQUE
);

/* 4) TALEPLER: Merkez tablo.
      Kullanıcılar tablosuna İKİ yabancı anahtar var:
      - OlusturanId   : talebi açan Talep Sahibi (zorunlu)
      - AtananUzmanId : talebe atanan Destek Uzmanı (atanmadıysa NULL) */
CREATE TABLE Talepler (
    TalepId           INT IDENTITY(1,1) PRIMARY KEY,
    Baslik            NVARCHAR(200) NOT NULL,
    Aciklama          NVARCHAR(MAX) NOT NULL,
    KategoriId        INT NOT NULL,
    Oncelik           NVARCHAR(20) NOT NULL DEFAULT N'Orta',
    Durum             NVARCHAR(20) NOT NULL DEFAULT N'Açık',
    OlusturanId       INT NOT NULL,
    AtananUzmanId     INT NULL,
    OlusturmaTarihi   DATETIME NOT NULL DEFAULT GETDATE(),
    GuncellemeTarihi  DATETIME NULL,
    CONSTRAINT FK_Talepler_Kategoriler  FOREIGN KEY (KategoriId)    REFERENCES Kategoriler(KategoriId),
    CONSTRAINT FK_Talepler_Olusturan    FOREIGN KEY (OlusturanId)   REFERENCES Kullanicilar(KullaniciId),
    CONSTRAINT FK_Talepler_AtananUzman  FOREIGN KEY (AtananUzmanId) REFERENCES Kullanicilar(KullaniciId),
    CONSTRAINT CK_Talepler_Oncelik CHECK (Oncelik IN (N'Düşük', N'Orta', N'Yüksek')),
    CONSTRAINT CK_Talepler_Durum   CHECK (Durum IN (N'Açık', N'Atandı', N'İşlemde', N'Bilgi Bekleniyor', N'Kullanıcı Testinde', N'Tamamlandı', N'İptal Edildi'))
);

/* 5) YORUMLAR: Bir talebin çok yorumu olur (Talep 1 - N Yorum).
      Talep silinince yorumları da silinir (CASCADE). */
CREATE TABLE Yorumlar (
    YorumId          INT IDENTITY(1,1) PRIMARY KEY,
    TalepId          INT NOT NULL,
    KullaniciId      INT NOT NULL,
    Metin            NVARCHAR(1000) NOT NULL,
    OlusturmaTarihi  DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Yorumlar_Talepler     FOREIGN KEY (TalepId)     REFERENCES Talepler(TalepId) ON DELETE CASCADE,
    CONSTRAINT FK_Yorumlar_Kullanicilar FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(KullaniciId)
);

/* 6) TALEP GEÇMİŞİ: Kim, hangi talebin durumunu, ne zaman, neden neye çevirdi */
CREATE TABLE TalepGecmisi (
    GecmisId      INT IDENTITY(1,1) PRIMARY KEY,
    TalepId       INT NOT NULL,
    EskiDurum     NVARCHAR(20) NULL,
    YeniDurum     NVARCHAR(20) NOT NULL,
    DegistirenId  INT NOT NULL,
    Tarih         DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_TalepGecmisi_Talepler     FOREIGN KEY (TalepId)      REFERENCES Talepler(TalepId) ON DELETE CASCADE,
    CONSTRAINT FK_TalepGecmisi_Kullanicilar FOREIGN KEY (DegistirenId) REFERENCES Kullanicilar(KullaniciId)
);
GO

/* ---------- Başlangıç verileri ---------- */
INSERT INTO Roller (RolAdi) VALUES
    (N'Yonetici'),        -- RolId = 1
    (N'DestekUzmani'),    -- RolId = 2
    (N'TalepSahibi');     -- RolId = 3  (register ile kayıt olan herkes bu rolü alır)

INSERT INTO Kategoriler (KategoriAdi) VALUES
    (N'Donanım'), (N'Yazılım'), (N'Erişim / Yetki'), (N'Ağ / İnternet'), (N'Diğer');
GO

/* Not: Kullanıcılar burada eklenmiyor. Şifreler hash'li tutulacağı için
   örnek kullanıcıları (1 Yönetici, 2 Destek Uzmanı, 3 Talep Sahibi)
   uygulama ilk açıldığında C# tarafındaki DbSeeder sınıfı ekleyecek. */
