-- ============================================================================
-- 10_Dashboard_SP.sql
-- Form1 Vintage Dashboard için tek çağrıda KPI, Son Satışlar, Satış Grafiği
-- ve Stok/Arşiv Özetini döndüren Stored Procedure
-- ============================================================================

USE VintageMagazaDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE dbo.sp_DashboardVerileri
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. KPI Özeti
    SELECT
        (SELECT COUNT(*) FROM dbo.Urunler WHERE Durum = N'Satışta' AND StokAdedi > 0) AS SatistakiUrunSayisi,
        (SELECT ISNULL(SUM(StokAdedi), 0) FROM dbo.Urunler WHERE Durum = N'Satışta') AS ToplamStokAdedi,
        CAST(ISNULL((
            SELECT SUM((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari)
            FROM dbo.Satislar s
            INNER JOIN dbo.Siparisler sp ON sp.SiparisID = s.SiparisID
            WHERE sp.SiparisDurumu <> N'İptal Edildi'
              AND CONVERT(DATE, s.SatisTarihi) = CONVERT(DATE, SYSDATETIME())
        ), 0) AS DECIMAL(12, 2)) AS BugunkuSatisCiro,
        CAST(ISNULL((
            SELECT SUM((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari)
            FROM dbo.Satislar s
            INNER JOIN dbo.Siparisler sp ON sp.SiparisID = s.SiparisID
            WHERE sp.SiparisDurumu <> N'İptal Edildi'
        ), 0) AS DECIMAL(12, 2)) AS GenelToplamCiro,
        CAST(ISNULL((
            SELECT SUM((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari)
            FROM dbo.Satislar s
            INNER JOIN dbo.Siparisler sp ON sp.SiparisID = s.SiparisID
            WHERE sp.SiparisDurumu <> N'İptal Edildi'
              AND YEAR(s.SatisTarihi) = YEAR(SYSDATETIME())
              AND MONTH(s.SatisTarihi) = MONTH(SYSDATETIME())
        ), 0) AS DECIMAL(12, 2)) AS BuAyCiro,
        (SELECT COUNT(*) FROM dbo.Musteriler WHERE AktifMi = 1) AS MusteriSayisi,
        (SELECT COUNT(*) FROM dbo.Urunler WHERE Durum = N'Arşivde') AS ArsivdekiUrunSayisi;

    -- 2. Son Satışlar (En son 8 aktif satış)
    SELECT TOP 8
        CONVERT(VARCHAR(10), s.SatisTarihi, 104) AS Tarih,
        u.UrunAdi AS [Ürün],
        s.Adet,
        CAST((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari AS DECIMAL(12, 2)) AS Tutar,
        CONCAT(m.Ad, N' ', m.Soyad) AS [Müşteri]
    FROM dbo.Satislar s
    INNER JOIN dbo.Siparisler sp ON sp.SiparisID = s.SiparisID
    INNER JOIN dbo.Musteriler m  ON m.MusteriID = sp.MusteriID
    INNER JOIN dbo.Urunler u     ON u.UrunID = s.UrunID
    WHERE sp.SiparisDurumu <> N'İptal Edildi'
    ORDER BY s.SatisTarihi DESC, s.SatisID DESC;

    -- 3. Satış Grafiği (Günlük cirolar - son 8 satış günü kronolojik sırada)
    ;WITH Gunluk AS
    (
        SELECT TOP 8
            CONVERT(DATE, s.SatisTarihi) AS TarihSirasi,
            CAST(SUM((s.Adet * s.BirimSatisFiyati) - s.IndirimTutari) AS DECIMAL(12, 2)) AS GunlukCiro
        FROM dbo.Satislar s
        INNER JOIN dbo.Siparisler sp ON sp.SiparisID = s.SiparisID
        WHERE sp.SiparisDurumu <> N'İptal Edildi'
        GROUP BY CONVERT(DATE, s.SatisTarihi)
        ORDER BY CONVERT(DATE, s.SatisTarihi) DESC
    )
    SELECT
        FORMAT(TarihSirasi, 'dd.MM') AS Etiket,
        GunlukCiro
    FROM Gunluk
    ORDER BY TarihSirasi ASC;

    -- 4. Stok / Arşiv Özeti (Kategorilere göre dağılım - en az stoğu olan üstte)
    SELECT
        k.KategoriAdi AS Kategori,
        ISNULL(SUM(CASE WHEN u.Durum = N'Satışta' THEN u.StokAdedi ELSE 0 END), 0) AS [Satışta],
        ISNULL(SUM(CASE WHEN u.Durum = N'Satıldı' THEN 1 ELSE 0 END), 0) AS [Satıldı],
        ISNULL(SUM(CASE WHEN u.Durum = N'Arşivde' THEN 1 ELSE 0 END), 0) AS [Arşivde]
    FROM dbo.Kategoriler k
    LEFT JOIN dbo.Urunler u ON u.KategoriID = k.KategoriID
    GROUP BY k.KategoriAdi
    ORDER BY [Satışta] ASC, k.KategoriAdi ASC;
END
GO

PRINT N'sp_DashboardVerileri prosedürü başarıyla oluşturuldu.';
GO
