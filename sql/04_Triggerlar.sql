-- ============================================================================
-- 04_CreateTriggers.sql
-- Vintage Kıyafet Mağazası Otomasyonu - Trigger Tanımları
--   * 3 Tablo (Satislar, Siparisler, Musteriler) için AFTER INSERT, UPDATE, DELETE
--   * 1 Tablo (Urunler) için INSTEAD OF DELETE (+ AFTER INSERT, UPDATE takip)
-- ============================================================================

USE VintageMagazaDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================================================
-- 1. Satislar Trigger: Otomatik Stok/Ürün Durumu Güncelleme ve İşlem Loglama
-- ============================================================================
CREATE OR ALTER TRIGGER dbo.trg_Satislar_TakipVeStok
ON dbo.Satislar
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    IF @@ROWCOUNT = 0
        RETURN;

    SET NOCOUNT ON;

    -- Arşivdeki ürüne satış eklenmesini veya güncellenmesini engelle
    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN dbo.Urunler u ON u.UrunID = i.UrunID
        WHERE u.Durum = N'Arşivde'
    )
    BEGIN
        RAISERROR(N'Arşivdeki bir ürün için satış kaydı oluşturulamaz veya güncellenemez.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- İptal edilen siparişler hariç net stok değişimini ürün bazında hesapla
    ;WITH Degisim AS
    (
        SELECT i.UrunID, SUM(i.Adet) AS NetAdet
        FROM inserted i
        INNER JOIN dbo.Siparisler sp ON sp.SiparisID = i.SiparisID
        WHERE sp.SiparisDurumu <> N'İptal Edildi'
        GROUP BY i.UrunID

        UNION ALL

        SELECT d.UrunID, -SUM(d.Adet) AS NetAdet
        FROM deleted d
        INNER JOIN dbo.Siparisler sp ON sp.SiparisID = d.SiparisID
        WHERE sp.SiparisDurumu <> N'İptal Edildi'
        GROUP BY d.UrunID
    ),
    UrunNet AS
    (
        SELECT UrunID, SUM(NetAdet) AS NetSatilan
        FROM Degisim
        GROUP BY UrunID
    )
    SELECT UrunID, NetSatilan
    INTO #UrunNetStok
    FROM UrunNet
    WHERE NetSatilan <> 0;

    -- Stok düşümü yapılacaksa yeterli stok ve satışa uygunluk kontrolü
    IF EXISTS (
        SELECT 1
        FROM #UrunNetStok un
        INNER JOIN dbo.Urunler u ON u.UrunID = un.UrunID
        WHERE un.NetSatilan > 0
          AND (u.Durum NOT IN (N'Satışta', N'Rezerve') OR u.StokAdedi < un.NetSatilan)
    )
    BEGIN
        RAISERROR(N'Ürün stoğu yetersiz veya ürün satışta değil.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    -- Urunler tablosunda stok adedini ve Durum alanını otomatik güncelle
    UPDATE u
    SET
        u.StokAdedi = u.StokAdedi - un.NetSatilan,
        u.Durum = CASE
                    WHEN u.Durum = N'Arşivde' THEN N'Arşivde'
                    WHEN (u.StokAdedi - un.NetSatilan) <= 0 THEN N'Satıldı'
                    ELSE N'Satışta'
                  END,
        u.GuncellemeTarihi = SYSDATETIME()
    FROM dbo.Urunler u
    INNER JOIN #UrunNetStok un ON un.UrunID = u.UrunID;

    -- İşlem loglarını kaydet
    DECLARE @IslemTuru NVARCHAR(30) =
        CASE
            WHEN EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted) THEN N'UPDATE'
            WHEN EXISTS (SELECT 1 FROM inserted) THEN N'INSERT'
            ELSE N'DELETE'
        END;

    IF @IslemTuru = N'INSERT'
    BEGIN
        INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
        SELECT N'Satislar', N'INSERT', i.SatisID,
               CONCAT(N'SiparisID=', i.SiparisID, N', UrunID=', i.UrunID, N', Adet=', i.Adet, N', BirimFiyat=', i.BirimSatisFiyati)
        FROM inserted i;
    END
    ELSE IF @IslemTuru = N'UPDATE'
    BEGIN
        INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
        SELECT N'Satislar', N'UPDATE', i.SatisID,
               CONCAT(N'UrunID: ', d.UrunID, N'->', i.UrunID, N', Adet: ', d.Adet, N'->', i.Adet, N', Fiyat: ', d.BirimSatisFiyati, N'->', i.BirimSatisFiyati)
        FROM inserted i
        INNER JOIN deleted d ON d.SatisID = i.SatisID;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
        SELECT N'Satislar', N'DELETE', d.SatisID,
               CONCAT(N'Satış silindi (SiparisID=', d.SiparisID, N', UrunID=', d.UrunID, N', İadeAdet=', d.Adet, N')')
        FROM deleted d;
    END
END
GO

-- ============================================================================
-- 2. Siparisler Trigger: Sipariş İptalinde Stok İadesi ve İşlem Loglama
-- ============================================================================
CREATE OR ALTER TRIGGER dbo.trg_Siparisler_TakipVeIptal
ON dbo.Siparisler
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    IF @@ROWCOUNT = 0 OR TRIGGER_NESTLEVEL() > 1
        RETURN;

    SET NOCOUNT ON;

    DECLARE @IslemTuru NVARCHAR(30) =
        CASE
            WHEN EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted) THEN N'UPDATE'
            WHEN EXISTS (SELECT 1 FROM inserted) THEN N'INSERT'
            ELSE N'DELETE'
        END;

    IF @IslemTuru = N'UPDATE'
    BEGIN
        -- GuncellemeTarihi yenile
        UPDATE sp
        SET sp.GuncellemeTarihi = SYSDATETIME()
        FROM dbo.Siparisler sp
        INNER JOIN inserted i ON i.SiparisID = sp.SiparisID;

        -- İptal Edildi durumuna geçen siparişlerin ürün stoklarını geri yükle
        IF EXISTS (
            SELECT 1
            FROM inserted i
            INNER JOIN deleted d ON d.SiparisID = i.SiparisID
            WHERE d.SiparisDurumu <> N'İptal Edildi'
              AND i.SiparisDurumu = N'İptal Edildi'
        )
        BEGIN
            ;WITH IptalUrunler AS
            (
                SELECT s.UrunID, SUM(s.Adet) AS IadeAdet
                FROM dbo.Satislar s
                INNER JOIN inserted i ON i.SiparisID = s.SiparisID
                INNER JOIN deleted d ON d.SiparisID = i.SiparisID
                WHERE d.SiparisDurumu <> N'İptal Edildi'
                  AND i.SiparisDurumu = N'İptal Edildi'
                GROUP BY s.UrunID
            )
            UPDATE u
            SET
                u.StokAdedi = u.StokAdedi + iu.IadeAdet,
                u.Durum = CASE WHEN u.Durum = N'Arşivde' THEN N'Arşivde' ELSE N'Satışta' END,
                u.GuncellemeTarihi = SYSDATETIME()
            FROM dbo.Urunler u
            INNER JOIN IptalUrunler iu ON iu.UrunID = u.UrunID;

            INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
            SELECT N'Siparisler', N'CANCEL_RESTORE', i.SiparisID,
                   CONCAT(N'Sipariş iptal edildi, stoklar geri yüklendi. SiparisKodu=', i.SiparisKodu)
            FROM inserted i
            INNER JOIN deleted d ON d.SiparisID = i.SiparisID
            WHERE d.SiparisDurumu <> N'İptal Edildi'
              AND i.SiparisDurumu = N'İptal Edildi';
        END

        -- İptal Edildi durumundan aktif bir duruma çekilen siparişlerde stoğu tekrar düş
        IF EXISTS (
            SELECT 1
            FROM inserted i
            INNER JOIN deleted d ON d.SiparisID = i.SiparisID
            WHERE d.SiparisDurumu = N'İptal Edildi'
              AND i.SiparisDurumu <> N'İptal Edildi'
        )
        BEGIN
            ;WITH YenidenAktif AS
            (
                SELECT s.UrunID, SUM(s.Adet) AS GerekliAdet
                FROM dbo.Satislar s
                INNER JOIN inserted i ON i.SiparisID = s.SiparisID
                INNER JOIN deleted d ON d.SiparisID = i.SiparisID
                WHERE d.SiparisDurumu = N'İptal Edildi'
                  AND i.SiparisDurumu <> N'İptal Edildi'
                GROUP BY s.UrunID
            )
            SELECT ya.UrunID, ya.GerekliAdet
            INTO #YenidenAktifUrun
            FROM YenidenAktif ya;

            IF EXISTS (
                SELECT 1
                FROM #YenidenAktifUrun ya
                INNER JOIN dbo.Urunler u ON u.UrunID = ya.UrunID
                WHERE u.Durum NOT IN (N'Satışta', N'Rezerve') OR u.StokAdedi < ya.GerekliAdet
            )
            BEGIN
                RAISERROR(N'İptal edilen sipariş yeniden aktifleştirilemedi: ürün stoğu yetersiz veya arşivde.', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END

            UPDATE u
            SET
                u.StokAdedi = u.StokAdedi - ya.GerekliAdet,
                u.Durum = CASE WHEN (u.StokAdedi - ya.GerekliAdet) <= 0 THEN N'Satıldı' ELSE N'Satışta' END,
                u.GuncellemeTarihi = SYSDATETIME()
            FROM dbo.Urunler u
            INNER JOIN #YenidenAktifUrun ya ON ya.UrunID = u.UrunID;
        END

        INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
        SELECT N'Siparisler', N'UPDATE', i.SiparisID,
               CONCAT(N'SiparisKodu=', i.SiparisKodu, N', Durum: ', d.SiparisDurumu, N'->', i.SiparisDurumu)
        FROM inserted i
        INNER JOIN deleted d ON d.SiparisID = i.SiparisID;
    END
    ELSE IF @IslemTuru = N'INSERT'
    BEGIN
        INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
        SELECT N'Siparisler', N'INSERT', i.SiparisID,
               CONCAT(N'Yeni sipariş: SiparisKodu=', i.SiparisKodu, N', MusteriID=', i.MusteriID, N', Odeme=', i.OdemeYontemi)
        FROM inserted i;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
        SELECT N'Siparisler', N'DELETE', d.SiparisID,
               CONCAT(N'Sipariş silindi: SiparisKodu=', d.SiparisKodu, N', MusteriID=', d.MusteriID)
        FROM deleted d;
    END
END
GO

-- ============================================================================
-- 3. Musteriler Trigger: Ekleme, Güncelleme, Silme Takibi
-- ============================================================================
CREATE OR ALTER TRIGGER dbo.trg_Musteriler_Takip
ON dbo.Musteriler
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    IF @@ROWCOUNT = 0 OR TRIGGER_NESTLEVEL() > 1
        RETURN;

    SET NOCOUNT ON;

    DECLARE @IslemTuru NVARCHAR(30) =
        CASE
            WHEN EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted) THEN N'UPDATE'
            WHEN EXISTS (SELECT 1 FROM inserted) THEN N'INSERT'
            ELSE N'DELETE'
        END;

    IF @IslemTuru = N'UPDATE'
    BEGIN
        UPDATE m
        SET m.GuncellemeTarihi = SYSDATETIME()
        FROM dbo.Musteriler m
        INNER JOIN inserted i ON i.MusteriID = m.MusteriID;

        INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
        SELECT N'Musteriler', N'UPDATE', i.MusteriID,
               CONCAT(N'Müşteri güncellendi: ', i.Ad, N' ', i.Soyad, N' (', i.Eposta, N', AktifMi=', i.AktifMi, N')')
        FROM inserted i;
    END
    ELSE IF @IslemTuru = N'INSERT'
    BEGIN
        INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
        SELECT N'Musteriler', N'INSERT', i.MusteriID,
               CONCAT(N'Yeni müşteri eklendi: ', i.Ad, N' ', i.Soyad, N' (', i.Sehir, N')')
        FROM inserted i;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
        SELECT N'Musteriler', N'DELETE', d.MusteriID,
               CONCAT(N'Müşteri silindi: ', d.Ad, N' ', d.Soyad, N' (', d.Eposta, N')')
        FROM deleted d;
    END
END
GO

-- ============================================================================
-- 4. Urunler INSTEAD OF DELETE Trigger: Fiziksel Silme Yerine Arşive Çekme
-- ============================================================================
CREATE OR ALTER TRIGGER dbo.trg_Urunler_InsteadOfDelete
ON dbo.Urunler
INSTEAD OF DELETE
AS
BEGIN
    IF @@ROWCOUNT = 0
        RETURN;

    SET NOCOUNT ON;

    UPDATE u
    SET
        u.Durum = N'Arşivde',
        u.ArsivTarihi = COALESCE(u.ArsivTarihi, SYSDATETIME()),
        u.GuncellemeTarihi = SYSDATETIME()
    FROM dbo.Urunler u
    INNER JOIN deleted d ON d.UrunID = u.UrunID;

    INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
    SELECT N'Urunler', N'ARCHIVE', d.UrunID,
           CONCAT(N'INSTEAD OF DELETE ile arşive çekildi: ', d.UrunKodu, N' - ', d.UrunAdi)
    FROM deleted d;
END
GO

-- ============================================================================
-- 5. Urunler AFTER INSERT, UPDATE Trigger: Ürün Girişi ve Fiyat/Durum Takibi
-- ============================================================================
CREATE OR ALTER TRIGGER dbo.trg_Urunler_Takip
ON dbo.Urunler
AFTER INSERT, UPDATE
AS
BEGIN
    IF @@ROWCOUNT = 0 OR TRIGGER_NESTLEVEL() > 1
        RETURN;

    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM deleted)
    BEGIN
        UPDATE u
        SET u.GuncellemeTarihi = SYSDATETIME()
        FROM dbo.Urunler u
        INNER JOIN inserted i ON i.UrunID = u.UrunID;

        INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
        SELECT N'Urunler', N'UPDATE', i.UrunID,
               CONCAT(N'Ürün güncellendi (', i.UrunKodu, N'): Durum ', d.Durum, N'->', i.Durum,
                      N', Fiyat ', d.SatisFiyati, N'->', i.SatisFiyati, N', Stok ', d.StokAdedi, N'->', i.StokAdedi)
        FROM inserted i
        INNER JOIN deleted d ON d.UrunID = i.UrunID;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.IslemLoglari (TabloAdi, IslemTuru, KayitID, Aciklama)
        SELECT N'Urunler', N'INSERT', i.UrunID,
               CONCAT(N'Yeni vintage ürün: ', i.UrunKodu, N' - ', i.UrunAdi, N' (', i.Donem, N', ', i.Beden, N')')
        FROM inserted i;
    END
END
GO

PRINT N'Tüm Trigger tanımları başarıyla oluşturuldu.';
GO
