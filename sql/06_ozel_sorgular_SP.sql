-- ============================================================================
-- 06_CreateReports_Views_SP.sql
-- Vintage Kıyafet Mağazası Otomasyonu - 7 Özel Yönetim ve Raporlama Sorgusu
-- ============================================================================

USE VintageMagazaDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================================================
-- 1. Dinamik Ürün Filtreleme / Arama (Stored Procedure)
--    Dönem/Yıl, Beden, Kategori ve Kondisyon durumuna göre sadece satışta olan ürünleri getirir.
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_DinamikUrunFiltrele
    @Donem           NVARCHAR(20)  = NULL,
    @Beden           NVARCHAR(20)  = NULL,
    @KategoriID      INT           = NULL,
    @KondisyonDurumu NVARCHAR(30)  = NULL,
    @MinFiyat        DECIMAL(10,2) = NULL,
    @MaxFiyat        DECIMAL(10,2) = NULL,
    @AramaMetni      NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.UrunID,
        u.UrunKodu,
        u.UrunAdi,
        k.KategoriAdi,
        u.Marka,
        u.Donem,
        u.Beden,
        u.Renk,
        u.Materyal,
        u.KondisyonDurumu,
        u.SatisFiyati,
        u.StokAdedi,
        u.Durum,
        t.FirmaAdi AS TedarikciFirma
    FROM dbo.Urunler u
    INNER JOIN dbo.Kategoriler k  ON k.KategoriID = u.KategoriID
    INNER JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
    WHERE u.Durum = N'Satışta'
      AND u.StokAdedi > 0
      AND (@Donem           IS NULL OR u.Donem = @Donem)
      AND (@Beden           IS NULL OR u.Beden = @Beden)
      AND (@KategoriID      IS NULL OR u.KategoriID = @KategoriID)
      AND (@KondisyonDurumu IS NULL OR u.KondisyonDurumu = @KondisyonDurumu)
      AND (@MinFiyat        IS NULL OR u.SatisFiyati >= @MinFiyat)
      AND (@MaxFiyat        IS NULL OR u.SatisFiyati <= @MaxFiyat)
      AND (
            @AramaMetni IS NULL
            OR u.UrunAdi LIKE N'%' + @AramaMetni + N'%'
            OR ISNULL(u.Marka, N'') LIKE N'%' + @AramaMetni + N'%'
            OR ISNULL(u.Aciklama, N'') LIKE N'%' + @AramaMetni + N'%'
          )
    ORDER BY u.GirisTarihi DESC, u.SatisFiyati ASC;
END
GO

-- ============================================================================
-- 2. Kategori Bazlı Satış ve Ciro Raporu (View - JOIN ve GROUP BY)
-- ============================================================================
CREATE OR ALTER VIEW dbo.vw_KategoriBazliSatisRaporu
AS
SELECT
    k.KategoriID,
    k.KategoriAdi,
    COUNT(s.SatisID) AS SatisIslemSayisi,
    ISNULL(SUM(s.Adet), 0) AS SatilanUrunAdedi,
    CAST(ISNULL(SUM((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari), 0) AS DECIMAL(12, 2)) AS ToplamCiro,
    CAST(ISNULL(AVG(s.BirimSatisFiyati), 0) AS DECIMAL(10, 2)) AS OrtalamaBirimSatisFiyati
FROM dbo.Kategoriler k
LEFT JOIN dbo.Urunler u     ON u.KategoriID = k.KategoriID
LEFT JOIN dbo.Satislar s    ON s.UrunID = u.UrunID
LEFT JOIN dbo.Siparisler sp ON sp.SiparisID = s.SiparisID AND sp.SiparisDurumu <> N'İptal Edildi'
WHERE s.SatisID IS NULL OR sp.SiparisID IS NOT NULL
GROUP BY k.KategoriID, k.KategoriAdi;
GO

-- ============================================================================
-- 3. Dönemlere Göre En Çok Satanlar (View)
-- ============================================================================
CREATE OR ALTER VIEW dbo.vw_DonemlereGoreEnCokSatanlar
AS
SELECT
    u.Donem,
    COUNT(DISTINCT s.SatisID) AS SatisIslemSayisi,
    ISNULL(SUM(s.Adet), 0) AS SatilanAdet,
    CAST(ISNULL(SUM((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari), 0) AS DECIMAL(12, 2)) AS ToplamCiro,
    CAST(ISNULL(AVG(s.BirimSatisFiyati), 0) AS DECIMAL(10, 2)) AS OrtalamaSatisFiyati,
    RANK() OVER (
        ORDER BY ISNULL(SUM(s.Adet), 0) DESC,
                 ISNULL(SUM((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari), 0) DESC
    ) AS PopulerlikSirasi
FROM dbo.Urunler u
INNER JOIN dbo.Satislar s    ON s.UrunID = u.UrunID
INNER JOIN dbo.Siparisler sp ON sp.SiparisID = s.SiparisID
WHERE sp.SiparisDurumu <> N'İptal Edildi'
GROUP BY u.Donem;
GO

-- ============================================================================
-- 4. En Değerli Müşteriler - Sadakat Analizi (View)
-- ============================================================================
CREATE OR ALTER VIEW dbo.vw_EnDegerliMusteriler
AS
SELECT
    m.MusteriID,
    CONCAT(m.Ad, N' ', m.Soyad) AS MusteriAdSoyad,
    m.Eposta,
    m.Sehir,
    COUNT(DISTINCT sp.SiparisID) AS SiparisSayisi,
    ISNULL(SUM(s.Adet), 0) AS ToplamUrunAdedi,
    CAST(ISNULL(SUM((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari), 0) AS DECIMAL(12, 2)) AS ToplamHarcama,
    CAST(
        CASE
            WHEN COUNT(DISTINCT sp.SiparisID) > 0
                THEN ISNULL(SUM((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari), 0) / COUNT(DISTINCT sp.SiparisID)
            ELSE 0
        END
        AS DECIMAL(12, 2)
    ) AS OrtalamaSiparisTutari,
    MAX(sp.SiparisTarihi) AS SonSiparisTarihi,
    DENSE_RANK() OVER (
        ORDER BY ISNULL(SUM((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari), 0) DESC,
                 COUNT(DISTINCT sp.SiparisID) DESC
    ) AS SadakatSirasi
FROM dbo.Musteriler m
INNER JOIN dbo.Siparisler sp ON sp.MusteriID = m.MusteriID
INNER JOIN dbo.Satislar s    ON s.SiparisID = sp.SiparisID
WHERE sp.SiparisDurumu <> N'İptal Edildi'
GROUP BY m.MusteriID, m.Ad, m.Soyad, m.Eposta, m.Sehir;
GO

-- ============================================================================
-- 5. Tedarikçi Performans Raporu (View)
--    Satış hızı (gün cinsinden ortalama satış süresi) ve net kâr/satış katkısı
-- ============================================================================
CREATE OR ALTER VIEW dbo.vw_TedarikciPerformansRaporu
AS
SELECT
    t.TedarikciID,
    t.FirmaAdi,
    t.TedarikTuru,
    t.Sehir,
    COUNT(DISTINCT u.UrunID) AS TedarikEdilenUrunSayisi,
    ISNULL(SUM(CASE WHEN sp.SiparisDurumu <> N'İptal Edildi' THEN s.Adet ELSE 0 END), 0) AS SatilanUrunAdedi,
    CAST(
        AVG(
            CASE
                WHEN s.SatisID IS NOT NULL AND sp.SiparisDurumu <> N'İptal Edildi'
                    THEN CAST(DATEDIFF(DAY, u.GirisTarihi, s.SatisTarihi) AS DECIMAL(10, 2))
                ELSE NULL
            END
        )
        AS DECIMAL(10, 2)
    ) AS OrtalamaSatisSuresiGun,
    CAST(
        ISNULL(SUM(CASE WHEN sp.SiparisDurumu <> N'İptal Edildi' THEN (s.Adet * s.BirimSatisFiyati) - s.IndirimTutari ELSE 0 END), 0)
        AS DECIMAL(12, 2)
    ) AS ToplamSatisCirosu,
    CAST(
        ISNULL(SUM(CASE WHEN sp.SiparisDurumu <> N'İptal Edildi' THEN (s.Adet * u.AlisFiyati) ELSE 0 END), 0)
        AS DECIMAL(12, 2)
    ) AS SatilanUrunMaliyeti,
    CAST(
        ISNULL(SUM(CASE WHEN sp.SiparisDurumu <> N'İptal Edildi' THEN ((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari) - (s.Adet * u.AlisFiyati) ELSE 0 END), 0)
        AS DECIMAL(12, 2)
    ) AS ToplamKarKatkisi
FROM dbo.Tedarikciler t
LEFT JOIN dbo.Urunler u     ON u.TedarikciID = t.TedarikciID
LEFT JOIN dbo.Satislar s    ON s.UrunID = u.UrunID
LEFT JOIN dbo.Siparisler sp ON sp.SiparisID = s.SiparisID
GROUP BY t.TedarikciID, t.FirmaAdi, t.TedarikTuru, t.Sehir;
GO

-- ============================================================================
-- 6. Aylık / Tarih Aralığı Satış Özeti (Stored Procedure)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_TarihAraligiSatisOzeti
    @BaslangicTarihi DATETIME2(0) = NULL,
    @BitisTarihi     DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Baslangic DATETIME2(0) = COALESCE(@BaslangicTarihi, DATEFROMPARTS(YEAR(SYSDATETIME()), MONTH(SYSDATETIME()), 1));
    DECLARE @Bitis     DATETIME2(0) = COALESCE(@BitisTarihi, SYSDATETIME());

    SELECT
        s.SatisID,
        sp.SiparisKodu,
        s.SatisTarihi,
        CONCAT(m.Ad, N' ', m.Soyad) AS MusteriAdSoyad,
        m.Sehir AS MusteriSehir,
        u.UrunKodu,
        u.UrunAdi,
        k.KategoriAdi,
        u.Donem,
        u.Beden,
        s.Adet,
        s.BirimSatisFiyati,
        s.IndirimTutari,
        CAST((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari AS DECIMAL(12, 2)) AS NetTutar,
        sp.OdemeYontemi,
        sp.SiparisDurumu
    FROM dbo.Satislar s
    INNER JOIN dbo.Siparisler sp ON sp.SiparisID = s.SiparisID
    INNER JOIN dbo.Musteriler m  ON m.MusteriID = sp.MusteriID
    INNER JOIN dbo.Urunler u     ON u.UrunID = s.UrunID
    INNER JOIN dbo.Kategoriler k ON k.KategoriID = u.KategoriID
    WHERE s.SatisTarihi >= @Baslangic
      AND s.SatisTarihi <= @Bitis
      AND sp.SiparisDurumu <> N'İptal Edildi'
    ORDER BY s.SatisTarihi DESC, s.SatisID DESC;
END
GO

-- ============================================================================
-- 7. Arşivdeki / Pasif Ürünler Listesi (View)
--    INSTEAD OF DELETE ile arşive çekilen veya satıldığı için stoktan düşen ürünler
-- ============================================================================
CREATE OR ALTER VIEW dbo.vw_ArsivVeSatilanUrunler
AS
SELECT
    u.UrunID,
    u.UrunKodu,
    u.UrunAdi,
    k.KategoriAdi,
    t.FirmaAdi AS TedarikciFirma,
    u.Donem,
    u.Beden,
    u.KondisyonDurumu,
    u.SatisFiyati,
    u.StokAdedi,
    u.Durum,
    CASE
        WHEN u.Durum = N'Arşivde' THEN N'INSTEAD OF DELETE ile Arşive Çekildi'
        WHEN u.Durum = N'Satıldı' THEN N'Satıldığı İçin Stoktan Düştü'
        ELSE N'Stok Sıfırlandı'
    END AS PasifNedeni,
    u.GirisTarihi,
    u.ArsivTarihi,
    u.GuncellemeTarihi
FROM dbo.Urunler u
INNER JOIN dbo.Kategoriler k  ON k.KategoriID = u.KategoriID
INNER JOIN dbo.Tedarikciler t ON t.TedarikciID = u.TedarikciID
WHERE u.Durum IN (N'Arşivde', N'Satıldı')
   OR u.StokAdedi = 0;
GO

PRINT N'7 adet özel yönetim ve raporlama sorgusu (SP/View) başarıyla oluşturuldu.';
GO
