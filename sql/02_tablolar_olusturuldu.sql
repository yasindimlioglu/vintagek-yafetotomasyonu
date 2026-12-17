-- ============================================================================
-- 02_CreateTables.sql
-- Vintage Kıyafet Mağazası Otomasyonu - 3NF Tablo ve Kısıtlama Tanımları
-- ============================================================================

USE VintageMagazaDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 1. Kategoriler
IF OBJECT_ID(N'dbo.Kategoriler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kategoriler
    (
        KategoriID      INT IDENTITY(1,1) NOT NULL,
        KategoriAdi     NVARCHAR(80)      NOT NULL,
        Aciklama        NVARCHAR(250)     NULL,
        AktifMi         BIT               NOT NULL CONSTRAINT DF_Kategoriler_AktifMi DEFAULT (1),
        OlusturmaTarihi DATETIME2(0)      NOT NULL CONSTRAINT DF_Kategoriler_OlusturmaTarihi DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Kategoriler PRIMARY KEY CLUSTERED (KategoriID),
        CONSTRAINT UQ_Kategoriler_KategoriAdi UNIQUE (KategoriAdi)
    );
END
GO

-- 2. Tedarikciler
IF OBJECT_ID(N'dbo.Tedarikciler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tedarikciler
    (
        TedarikciID INT IDENTITY(1,1) NOT NULL,
        FirmaAdi    NVARCHAR(120)     NOT NULL,
        YetkiliKisi NVARCHAR(100)     NULL,
        Telefon     NVARCHAR(20)      NOT NULL,
        Eposta      NVARCHAR(120)     NOT NULL,
        Sehir       NVARCHAR(60)      NOT NULL,
        TedarikTuru NVARCHAR(40)      NOT NULL,
        AktifMi     BIT               NOT NULL CONSTRAINT DF_Tedarikciler_AktifMi DEFAULT (1),
        KayitTarihi DATETIME2(0)      NOT NULL CONSTRAINT DF_Tedarikciler_KayitTarihi DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Tedarikciler PRIMARY KEY CLUSTERED (TedarikciID),
        CONSTRAINT UQ_Tedarikciler_Eposta UNIQUE (Eposta),
        CONSTRAINT CK_Tedarikciler_TedarikTuru CHECK (
            TedarikTuru IN (N'Koleksiyoner', N'İkinci El Toptancı', N'Bireysel Satıcı', N'Müzayede')
        )
    );
END
GO

-- 3. Musteriler
IF OBJECT_ID(N'dbo.Musteriler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Musteriler
    (
        MusteriID        INT IDENTITY(1,1) NOT NULL,
        Ad               NVARCHAR(60)      NOT NULL,
        Soyad            NVARCHAR(60)      NOT NULL,
        Telefon          NVARCHAR(20)      NOT NULL,
        Eposta           NVARCHAR(120)     NOT NULL,
        Sehir            NVARCHAR(60)      NOT NULL,
        Adres            NVARCHAR(300)     NULL,
        AktifMi          BIT               NOT NULL CONSTRAINT DF_Musteriler_AktifMi DEFAULT (1),
        KayitTarihi      DATETIME2(0)      NOT NULL CONSTRAINT DF_Musteriler_KayitTarihi DEFAULT (SYSDATETIME()),
        GuncellemeTarihi DATETIME2(0)      NULL,

        CONSTRAINT PK_Musteriler PRIMARY KEY CLUSTERED (MusteriID),
        CONSTRAINT UQ_Musteriler_Eposta UNIQUE (Eposta)
    );
END
GO

-- 4. Urunler
IF OBJECT_ID(N'dbo.Urunler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Urunler
    (
        UrunID           INT IDENTITY(1,1) NOT NULL,
        UrunKodu         NVARCHAR(30)      NOT NULL,
        UrunAdi          NVARCHAR(150)     NOT NULL,
        KategoriID       INT               NOT NULL,
        TedarikciID      INT               NOT NULL,
        Marka            NVARCHAR(80)      NULL,
        Beden            NVARCHAR(20)      NOT NULL,
        Donem            NVARCHAR(20)      NOT NULL,
        Renk             NVARCHAR(40)      NOT NULL,
        Materyal         NVARCHAR(80)      NULL,
        KondisyonDurumu  NVARCHAR(30)      NOT NULL,
        AlisFiyati       DECIMAL(10, 2)    NOT NULL,
        SatisFiyati      DECIMAL(10, 2)    NOT NULL,
        StokAdedi        INT               NOT NULL CONSTRAINT DF_Urunler_StokAdedi DEFAULT (1),
        Durum            NVARCHAR(20)      NOT NULL CONSTRAINT DF_Urunler_Durum DEFAULT (N'Satışta'),
        GirisTarihi      DATETIME2(0)      NOT NULL CONSTRAINT DF_Urunler_GirisTarihi DEFAULT (SYSDATETIME()),
        GuncellemeTarihi DATETIME2(0)      NULL,
        ArsivTarihi      DATETIME2(0)      NULL,
        Aciklama         NVARCHAR(500)     NULL,

        CONSTRAINT PK_Urunler PRIMARY KEY CLUSTERED (UrunID),
        CONSTRAINT UQ_Urunler_UrunKodu UNIQUE (UrunKodu),
        CONSTRAINT FK_Urunler_Kategoriler FOREIGN KEY (KategoriID) REFERENCES dbo.Kategoriler (KategoriID),
        CONSTRAINT FK_Urunler_Tedarikciler FOREIGN KEY (TedarikciID) REFERENCES dbo.Tedarikciler (TedarikciID),
        CONSTRAINT CK_Urunler_Donem CHECK (
            Donem IN (N'60''lar', N'70''ler', N'80''ler', N'90''lar', N'Y2K', N'2010''lar', N'Diğer')
        ),
        CONSTRAINT CK_Urunler_Kondisyon CHECK (
            KondisyonDurumu IN (N'Kusursuz (Deadstock)', N'Çok İyi', N'İyi', N'Hafif Kusurlu')
        ),
        CONSTRAINT CK_Urunler_AlisFiyati CHECK (AlisFiyati >= 0),
        CONSTRAINT CK_Urunler_SatisFiyati CHECK (SatisFiyati >= 0),
        CONSTRAINT CK_Urunler_StokAdedi CHECK (StokAdedi >= 0),
        CONSTRAINT CK_Urunler_Durum CHECK (
            Durum IN (N'Satışta', N'Satıldı', N'Rezerve', N'Arşivde')
        )
    );
END
GO

-- 5. Siparisler (3NF: Sipariş başlığı; toplam tutar Satislar üzerinden türetilir)
IF OBJECT_ID(N'dbo.Siparisler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Siparisler
    (
        SiparisID        INT IDENTITY(1,1) NOT NULL,
        SiparisKodu      NVARCHAR(30)      NOT NULL,
        MusteriID        INT               NOT NULL,
        SiparisTarihi    DATETIME2(0)      NOT NULL CONSTRAINT DF_Siparisler_SiparisTarihi DEFAULT (SYSDATETIME()),
        OdemeYontemi     NVARCHAR(30)      NOT NULL,
        SiparisDurumu    NVARCHAR(30)      NOT NULL CONSTRAINT DF_Siparisler_SiparisDurumu DEFAULT (N'Hazırlanıyor'),
        TeslimatAdresi   NVARCHAR(300)     NOT NULL,
        Notlar           NVARCHAR(300)     NULL,
        GuncellemeTarihi DATETIME2(0)      NULL,

        CONSTRAINT PK_Siparisler PRIMARY KEY CLUSTERED (SiparisID),
        CONSTRAINT UQ_Siparisler_SiparisKodu UNIQUE (SiparisKodu),
        CONSTRAINT FK_Siparisler_Musteriler FOREIGN KEY (MusteriID) REFERENCES dbo.Musteriler (MusteriID),
        CONSTRAINT CK_Siparisler_OdemeYontemi CHECK (
            OdemeYontemi IN (N'Kredi Kartı', N'Nakit', N'Havale/EFT', N'Kapıda Ödeme')
        ),
        CONSTRAINT CK_Siparisler_SiparisDurumu CHECK (
            SiparisDurumu IN (N'Hazırlanıyor', N'Kargolandı', N'Teslim Edildi', N'İptal Edildi')
        )
    );
END
GO

-- 6. Satislar (3NF: Sipariş kalemi / satış işlemi; MusteriID Siparisler üzerinden erişilir)
IF OBJECT_ID(N'dbo.Satislar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Satislar
    (
        SatisID          INT IDENTITY(1,1) NOT NULL,
        SiparisID        INT               NOT NULL,
        UrunID           INT               NOT NULL,
        Adet             INT               NOT NULL CONSTRAINT DF_Satislar_Adet DEFAULT (1),
        BirimSatisFiyati DECIMAL(10, 2)    NOT NULL,
        IndirimTutari    DECIMAL(10, 2)    NOT NULL CONSTRAINT DF_Satislar_IndirimTutari DEFAULT (0),
        SatisTarihi      DATETIME2(0)      NOT NULL CONSTRAINT DF_Satislar_SatisTarihi DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Satislar PRIMARY KEY CLUSTERED (SatisID),
        CONSTRAINT FK_Satislar_Siparisler FOREIGN KEY (SiparisID) REFERENCES dbo.Siparisler (SiparisID),
        CONSTRAINT FK_Satislar_Urunler FOREIGN KEY (UrunID) REFERENCES dbo.Urunler (UrunID),
        CONSTRAINT CK_Satislar_Adet CHECK (Adet > 0),
        CONSTRAINT CK_Satislar_BirimSatisFiyati CHECK (BirimSatisFiyati >= 0),
        CONSTRAINT CK_Satislar_IndirimTutari CHECK (IndirimTutari >= 0)
    );
END
GO

-- 7. IslemLoglari (Trigger'ların INSERT/UPDATE/DELETE/ARCHIVE kayıtları için yardımcı tablo)
IF OBJECT_ID(N'dbo.IslemLoglari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.IslemLoglari
    (
        LogID       BIGINT IDENTITY(1,1) NOT NULL,
        TabloAdi    NVARCHAR(60)         NOT NULL,
        IslemTuru   NVARCHAR(30)         NOT NULL,
        KayitID     INT                  NOT NULL,
        Aciklama    NVARCHAR(500)        NOT NULL,
        IslemTarihi DATETIME2(0)         NOT NULL CONSTRAINT DF_IslemLoglari_IslemTarihi DEFAULT (SYSDATETIME()),
        Kullanici   NVARCHAR(128)        NOT NULL CONSTRAINT DF_IslemLoglari_Kullanici DEFAULT (SUSER_SNAME()),

        CONSTRAINT PK_IslemLoglari PRIMARY KEY CLUSTERED (LogID)
    );
END
GO

PRINT N'Tüm 3NF tablolar ve kısıtlamalar başarıyla oluşturuldu.';
GO
