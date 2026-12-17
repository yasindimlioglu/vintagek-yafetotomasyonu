-- ============================================================================
-- 05_CreateStoredProcedures_CRUD.sql
-- Vintage Kıyafet Mağazası Otomasyonu - 6 Tablo x 4 İşlem = 24 CRUD Stored Procedure
-- ============================================================================

USE VintageMagazaDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================================================
-- 1. KATEGORİLER CRUD (4 SP)
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_KategoriEkle
    @KategoriAdi    NVARCHAR(80),
    @Aciklama       NVARCHAR(250) = NULL,
    @AktifMi        BIT = 1,
    @YeniKategoriID INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO dbo.Kategoriler (KategoriAdi, Aciklama, AktifMi)
        VALUES (@KategoriAdi, @Aciklama, @AktifMi);

        SET @YeniKategoriID = SCOPE_IDENTITY();
        SELECT @YeniKategoriID AS YeniKategoriID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriSil
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID = @KategoriID)
            THROW 50001, N'Silinmek istenen kategori bulunamadı.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE KategoriID = @KategoriID)
            THROW 50002, N'Bu kategoriye bağlı ürünler bulunduğu için silinemez; pasife alabilirsiniz.', 1;

        DELETE FROM dbo.Kategoriler WHERE KategoriID = @KategoriID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategoriGuncelle
    @KategoriID  INT,
    @KategoriAdi NVARCHAR(80),
    @Aciklama    NVARCHAR(250) = NULL,
    @AktifMi     BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Kategoriler WHERE KategoriID = @KategoriID)
            THROW 50003, N'Güncellenecek kategori bulunamadı.', 1;

        UPDATE dbo.Kategoriler
        SET KategoriAdi = @KategoriAdi,
            Aciklama    = @Aciklama,
            AktifMi     = @AktifMi
        WHERE KategoriID = @KategoriID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_KategorileriListele
    @SadeceAktifler BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT KategoriID, KategoriAdi, Aciklama, AktifMi, OlusturmaTarihi
    FROM dbo.Kategoriler
    WHERE (@SadeceAktifler = 0 OR AktifMi = 1)
    ORDER BY KategoriAdi;
END
GO

-- ============================================================================
-- 2. TEDARİKÇİLER CRUD (4 SP)
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_TedarikciEkle
    @FirmaAdi        NVARCHAR(120),
    @YetkiliKisi     NVARCHAR(100) = NULL,
    @Telefon         NVARCHAR(20),
    @Eposta          NVARCHAR(120),
    @Sehir           NVARCHAR(60),
    @TedarikTuru     NVARCHAR(40),
    @AktifMi         BIT = 1,
    @YeniTedarikciID INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Eposta, Sehir, TedarikTuru, AktifMi)
        VALUES (@FirmaAdi, @YetkiliKisi, @Telefon, @Eposta, @Sehir, @TedarikTuru, @AktifMi);

        SET @YeniTedarikciID = SCOPE_IDENTITY();
        SELECT @YeniTedarikciID AS YeniTedarikciID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedarikciSil
    @TedarikciID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID)
            THROW 50011, N'Silinmek istenen tedarikçi bulunamadı.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Urunler WHERE TedarikciID = @TedarikciID)
            THROW 50012, N'Bu tedarikçiye bağlı ürünler olduğu için fiziksel silme yapılamaz; pasife alabilirsiniz.', 1;

        DELETE FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedarikciGuncelle
    @TedarikciID INT,
    @FirmaAdi    NVARCHAR(120),
    @YetkiliKisi NVARCHAR(100) = NULL,
    @Telefon     NVARCHAR(20),
    @Eposta      NVARCHAR(120),
    @Sehir       NVARCHAR(60),
    @TedarikTuru NVARCHAR(40),
    @AktifMi     BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler WHERE TedarikciID = @TedarikciID)
            THROW 50013, N'Güncellenecek tedarikçi bulunamadı.', 1;

        UPDATE dbo.Tedarikciler
        SET FirmaAdi    = @FirmaAdi,
            YetkiliKisi = @YetkiliKisi,
            Telefon     = @Telefon,
            Eposta      = @Eposta,
            Sehir       = @Sehir,
            TedarikTuru = @TedarikTuru,
            AktifMi     = @AktifMi
        WHERE TedarikciID = @TedarikciID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedarikcileriListele
    @SadeceAktifler BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TedarikciID, FirmaAdi, YetkiliKisi, Telefon, Eposta, Sehir, TedarikTuru, AktifMi, KayitTarihi
    FROM dbo.Tedarikciler
    WHERE (@SadeceAktifler = 0 OR AktifMi = 1)
    ORDER BY FirmaAdi;
END
GO

-- ============================================================================
-- 3. MÜŞTERİLER CRUD (4 SP)
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_MusteriEkle
    @Ad            NVARCHAR(60),
    @Soyad         NVARCHAR(60),
    @Telefon       NVARCHAR(20),
    @Eposta        NVARCHAR(120),
    @Sehir         NVARCHAR(60),
    @Adres         NVARCHAR(300) = NULL,
    @AktifMi       BIT = 1,
    @YeniMusteriID INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO dbo.Musteriler (Ad, Soyad, Telefon, Eposta, Sehir, Adres, AktifMi)
        VALUES (@Ad, @Soyad, @Telefon, @Eposta, @Sehir, @Adres, @AktifMi);

        SET @YeniMusteriID = SCOPE_IDENTITY();
        SELECT @YeniMusteriID AS YeniMusteriID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriSil
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE MusteriID = @MusteriID)
            THROW 50021, N'Silinmek istenen müşteri bulunamadı.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Siparisler WHERE MusteriID = @MusteriID)
            THROW 50022, N'Müşteriye ait sipariş geçmişi olduğu için fiziksel silme yapılamaz; pasife alabilirsiniz.', 1;

        DELETE FROM dbo.Musteriler WHERE MusteriID = @MusteriID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriGuncelle
    @MusteriID INT,
    @Ad        NVARCHAR(60),
    @Soyad     NVARCHAR(60),
    @Telefon   NVARCHAR(20),
    @Eposta    NVARCHAR(120),
    @Sehir     NVARCHAR(60),
    @Adres     NVARCHAR(300) = NULL,
    @AktifMi   BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler WHERE MusteriID = @MusteriID)
            THROW 50023, N'Güncellenecek müşteri bulunamadı.', 1;

        UPDATE dbo.Musteriler
        SET Ad      = @Ad,
            Soyad   = @Soyad,
            Telefon = @Telefon,
            Eposta  = @Eposta,
            Sehir   = @Sehir,
            Adres   = @Adres,
            AktifMi = @AktifMi
        WHERE MusteriID = @MusteriID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusterileriListele
    @SadeceAktifler BIT = 0,
    @Sehir          NVARCHAR(60) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MusteriID, Ad, Soyad, Telefon, Eposta, Sehir, Adres, AktifMi, KayitTarihi, GuncellemeTarihi
    FROM dbo.Musteriler
    WHERE (@SadeceAktifler = 0 OR AktifMi = 1)
      AND (@Sehir IS NULL OR Sehir = @Sehir)
    ORDER BY Soyad, Ad;
END
GO

-- ============================================================================
-- 4. ÜRÜNLER CRUD (4 SP)
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_UrunEkle
    @UrunKodu        NVARCHAR(30),
    @UrunAdi         NVARCHAR(150),
    @KategoriID      INT,
    @TedarikciID     INT,
    @Marka           NVARCHAR(80) = NULL,
    @Beden           NVARCHAR(20),
    @Donem           NVARCHAR(20),
    @Renk            NVARCHAR(40),
    @Materyal        NVARCHAR(80) = NULL,
    @KondisyonDurumu NVARCHAR(30),
    @AlisFiyati      DECIMAL(10, 2),
    @SatisFiyati     DECIMAL(10, 2),
    @StokAdedi       INT = 1,
    @Durum           NVARCHAR(20) = N'Satışta',
    @GirisTarihi     DATETIME2(0) = NULL,
    @Aciklama        NVARCHAR(500) = NULL,
    @YeniUrunID      INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO dbo.Urunler
        (
            UrunKodu, UrunAdi, KategoriID, TedarikciID, Marka, Beden, Donem, Renk,
            Materyal, KondisyonDurumu, AlisFiyati, SatisFiyati, StokAdedi, Durum,
            GirisTarihi, Aciklama
        )
        VALUES
        (
            @UrunKodu, @UrunAdi, @KategoriID, @TedarikciID, @Marka, @Beden, @Donem, @Renk,
            @Materyal, @KondisyonDurumu, @AlisFiyati, @SatisFiyati, @StokAdedi, @Durum,
            COALESCE(@GirisTarihi, SYSDATETIME()), @Aciklama
        );

        SET @YeniUrunID = SCOPE_IDENTITY();
        SELECT @YeniUrunID AS YeniUrunID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunSil
    @UrunID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID = @UrunID)
            THROW 50031, N'Silinmek istenen ürün bulunamadı.', 1;

        -- INSTEAD OF DELETE trigger'ı devreye girerek ürünü fiziksel silmek yerine 'Arşivde' durumuna çeker
        DELETE FROM dbo.Urunler WHERE UrunID = @UrunID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunGuncelle
    @UrunID          INT,
    @UrunKodu        NVARCHAR(30),
    @UrunAdi         NVARCHAR(150),
    @KategoriID      INT,
    @TedarikciID     INT,
    @Marka           NVARCHAR(80) = NULL,
    @Beden           NVARCHAR(20),
    @Donem           NVARCHAR(20),
    @Renk            NVARCHAR(40),
    @Materyal        NVARCHAR(80) = NULL,
    @KondisyonDurumu NVARCHAR(30),
    @AlisFiyati      DECIMAL(10, 2),
    @SatisFiyati     DECIMAL(10, 2),
    @StokAdedi       INT,
    @Durum           NVARCHAR(20),
    @Aciklama        NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Urunler WHERE UrunID = @UrunID)
            THROW 50032, N'Güncellenecek ürün bulunamadı.', 1;

        UPDATE dbo.Urunler
        SET UrunKodu        = @UrunKodu,
            UrunAdi         = @UrunAdi,
            KategoriID      = @KategoriID,
            TedarikciID     = @TedarikciID,
            Marka           = @Marka,
            Beden           = @Beden,
            Donem           = @Donem,
            Renk            = @Renk,
            Materyal        = @Materyal,
            KondisyonDurumu = @KondisyonDurumu,
            AlisFiyati      = @AlisFiyati,
            SatisFiyati     = @SatisFiyati,
            StokAdedi       = @StokAdedi,
            Durum           = @Durum,
            Aciklama        = @Aciklama
        WHERE UrunID = @UrunID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UrunleriListele
    @Durum NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        u.UrunID,
        u.UrunKodu,
        u.UrunAdi,
        k.KategoriAdi,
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
        u.ArsivTarihi
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
    INNER JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
    WHERE (@Durum IS NULL OR u.Durum = @Durum)
    ORDER BY u.UrunID DESC;
END
GO

-- ============================================================================
-- 5. SİPARİŞLER CRUD (4 SP)
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_SiparisEkle
    @SiparisKodu    NVARCHAR(30),
    @MusteriID      INT,
    @OdemeYontemi   NVARCHAR(30),
    @SiparisDurumu  NVARCHAR(30) = N'Hazırlanıyor',
    @TeslimatAdresi NVARCHAR(300),
    @Notlar         NVARCHAR(300) = NULL,
    @SiparisTarihi  DATETIME2(0) = NULL,
    @YeniSiparisID  INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO dbo.Siparisler (SiparisKodu, MusteriID, SiparisTarihi, OdemeYontemi, SiparisDurumu, TeslimatAdresi, Notlar)
        VALUES (@SiparisKodu, @MusteriID, COALESCE(@SiparisTarihi, SYSDATETIME()), @OdemeYontemi, @SiparisDurumu, @TeslimatAdresi, @Notlar);

        SET @YeniSiparisID = SCOPE_IDENTITY();
        SELECT @YeniSiparisID AS YeniSiparisID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisSil
    @SiparisID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Siparisler WHERE SiparisID = @SiparisID)
            THROW 50041, N'Silinmek istenen sipariş bulunamadı.', 1;

        BEGIN TRANSACTION;
            DELETE FROM dbo.Satislar WHERE SiparisID = @SiparisID;
            DELETE FROM dbo.Siparisler WHERE SiparisID = @SiparisID;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisGuncelle
    @SiparisID      INT,
    @OdemeYontemi   NVARCHAR(30),
    @SiparisDurumu  NVARCHAR(30),
    @TeslimatAdresi NVARCHAR(300),
    @Notlar         NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Siparisler WHERE SiparisID = @SiparisID)
            THROW 50042, N'Güncellenecek sipariş bulunamadı.', 1;

        UPDATE dbo.Siparisler
        SET OdemeYontemi   = @OdemeYontemi,
            SiparisDurumu  = @SiparisDurumu,
            TeslimatAdresi = @TeslimatAdresi,
            Notlar         = @Notlar
        WHERE SiparisID = @SiparisID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SiparisleriListele
    @SiparisDurumu NVARCHAR(30) = NULL,
    @MusteriID     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        sp.SiparisID,
        sp.SiparisKodu,
        sp.MusteriID,
        CONCAT(m.Ad, N' ', m.Soyad) AS MusteriAdSoyad,
        sp.SiparisTarihi,
        sp.OdemeYontemi,
        sp.SiparisDurumu,
        sp.TeslimatAdresi,
        ISNULL(SUM((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari), 0) AS ToplamTutar
    FROM dbo.Siparisler sp
    INNER JOIN dbo.Musteriler m ON m.MusteriID = sp.MusteriID
    LEFT JOIN dbo.Satislar s ON s.SiparisID = sp.SiparisID
    WHERE (@SiparisDurumu IS NULL OR sp.SiparisDurumu = @SiparisDurumu)
      AND (@MusteriID IS NULL OR sp.MusteriID = @MusteriID)
    GROUP BY
        sp.SiparisID, sp.SiparisKodu, sp.MusteriID, m.Ad, m.Soyad,
        sp.SiparisTarihi, sp.OdemeYontemi, sp.SiparisDurumu, sp.TeslimatAdresi
    ORDER BY sp.SiparisTarihi DESC;
END
GO

-- ============================================================================
-- 6. SATIŞLAR CRUD (4 SP)
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.sp_SatisEkle
    @SiparisID        INT,
    @UrunID           INT,
    @Adet             INT = 1,
    @BirimSatisFiyati DECIMAL(10, 2) = NULL,
    @IndirimTutari    DECIMAL(10, 2) = 0,
    @SatisTarihi      DATETIME2(0) = NULL,
    @YeniSatisID      INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DECLARE @EtkinFiyat DECIMAL(10, 2);

        SELECT @EtkinFiyat = COALESCE(@BirimSatisFiyati, SatisFiyati)
        FROM dbo.Urunler
        WHERE UrunID = @UrunID;

        IF @EtkinFiyat IS NULL
            THROW 50051, N'Satışa konu ürün bulunamadı.', 1;

        INSERT INTO dbo.Satislar (SiparisID, UrunID, Adet, BirimSatisFiyati, IndirimTutari, SatisTarihi)
        VALUES (@SiparisID, @UrunID, @Adet, @EtkinFiyat, @IndirimTutari, COALESCE(@SatisTarihi, SYSDATETIME()));

        SET @YeniSatisID = SCOPE_IDENTITY();
        SELECT @YeniSatisID AS YeniSatisID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatisSil
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID)
            THROW 50052, N'Silinmek istenen satış kaydı bulunamadı.', 1;

        DELETE FROM dbo.Satislar WHERE SatisID = @SatisID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatisGuncelle
    @SatisID          INT,
    @UrunID           INT,
    @Adet             INT,
    @BirimSatisFiyati DECIMAL(10, 2),
    @IndirimTutari    DECIMAL(10, 2)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID)
            THROW 50053, N'Güncellenecek satış kaydı bulunamadı.', 1;

        UPDATE dbo.Satislar
        SET UrunID           = @UrunID,
            Adet             = @Adet,
            BirimSatisFiyati = @BirimSatisFiyati,
            IndirimTutari    = @IndirimTutari
        WHERE SatisID = @SatisID;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SatislariListele
    @SiparisID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.SatisID,
        s.SiparisID,
        sp.SiparisKodu,
        CONCAT(m.Ad, N' ', m.Soyad) AS MusteriAdSoyad,
        s.UrunID,
        u.UrunKodu,
        u.UrunAdi,
        u.Donem,
        u.Beden,
        s.Adet,
        s.BirimSatisFiyati,
        s.IndirimTutari,
        (s.Adet * s.BirimSatisFiyati) - s.IndirimTutari AS NetTutar,
        s.SatisTarihi
    FROM dbo.Satislar s
    INNER JOIN dbo.Siparisler sp ON sp.SiparisID = s.SiparisID
    INNER JOIN dbo.Musteriler m  ON m.MusteriID = sp.MusteriID
    INNER JOIN dbo.Urunler u     ON u.UrunID = s.UrunID
    WHERE (@SiparisID IS NULL OR s.SiparisID = @SiparisID)
    ORDER BY s.SatisTarihi DESC, s.SatisID DESC;
END
GO

PRINT N'24 adet CRUD Stored Procedure başarıyla oluşturuldu.';
GO
