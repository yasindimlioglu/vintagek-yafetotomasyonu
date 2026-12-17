-- ============================================================================
-- 03_CreateIndexes.sql
-- Vintage Kıyafet Mağazası Otomasyonu - Non-Clustered Index Tanımları (3 Tablo)
-- ============================================================================

USE VintageMagazaDB;
GO

-- 1. Urunler Tablosu: Dinamik ürün filtreleme ve vitrin aramaları için covering index
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Urunler_SatisArama' AND object_id = OBJECT_ID(N'dbo.Urunler')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Urunler_SatisArama
        ON dbo.Urunler (Durum, Donem, Beden, KategoriID, KondisyonDurumu)
        INCLUDE (UrunAdi, Marka, SatisFiyati, StokAdedi);
END
GO

-- 2. Musteriler Tablosu: Ad-Soyad ve şehir bazlı hızlı müşteri araması için index
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Musteriler_AdSoyad_Sehir' AND object_id = OBJECT_ID(N'dbo.Musteriler')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Musteriler_AdSoyad_Sehir
        ON dbo.Musteriler (Soyad, Ad, Sehir)
        INCLUDE (Telefon, Eposta, AktifMi);
END
GO

-- 3. Satislar Tablosu: Tarih aralığı, kategori, dönem ve tedarikçi raporları için index
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_Satislar_Tarih_Urun' AND object_id = OBJECT_ID(N'dbo.Satislar')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Satislar_Tarih_Urun
        ON dbo.Satislar (SatisTarihi, UrunID)
        INCLUDE (SiparisID, Adet, BirimSatisFiyati, IndirimTutari);
END
GO

PRINT N'3 tablo için Non-Clustered Index tanımları başarıyla oluşturuldu.';
GO
