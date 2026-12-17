-- ============================================================================
-- 07_SeedData.sql
-- Vintage Kıyafet Mağazası Otomasyonu - Örnek Vintage Verileri
-- ============================================================================

USE VintageMagazaDB;
GO

SET NOCOUNT ON;
GO

-- 1. Kategoriler
IF NOT EXISTS (SELECT 1 FROM dbo.Kategoriler)
BEGIN
    INSERT INTO dbo.Kategoriler (KategoriAdi, Aciklama, AktifMi)
    VALUES
        (N'Ceket & Mont',       N'Deri, denim, süet ve bomber vintage dış giyim ürünleri', 1),
        (N'Elbise & Etek',      N'70''ler bohem, 90''lar slip ve retro parti elbiseleri', 1),
        (N'Denim & Pantolon',   N'Yüksek bel mom jean, kargo ve kadife pantolonlar', 1),
        (N'Gömlek & Bluz',      N'İpek, ekose oduncu ve desenli retro gömlekler', 1),
        (N'Kazak & Sweatshirt', N'90''lar kolej sweatshirtleri ve el örgüsü trikolar', 1),
        (N'Aksesuar & Çanta',   N'Vintage deri çantalar, kemerler ve güneş gözlükleri', 1);
END
GO

-- 2. Tedarikciler
IF NOT EXISTS (SELECT 1 FROM dbo.Tedarikciler)
BEGIN
    INSERT INTO dbo.Tedarikciler (FirmaAdi, YetkiliKisi, Telefon, Eposta, Sehir, TedarikTuru, AktifMi)
    VALUES
        (N'Moda Nostalji Koleksiyon', N'Selin Arslan',   N'0532-111-2233', N'selin@modanostalji.com',    N'İstanbul', N'Koleksiyoner',       1),
        (N'Ege Retro Toptan',         N'Kerem Aydın',    N'0533-222-3344', N'kerem@egeretro.com',        N'İzmir',    N'İkinci El Toptancı', 1),
        (N'Beyoğlu Vintage Mezadı',   N'Defne Koç',      N'0535-333-4455', N'defne@beyoglumuzayede.com', N'İstanbul', N'Müzayede',           1),
        (N'Ankara Gardırop Seçkisi',  N'Barış Yıldırım', N'0542-444-5566', N'baris@ankaragardirop.com',  N'Ankara',   N'Bireysel Satıcı',    1);
END
GO

-- 3. Musteriler
IF NOT EXISTS (SELECT 1 FROM dbo.Musteriler)
BEGIN
    INSERT INTO dbo.Musteriler (Ad, Soyad, Telefon, Eposta, Sehir, Adres, AktifMi)
    VALUES
        (N'Zeynep', N'Kaya',      N'0505-101-2030', N'zeynep.kaya@mail.com',     N'İstanbul', N'Caferağa Mah. Moda Cad. No:42 Kadıköy', 1),
        (N'Emre',   N'Demir',     N'0506-202-3040', N'emre.demir@mail.com',      N'İstanbul', N'Cihangir Mah. Akarsu Cad. No:18 Beyoğlu', 1),
        (N'İrem',   N'Şahin',     N'0507-303-4050', N'irem.sahin@mail.com',      N'İzmir',    N'Alsancak Mah. Kıbrıs Şehitleri No:95 Konak', 1),
        (N'Can',    N'Yılmaz',    N'0530-404-5060', N'can.yilmaz@mail.com',      N'Ankara',   N'Bahçelievler 7. Cad. No:54 Çankaya', 1),
        (N'Melis',  N'Öztürk',    N'0531-505-6070', N'melis.ozturk@mail.com',    N'İstanbul', N'Teşvikiye Mah. Vali Konağı No:12 Şişli', 1),
        (N'Deniz',  N'Aksoy',     N'0534-606-7080', N'deniz.aksoy@mail.com',     N'Bursa',    N'FSM Bulvarı No:33 Nilüfer', 1);
END
GO

-- 4. Urunler (16 adet dönemlik vintage parça)
IF NOT EXISTS (SELECT 1 FROM dbo.Urunler)
BEGIN
    DECLARE @KatCeket    INT = (SELECT KategoriID FROM dbo.Kategoriler WHERE KategoriAdi = N'Ceket & Mont');
    DECLARE @KatElbise   INT = (SELECT KategoriID FROM dbo.Kategoriler WHERE KategoriAdi = N'Elbise & Etek');
    DECLARE @KatDenim    INT = (SELECT KategoriID FROM dbo.Kategoriler WHERE KategoriAdi = N'Denim & Pantolon');
    DECLARE @KatGomlek   INT = (SELECT KategoriID FROM dbo.Kategoriler WHERE KategoriAdi = N'Gömlek & Bluz');
    DECLARE @KatKazak    INT = (SELECT KategoriID FROM dbo.Kategoriler WHERE KategoriAdi = N'Kazak & Sweatshirt');
    DECLARE @KatAksesuar INT = (SELECT KategoriID FROM dbo.Kategoriler WHERE KategoriAdi = N'Aksesuar & Çanta');

    DECLARE @Ted1 INT = (SELECT TedarikciID FROM dbo.Tedarikciler WHERE Eposta = N'selin@modanostalji.com');
    DECLARE @Ted2 INT = (SELECT TedarikciID FROM dbo.Tedarikciler WHERE Eposta = N'kerem@egeretro.com');
    DECLARE @Ted3 INT = (SELECT TedarikciID FROM dbo.Tedarikciler WHERE Eposta = N'defne@beyoglumuzayede.com');
    DECLARE @Ted4 INT = (SELECT TedarikciID FROM dbo.Tedarikciler WHERE Eposta = N'baris@ankaragardirop.com');

    INSERT INTO dbo.Urunler
        (UrunKodu, UrunAdi, KategoriID, TedarikciID, Marka, Beden, Donem, Renk, Materyal, KondisyonDurumu, AlisFiyati, SatisFiyati, StokAdedi, Durum, GirisTarihi, Aciklama)
    VALUES
        (N'VNT-90-001', N'Levi''s 501 Taşlanmış Denim Ceket',        @KatCeket,    @Ted1, N'Levi''s',            N'M',        N'90''lar', N'Mavi',          N'%100 Pamuk Denim',     N'Çok İyi',               850.00,  2200.00, 1, N'Satışta', '2026-10-05', N'Orijinal 1994 üretimi kırmızı etiketli denim ceket'),
        (N'VNT-80-002', N'Oversize Hakiki Deri Motorcu Ceketi',       @KatCeket,    @Ted3, N'Schott NYC',         N'L',        N'80''ler', N'Siyah',         N'Hakiki Dana Derisi',   N'İyi',                   1900.00, 4800.00, 1, N'Satışta', '2026-10-10', N'Ağır gramajlı vintage deri ceket'),
        (N'VNT-70-003', N'Bohem Çiçek Desenli İpek Maxi Elbise',      @KatElbise,   @Ted1, N'Biba Vintage',       N'S',        N'70''ler', N'Bordo',         N'%100 İpek',            N'Kusursuz (Deadstock)',  1200.00, 3400.00, 1, N'Satışta', '2026-10-12', N'Etiketi üzerinde hiç giyilmemiş 70''ler koleksiyon parçası'),
        (N'VNT-90-004', N'Saten Askılı Minimalist Slip Elbise',       @KatElbise,   @Ted2, N'Calvin Klein',       N'S',        N'90''lar', N'Zümrüt Yeşili', N'Saten',                N'Çok İyi',               600.00,  1650.00, 1, N'Satışta', '2026-10-18', N'90''lar ikonik minimalist kesim'),
        (N'VNT-90-005', N'Yüksek Bel Mom Fit Vintage Jean',           @KatDenim,    @Ted2, N'Lee',                N'38',       N'90''lar', N'Açık Mavi',     N'%100 Pamuk Denim',     N'Çok İyi',               450.00,  1250.00, 2, N'Satışta', '2026-10-20', N'Orijinal yüksek bel kesim'),
        (N'VNT-Y2K-006',N'Düşük Bel Kargo Paraşüt Pantolon',          @KatDenim,    @Ted4, N'Diesel',             N'M',        N'Y2K',     N'Haki',          N'Pamuk Karışımlı',      N'İyi',                   500.00,  1400.00, 1, N'Satışta', '2026-11-01', N'2000''ler başı Y2K sokak modası'),
        (N'VNT-80-007', N'Vatkalı İpek Retro Bluz',                   @KatGomlek,   @Ted3, N'Yves Saint Laurent', N'M',        N'80''ler', N'Krem',          N'%100 İpek',            N'Çok İyi',               1100.00, 2950.00, 1, N'Satışta', '2026-11-03', N'Sedef düğmeli 80''ler dönemi bluz'),
        (N'VNT-90-008', N'Flanel Ekose Oduncu Gömleği',               @KatGomlek,   @Ted2, N'Pendleton',          N'L',        N'90''lar', N'Kırmızı',       N'%100 Yün',             N'İyi',                   420.00,  1150.00, 2, N'Satışta', '2026-11-05', N'Grunge dönemi orijinal yün gömlek'),
        (N'VNT-90-009', N'Champion Kolej Nakışlı Sweatshirt',         @KatKazak,    @Ted1, N'Champion',           N'L',        N'90''lar', N'Lacivert',      N'Kalın Şardonlu Pamuk', N'Çok İyi',               550.00,  1600.00, 1, N'Satışta', '2026-11-08', N'Reverse Weave 90''lar koleksiyonu'),
        (N'VNT-80-010', N'Geometrik Desenli El Örgüsü Triko Kazak',   @KatKazak,    @Ted4, N'No-Name Vintage',    N'M',        N'80''ler', N'Hardal',        N'Yün Akrilik',          N'İyi',                   320.00,  950.00,  1, N'Satışta', '2026-11-10', N'Canlı renkli 80''ler kış kazağı'),
        (N'VNT-70-011', N'Süet Püsküllü Kovboy Ceketi',               @KatCeket,    @Ted3, N'Pioneer Wear',       N'M',        N'70''ler', N'Taba',          N'Hakiki Süet',          N'Hafif Kusurlu',         1300.00, 3100.00, 1, N'Satışta', '2026-11-12', N'Manşet kısmında hafif patina mevcut'),
        (N'VNT-Y2K-012',N'Baget Tokalı Vintage Omuz Çantası',         @KatAksesuar, @Ted1, N'Furla',              N'Standart', N'Y2K',     N'Siyah',         N'Hakiki Deri',          N'Çok İyi',               700.00,  1950.00, 1, N'Satışta', '2026-11-15', N'2000''ler ikonik baget çanta formu'),
        (N'VNT-90-013', N'Oval Çerçeveli Retro Güneş Gözlüğü',        @KatAksesuar, @Ted2, N'Ray-Ban',            N'Standart', N'90''lar', N'Altın',         N'Metal Çerçeve',        N'Kusursuz (Deadstock)',  650.00,  1800.00, 1, N'Satışta', '2026-11-18', N'Orijinal kılıfıyla B&L dönemi'),
        (N'VNT-60-014', N'A-Kesim Houndstooth Yün Mini Etek',         @KatElbise,   @Ted3, N'Mary Quant',         N'XS',       N'60''lar', N'Siyah-Beyaz',   N'%100 Yün',             N'Çok İyi',               900.00,  2600.00, 1, N'Satışta', '2026-11-20', N'60''lar mod stil ikonik kazayağı etek'),
        (N'VNT-90-015', N'Oversize Yağmurluk Rüzgarlık',              @KatCeket,    @Ted4, N'Nike',               N'XL',       N'90''lar', N'Mor-Turkuaz',   N'Naylon',               N'İyi',                   480.00,  1350.00, 1, N'Satışta', '2026-11-22', N'Renk bloklu 90''lar spor rüzgarlık'),
        (N'VNT-80-016', N'Defolu Vintage Kadife Blazer (Arşiv Adayı)',@KatCeket,    @Ted4, N'Pierre Cardin',      N'M',        N'80''ler', N'Kahverengi',    N'Fitilli Kadife',       N'Hafif Kusurlu',         300.00,  890.00,  1, N'Satışta', '2026-11-24', N'Astar onarımı beklediği için arşive alınacak');
END
GO

-- 5. Siparişler ve Satışlar (Trigger'lar stok adedini düşürüp Satıldı yapacaktır)
IF NOT EXISTS (SELECT 1 FROM dbo.Siparisler)
BEGIN
    DECLARE @M1 INT = (SELECT MusteriID FROM dbo.Musteriler WHERE Eposta = N'zeynep.kaya@mail.com');
    DECLARE @M2 INT = (SELECT MusteriID FROM dbo.Musteriler WHERE Eposta = N'emre.demir@mail.com');
    DECLARE @M3 INT = (SELECT MusteriID FROM dbo.Musteriler WHERE Eposta = N'irem.sahin@mail.com');
    DECLARE @M4 INT = (SELECT MusteriID FROM dbo.Musteriler WHERE Eposta = N'can.yilmaz@mail.com');
    DECLARE @M5 INT = (SELECT MusteriID FROM dbo.Musteriler WHERE Eposta = N'melis.ozturk@mail.com');

    DECLARE @U1  INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunKodu = N'VNT-90-001');
    DECLARE @U3  INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunKodu = N'VNT-70-003');
    DECLARE @U4  INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunKodu = N'VNT-90-004');
    DECLARE @U5  INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunKodu = N'VNT-90-005');
    DECLARE @U6  INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunKodu = N'VNT-Y2K-006');
    DECLARE @U8  INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunKodu = N'VNT-90-008');
    DECLARE @U9  INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunKodu = N'VNT-90-009');
    DECLARE @U12 INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunKodu = N'VNT-Y2K-012');
    DECLARE @U15 INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunKodu = N'VNT-90-015');
    DECLARE @U16 INT = (SELECT UrunID FROM dbo.Urunler WHERE UrunKodu = N'VNT-80-016');

    -- Sipariş 1: Zeynep Kaya (Ekim 2026)
    DECLARE @S1 INT;
    EXEC dbo.sp_SiparisEkle
        @SiparisKodu = N'SIP-2026-0001', @MusteriID = @M1, @OdemeYontemi = N'Kredi Kartı',
        @SiparisDurumu = N'Teslim Edildi', @TeslimatAdresi = N'Kadıköy, İstanbul',
        @SiparisTarihi = '2026-10-25', @YeniSiparisID = @S1 OUTPUT;

    EXEC dbo.sp_SatisEkle @SiparisID = @S1, @UrunID = @U1, @Adet = 1, @BirimSatisFiyati = 2200.00, @IndirimTutari = 100.00, @SatisTarihi = '2026-10-25';
    EXEC dbo.sp_SatisEkle @SiparisID = @S1, @UrunID = @U3, @Adet = 1, @BirimSatisFiyati = 3400.00, @IndirimTutari = 0.00,   @SatisTarihi = '2026-10-25';

    -- Sipariş 2: Emre Demir (Kasım 2026)
    DECLARE @S2 INT;
    EXEC dbo.sp_SiparisEkle
        @SiparisKodu = N'SIP-2026-0002', @MusteriID = @M2, @OdemeYontemi = N'Havale/EFT',
        @SiparisDurumu = N'Teslim Edildi', @TeslimatAdresi = N'Beyoğlu, İstanbul',
        @SiparisTarihi = '2026-11-16', @YeniSiparisID = @S2 OUTPUT;

    EXEC dbo.sp_SatisEkle @SiparisID = @S2, @UrunID = @U8, @Adet = 1, @BirimSatisFiyati = 1150.00, @IndirimTutari = 0.00,  @SatisTarihi = '2026-11-16';
    EXEC dbo.sp_SatisEkle @SiparisID = @S2, @UrunID = @U9, @Adet = 1, @BirimSatisFiyati = 1600.00, @IndirimTutari = 50.00, @SatisTarihi = '2026-11-16';

    -- Sipariş 3: Zeynep Kaya (Kasım 2026 - ikinci siparişi)
    DECLARE @S3 INT;
    EXEC dbo.sp_SiparisEkle
        @SiparisKodu = N'SIP-2026-0003', @MusteriID = @M1, @OdemeYontemi = N'Kredi Kartı',
        @SiparisDurumu = N'Teslim Edildi', @TeslimatAdresi = N'Kadıköy, İstanbul',
        @SiparisTarihi = '2026-11-28', @YeniSiparisID = @S3 OUTPUT;

    EXEC dbo.sp_SatisEkle @SiparisID = @S3, @UrunID = @U12, @Adet = 1, @BirimSatisFiyati = 1950.00, @IndirimTutari = 0.00, @SatisTarihi = '2026-11-28';

    -- Sipariş 4: İrem Şahin (Aralık 2026)
    DECLARE @S4 INT;
    EXEC dbo.sp_SiparisEkle
        @SiparisKodu = N'SIP-2026-0004', @MusteriID = @M3, @OdemeYontemi = N'Kredi Kartı',
        @SiparisDurumu = N'Kargolandı', @TeslimatAdresi = N'Konak, İzmir',
        @SiparisTarihi = '2026-12-05', @YeniSiparisID = @S4 OUTPUT;

    EXEC dbo.sp_SatisEkle @SiparisID = @S4, @UrunID = @U4, @Adet = 1, @BirimSatisFiyati = 1650.00, @IndirimTutari = 0.00,  @SatisTarihi = '2026-12-05';
    EXEC dbo.sp_SatisEkle @SiparisID = @S4, @UrunID = @U5, @Adet = 1, @BirimSatisFiyati = 1250.00, @IndirimTutari = 50.00, @SatisTarihi = '2026-12-05';

    -- Sipariş 5: Can Yılmaz (Aralık 2026)
    DECLARE @S5 INT;
    EXEC dbo.sp_SiparisEkle
        @SiparisKodu = N'SIP-2026-0005', @MusteriID = @M4, @OdemeYontemi = N'Nakit',
        @SiparisDurumu = N'Teslim Edildi', @TeslimatAdresi = N'Çankaya, Ankara',
        @SiparisTarihi = '2026-12-10', @YeniSiparisID = @S5 OUTPUT;

    EXEC dbo.sp_SatisEkle @SiparisID = @S5, @UrunID = @U6,  @Adet = 1, @BirimSatisFiyati = 1400.00, @IndirimTutari = 0.00, @SatisTarihi = '2026-12-10';
    EXEC dbo.sp_SatisEkle @SiparisID = @S5, @UrunID = @U15, @Adet = 1, @BirimSatisFiyati = 1350.00, @IndirimTutari = 0.00, @SatisTarihi = '2026-12-10';

    -- Sipariş 6: Melis Öztürk (Aralık 2026 - iptal testi için örnek)
    DECLARE @S6 INT;
    EXEC dbo.sp_SiparisEkle
        @SiparisKodu = N'SIP-2026-0006', @MusteriID = @M5, @OdemeYontemi = N'Kapıda Ödeme',
        @SiparisDurumu = N'Hazırlanıyor', @TeslimatAdresi = N'Şişli, İstanbul',
        @SiparisTarihi = '2026-12-14', @YeniSiparisID = @S6 OUTPUT;

    EXEC dbo.sp_SatisEkle @SiparisID = @S6, @UrunID = @U5, @Adet = 1, @BirimSatisFiyati = 1250.00, @IndirimTutari = 0.00, @SatisTarihi = '2026-12-14';

    -- Örnek: VNT-80-016 ürününü sp_UrunSil ile silmeye çalış (INSTEAD OF DELETE ile arşive çekilecek)
    EXEC dbo.sp_UrunSil @UrunID = @U16;
END
GO

PRINT N'Örnek vintage mağaza verileri başarıyla yüklendi.';
GO
