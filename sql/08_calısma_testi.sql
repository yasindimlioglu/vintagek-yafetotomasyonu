-- ============================================================================
-- 08_VerificationTests.sql
-- Vintage Kıyafet Mağazası Otomasyonu - Uçtan Uca Doğrulama Testleri
-- ============================================================================

USE VintageMagazaDB;
GO

SET NOCOUNT ON;
GO

PRINT N'=== 1. VERİTABANI NESNE SAYILARI KONTROLÜ ===';
SELECT
    (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0) AS TabloSayisi,
    (SELECT COUNT(*) FROM sys.indexes i INNER JOIN sys.tables t ON t.object_id = i.object_id WHERE t.is_ms_shipped = 0 AND i.type_desc = N'NONCLUSTERED' AND i.name LIKE N'IX_%') AS AramaIndexSayisi,
    (SELECT COUNT(*) FROM sys.triggers WHERE is_ms_shipped = 0) AS TriggerSayisi,
    (SELECT COUNT(*) FROM sys.procedures WHERE is_ms_shipped = 0) AS StoredProcedureSayisi,
    (SELECT COUNT(*) FROM sys.views WHERE is_ms_shipped = 0) AS ViewSayisi;
GO

PRINT N'=== 2. INSTEAD OF DELETE TRIGGER TESTİ (VNT-80-016 ARŞİVDE OLMALI) ===';
SELECT UrunID, UrunKodu, UrunAdi, Durum, StokAdedi, ArsivTarihi
FROM dbo.Urunler
WHERE UrunKodu = N'VNT-80-016';

IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunKodu = N'VNT-80-016' AND Durum = N'Arşivde' AND ArsivTarihi IS NOT NULL)
    THROW 51001, N'HATA: INSTEAD OF DELETE trigger ürünü arşive çekmedi!', 1;
GO

PRINT N'=== 3. SATIŞ TRIGGER TESTİ (SATILAN ÜRÜNÜN DURUMU Satıldı OLMALI) ===';
SELECT UrunID, UrunKodu, UrunAdi, Durum, StokAdedi
FROM dbo.Urunler
WHERE UrunKodu IN (N'VNT-90-001', N'VNT-70-003', N'VNT-90-005');

IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunKodu = N'VNT-90-001' AND Durum = N'Satıldı' AND StokAdedi = 0)
    THROW 51002, N'HATA: Satış sonrası ürün durumu Satıldı olmadı!', 1;
GO

PRINT N'=== 4. SİPARİŞ İPTAL TRIGGER TESTİ (İptal Edilince Stok İadesi) ===';
DECLARE @TestSiparisID INT = (SELECT SiparisID FROM dbo.Siparisler WHERE SiparisKodu = N'SIP-2026-0006');
DECLARE @StokOnce INT = (SELECT StokAdedi FROM dbo.Urunler WHERE UrunKodu = N'VNT-90-005');

EXEC dbo.sp_SiparisGuncelle
    @SiparisID      = @TestSiparisID,
    @OdemeYontemi   = N'Kapıda Ödeme',
    @SiparisDurumu  = N'İptal Edildi',
    @TeslimatAdresi = N'Şişli, İstanbul',
    @Notlar         = N'Müşteri talebiyle iptal testi';

DECLARE @StokSonra INT = (SELECT StokAdedi FROM dbo.Urunler WHERE UrunKodu = N'VNT-90-005');
DECLARE @DurumSonra NVARCHAR(20) = (SELECT Durum FROM dbo.Urunler WHERE UrunKodu = N'VNT-90-005');

SELECT @StokOnce AS StokOnce, @StokSonra AS StokSonra, @DurumSonra AS DurumSonra;

IF @StokSonra <> @StokOnce + 1 OR @DurumSonra <> N'Satışta'
    THROW 51003, N'HATA: Sipariş iptalinde stok ve durum iadesi çalışmadı!', 1;
GO

PRINT N'=== 5. CRUD STORED PROCEDURE TESTİ (Kategori Ekle-Güncelle-Listele-Sil) ===';
DECLARE @TempKatID INT;
EXEC dbo.sp_KategoriEkle @KategoriAdi = N'Test Şapka & Bere', @Aciklama = N'Geçici test kategorisi', @YeniKategoriID = @TempKatID OUTPUT;
EXEC dbo.sp_KategoriGuncelle @KategoriID = @TempKatID, @KategoriAdi = N'Test Şapka & Kasket', @Aciklama = N'Güncellendi', @AktifMi = 1;
EXEC dbo.sp_KategorileriListele @SadeceAktifler = 1;
EXEC dbo.sp_KategoriSil @KategoriID = @TempKatID;
GO

PRINT N'=== 6. ÖZEL RAPOR 1: DİNAMİK ÜRÜN FİLTRELEME (90lar, Satışta) ===';
EXEC dbo.sp_DinamikUrunFiltrele @Donem = N'90''lar';
GO

PRINT N'=== 7. ÖZEL RAPOR 2: KATEGORİ BAZLI SATIŞ VE CİRO RAPORU ===';
SELECT * FROM dbo.vw_KategoriBazliSatisRaporu ORDER BY ToplamCiro DESC;
GO

PRINT N'=== 8. ÖZEL RAPOR 3: DÖNEMLERE GÖRE EN ÇOK SATANLAR ===';
SELECT * FROM dbo.vw_DonemlereGoreEnCokSatanlar ORDER BY PopulerlikSirasi ASC;
GO

PRINT N'=== 9. ÖZEL RAPOR 4: EN DEĞERLİ MÜŞTERİLER (SADAKAT ANALİZİ) ===';
SELECT * FROM dbo.vw_EnDegerliMusteriler ORDER BY SadakatSirasi ASC;
GO

PRINT N'=== 10. ÖZEL RAPOR 5: TEDARİKÇİ PERFORMANS RAPORU ===';
SELECT * FROM dbo.vw_TedarikciPerformansRaporu ORDER BY ToplamKarKatkisi DESC;
GO

PRINT N'=== 11. ÖZEL RAPOR 6: TARİH ARALIĞI SATIŞ ÖZETİ (2026-10-01 - 2026-12-31) ===';
EXEC dbo.sp_TarihAraligiSatisOzeti @BaslangicTarihi = '2026-10-01', @BitisTarihi = '2026-12-31';
GO

PRINT N'=== 12. ÖZEL RAPOR 7: ARŞİVDEKİ / PASİF ÜRÜNLER LİSTESİ ===';
SELECT * FROM dbo.vw_ArsivVeSatilanUrunler ORDER BY Durum, UrunID;
GO

PRINT N'=== 13. İŞLEM LOGLARI ÖZETİ (SON 15 KAYIT) ===';
SELECT TOP 15 LogID, TabloAdi, IslemTuru, KayitID, Aciklama, IslemTarihi
FROM dbo.IslemLoglari
ORDER BY LogID DESC;
GO

PRINT N'TÜM DOĞRULAMA TESTLERİ BAŞARIYLA TAMAMLANDI.';
GO
