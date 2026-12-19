-- Durum listesini günceller: Çözüldü ve Kapatıldı kalkar,
-- Bilgi Bekleniyor, Kullanıcı Testinde, Tamamlandı, İptal Edildi eklenir.
USE TalepYonetimDB;
GO

-- 1) Eski CHECK kısıtını kaldır
ALTER TABLE dbo.Talepler DROP CONSTRAINT CK_Talepler_Durum;
GO

-- 2) Eski durumdaki kayıtları yeni karşılığına çevir
UPDATE dbo.Talepler SET Durum = N'Tamamlandı' WHERE Durum IN (N'Çözüldü', N'Kapatıldı');
UPDATE dbo.TalepGecmisi SET YeniDurum = N'Tamamlandı' WHERE YeniDurum IN (N'Çözüldü', N'Kapatıldı');
UPDATE dbo.TalepGecmisi SET EskiDurum = N'Tamamlandı' WHERE EskiDurum IN (N'Çözüldü', N'Kapatıldı');
GO

-- 3) Yeni CHECK kısıtını ekle
ALTER TABLE dbo.Talepler ADD CONSTRAINT CK_Talepler_Durum
    CHECK (Durum IN (N'Açık', N'Atandı', N'İşlemde', N'Bilgi Bekleniyor', N'Kullanıcı Testinde', N'Tamamlandı', N'İptal Edildi'));
GO

SELECT Durum, COUNT(*) AS Adet FROM dbo.Talepler GROUP BY Durum;
