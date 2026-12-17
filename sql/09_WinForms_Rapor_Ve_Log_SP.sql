-- ============================================================================
-- 09_WinForms_Rapor_Ve_Log_SP.sql
-- C# Windows Forms uygulamasının %100 CommandType.StoredProcedure ile çalışması için
-- Rapor View'larını sarmalayan SP'ler, İşlem Logları SP'si ve sp_UrunleriListele iyileştirmesi
-- ============================================================================

USE VintageMagazaDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 1. sp_UrunleriListele: Form ComboBox eşleştirmesi için KategoriID, TedarikciID ve Aciklama eklendi
CREATE OR ALTER PROCEDURE dbo.sp_UrunleriListele
    @Durum NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.UrunID,
        u.UrunKodu,
        u.UrunAdi,
        u.KategoriID,
        k.KategoriAdi,
        u.TedarikciID,
        t.FirmaAdi AS TedarikciFirma,
        u.Marka,
        u.Beden,
        u.Donem,
        u.Renk,
        u.Materyal,
        u.KondisyonDurumu,
        u.AlisFiyati,
        u.SatisFiyati,
        u.StokAdedi,
        u.Durum,
        u.GirisTarihi,
        u.GuncellemeTarihi,
        u.ArsivTarihi,
        u.Aciklama
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k  ON k.KategoriID = u.KategoriID
    INNER JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
    WHERE (@Durum IS NULL OR u.Durum = @Durum)
    ORDER BY u.UrunID DESC;
END
GO

-- 2. Kategori Bazlı Satış ve Ciro Raporu SP
CREATE OR ALTER PROCEDURE dbo.sp_RaporKategoriBazliSatis
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_KategoriBazliSatisRaporu
    ORDER BY ToplamCiro DESC, SatilanUrunAdedi DESC;
END
GO

-- 3. Dönemlere Göre En Çok Satanlar Raporu SP
CREATE OR ALTER PROCEDURE dbo.sp_RaporDonemlereGoreEnCokSatanlar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_DonemlereGoreEnCokSatanlar
    ORDER BY PopulerlikSirasi ASC;
END
GO

-- 4. En Değerli Müşteriler (Sadakat Analizi) Raporu SP
CREATE OR ALTER PROCEDURE dbo.sp_RaporEnDegerliMusteriler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_EnDegerliMusteriler
    ORDER BY SadakatSirasi ASC;
END
GO

-- 5. Tedarikçi Performans Raporu SP
CREATE OR ALTER PROCEDURE dbo.sp_RaporTedarikciPerformans
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_TedarikciPerformansRaporu
    ORDER BY ToplamKarKatkisi DESC, SatilanUrunAdedi DESC;
END
GO

-- 6. Arşivdeki / Pasif Ürünler Listesi Raporu SP
CREATE OR ALTER PROCEDURE dbo.sp_RaporArsivVeSatilanUrunler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_ArsivVeSatilanUrunler
    ORDER BY Durum, UrunID DESC;
END
GO

-- 7. İşlem Logları (Trigger Kayıtları) Listeleme SP
CREATE OR ALTER PROCEDURE dbo.sp_IslemLoglariListele
    @TabloAdi    NVARCHAR(60) = NULL,
    @IslemTuru   NVARCHAR(30) = NULL,
    @KayitSayisi INT          = 200
AS
BEGIN
    SET NOCOUNT ON;

    IF @KayitSayisi IS NULL OR @KayitSayisi <= 0
        SET @KayitSayisi = 200;

    SELECT TOP (@KayitSayisi)
        LogID,
        TabloAdi,
        IslemTuru,
        KayitID,
        Aciklama,
        IslemTarihi,
        Kullanici
    FROM dbo.IslemLoglari
    WHERE (@TabloAdi  IS NULL OR TabloAdi  = @TabloAdi)
      AND (@IslemTuru IS NULL OR IslemTuru = @IslemTuru)
    ORDER BY LogID DESC;
END
GO

PRINT N'WinForms uygulaması için Rapor ve İşlem Logları Stored Procedure katmanı başarıyla oluşturuldu.';
GO
