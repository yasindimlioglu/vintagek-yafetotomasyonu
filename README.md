# Vintage Kıyafet Mağazası Otomasyonu (`VintageMagazaDB`)

Bu proje, **Microsoft SQL Server (MSSQL)** üzerinde **3NF (Üçüncü Normal Form)** kurallarına uygun olarak geliştirilen bir Vintage Kıyafet Mağazası Otomasyonu veritabanı sistemidir.

> **Canlı Takip Notu:** Aşağıdaki her aşama tamamlandıkça bu dosya anlık olarak `[x] Yapıldı` şeklinde güncellenmektedir.

---

## Uygulama Planı ve Aşamalı İlerleme Takibi

### Aşama 1: Proje Altyapısı ve Veritabanı
- [x] **1.1** `README.md` aşamalı takip dosyasının oluşturulması — **Yapıldı**
- [x] **1.2** `VintageMagazaDB` veritabanının `Turkish_CI_AS` collation ile MSSQL üzerinde oluşturulması (`sql/01_CreateDatabase.sql`) — **Yapıldı**

### Aşama 2: 3NF İlişkisel Tabloların Kurulumu
- [x] **2.1** `Kategoriler` tablosunun oluşturulması — **Yapıldı**
- [x] **2.2** `Tedarikciler` tablosunun oluşturulması — **Yapıldı**
- [x] **2.3** `Musteriler` tablosunun oluşturulması — **Yapıldı**
- [x] **2.4** `Urunler` tablosunun vintage alanlarıyla (`Beden`, `Donem`, `KondisyonDurumu`, `Durum`, `StokAdedi`, `AlisFiyati`, `SatisFiyati`, `GirisTarihi`, `ArsivTarihi`) oluşturulması — **Yapıldı**
- [x] **2.5** `Siparisler` tablosunun oluşturulması (Sipariş başlığı, 3NF uyumlu) — **Yapıldı**
- [x] **2.6** `Satislar` tablosunun oluşturulması (Satış kalemleri, `SiparisID` & `UrunID` FK) — **Yapıldı**
- [x] **2.7** `IslemLoglari` yardımcı takip tablosunun oluşturulması (`sql/02_CreateTables.sql`) — **Yapıldı**

### Aşama 3: Arama Performansı İçin Non-Clustered Index'ler (3 Tablo)
- [x] **3.1** `Urunler` -> `IX_Urunler_SatisArama` (`Durum, Donem, Beden, KategoriID, KondisyonDurumu` + `INCLUDE`) — **Yapıldı**
- [x] **3.2** `Musteriler` -> `IX_Musteriler_AdSoyad_Sehir` (`Soyad, Ad, Sehir` + `INCLUDE`) — **Yapıldı**
- [x] **3.3** `Satislar` -> `IX_Satislar_Tarih_Urun` (`SatisTarihi, UrunID` + `INCLUDE`) (`sql/03_CreateIndexes.sql`) — **Yapıldı**

### Aşama 4: Trigger'lar (3 Tablo Takip/İşlem + 1 Tablo `INSTEAD OF DELETE`)
- [x] **4.1** `Satislar` -> `trg_Satislar_TakipVeStok` (`AFTER INSERT, UPDATE, DELETE`: otomatik stok düşme/iade, ürün durumunu `'Satıldı'`/`'Satışta'` yapma ve loglama) — **Yapıldı**
- [x] **4.2** `Siparisler` -> `trg_Siparisler_TakipVeIptal` (`AFTER INSERT, UPDATE, DELETE`: sipariş iptalinde otomatik stok/durum iadesi ve loglama) — **Yapıldı**
- [x] **4.3** `Musteriler` -> `trg_Musteriler_Takip` (`AFTER INSERT, UPDATE, DELETE`: güncelleme zamanı ve işlem loglama) — **Yapıldı**
- [x] **4.4** `Urunler` -> `trg_Urunler_InsteadOfDelete` (`INSTEAD OF DELETE`: fiziksel silme yerine ürünü `'Arşivde'` konumuna çekme) + `trg_Urunler_Takip` (`AFTER INSERT, UPDATE`) (`sql/04_CreateTriggers.sql`) — **Yapıldı**

### Aşama 5: CRUD Stored Procedure'ler (6 Tablo × 4 İşlem = 24 SP)
- [x] **5.1** `Kategoriler` CRUD (`sp_KategoriEkle`, `sp_KategoriSil`, `sp_KategoriGuncelle`, `sp_KategorileriListele`) — **Yapıldı**
- [x] **5.2** `Tedarikciler` CRUD (`sp_TedarikciEkle`, `sp_TedarikciSil`, `sp_TedarikciGuncelle`, `sp_TedarikcileriListele`) — **Yapıldı**
- [x] **5.3** `Musteriler` CRUD (`sp_MusteriEkle`, `sp_MusteriSil`, `sp_MusteriGuncelle`, `sp_MusterileriListele`) — **Yapıldı**
- [x] **5.4** `Urunler` CRUD (`sp_UrunEkle`, `sp_UrunSil`, `sp_UrunGuncelle`, `sp_UrunleriListele`) — **Yapıldı**
- [x] **5.5** `Siparisler` CRUD (`sp_SiparisEkle`, `sp_SiparisSil`, `sp_SiparisGuncelle`, `sp_SiparisleriListele`) — **Yapıldı**
- [x] **5.6** `Satislar` CRUD (`sp_SatisEkle`, `sp_SatisSil`, `sp_SatisGuncelle`, `sp_SatislariListele`) (`sql/05_CreateStoredProcedures_CRUD.sql`) — **Yapıldı**

### Aşama 6: Özel Yönetim ve Raporlama Sorguları (7 Sorgu)
- [x] **6.1** `sp_DinamikUrunFiltrele` (1 - Dinamik Ürün Filtreleme / Arama: Dönem, Beden, Kategori, Kondisyon) — **Yapıldı**
- [x] **6.2** `vw_KategoriBazliSatisRaporu` (2 - Kategori Bazlı Satış ve Ciro Raporu) — **Yapıldı**
- [x] **6.3** `vw_DonemlereGoreEnCokSatanlar` (3 - Dönemlere Göre En Çok Satanlar) — **Yapıldı**
- [x] **6.4** `vw_EnDegerliMusteriler` (4 - En Değerli Müşteriler / Sadakat Analizi) — **Yapıldı**
- [x] **6.5** `vw_TedarikciPerformansRaporu` (5 - Tedarikçi Performans Raporu: satış hızı ve kâr katkısı) — **Yapıldı**
- [x] **6.6** `sp_TarihAraligiSatisOzeti` (6 - Aylık / Tarih Aralığı Satış Özeti) — **Yapıldı**
- [x] **6.7** `vw_ArsivVeSatilanUrunler` (7 - Arşivdeki / Pasif Ürünler Listesi) (`sql/06_CreateReports_Views_SP.sql`) — **Yapıldı**

### Aşama 7: Örnek Veriler ve Doğrulama Testleri
- [x] **7.1** Örnek vintage mağaza verilerinin yüklenmesi (`sql/07_SeedData.sql`) — **Yapıldı**
- [x] **7.2** CRUD, Trigger, `INSTEAD OF DELETE`, Index ve 7 özel raporlama sorgusunun uçtan uca test edilmesi (`sql/08_VerificationTests.sql`) — **Yapıldı**

---

## Faz 2: C# Windows Forms (.NET Framework 4.8) Masaüstü Otomasyonu

### Aşama 8: Ek Stored Procedure Katmanı (%100 SP Uyumu)
- [x] **8.1** 5 Raporlama View'ı, `IslemLoglari` ve `sp_UrunleriListele` iyileştirmesi için Stored Procedure betiğinin oluşturulması ve çalıştırılması (`sql/09_WinForms_Rapor_Ve_Log_SP.sql`) — **Yapıldı**

### Aşama 9: .NET Framework 4.8 Solution, Proje ve Altyapı
- [x] **9.1** `VintageMagazaOtomasyonu.sln` ve `VintageMagazaOtomasyonu.csproj` (.NET Framework 4.8 WinForms) dosyalarının oluşturulması — **Yapıldı**
- [x] **9.2** `App.config` MSSQL (`VintageMagazaDB`) bağlantı ayarının eklenmesi — **Yapıldı**
- [x] **9.3** `Data/SqlHelper.cs` (`CommandType.StoredProcedure` tabanlı veri erişim sınıfı) yazılması — **Yapıldı**
- [x] **9.4** `Theme/VintageTheme.cs` (Vintage renk paleti `#EFECE6`/`#F5F2EB`, `#3B281E`, `#3E422E`, `#631F25`, `#B08D42` ve `Georgia` + `Segoe UI` stil yardımcısı) yazılması — **Yapıldı**

### Aşama 10: Ana Menü ve Temel Tablo Formları
- [x] **10.1** `Form1` (Ana Menü — 6 tablo, Raporlar ve İşlem Logları butonları + canlı DB durum göstergesi) — **Yapıldı**
- [x] **10.2** `FrmKategoriler` (`sp_KategorileriListele`, `sp_KategoriEkle`, `sp_KategoriGuncelle`, `sp_KategoriSil`) — **Yapıldı**
- [x] **10.3** `FrmTedarikciler` (`sp_TedarikcileriListele`, `sp_TedarikciEkle`, `sp_TedarikciGuncelle`, `sp_TedarikciSil`) — **Yapıldı**
- [x] **10.4** `FrmMusteriler` (`sp_MusterileriListele`, `sp_MusteriEkle`, `sp_MusteriGuncelle`, `sp_MusteriSil` + Trigger bilgi/log butonu) — **Yapıldı**

### Aşama 11: Ürün, Sipariş, Satış, Raporlar ve Log Formları
- [x] **11.1** `FrmUrunler` (`sp_UrunleriListele`, `sp_UrunEkle`, `sp_UrunGuncelle`, `sp_UrunSil` — `INSTEAD OF DELETE` arşivleme uyarısı & canlı log görünümü) — **Yapıldı**
- [x] **11.2** `FrmSiparisler` (`sp_SiparisleriListele`, `sp_SiparisEkle`, `sp_SiparisGuncelle`, `sp_SiparisSil` — İptal durumunda otomatik stok iadesi trigger bilgilendirmesi) — **Yapıldı**
- [x] **11.3** `FrmSatislar` (`sp_SatislariListele`, `sp_SatisEkle`, `sp_SatisGuncelle`, `sp_SatisSil` — Otomatik stok düşme/`Satıldı` trigger bilgilendirmesi) — **Yapıldı**
- [x] **11.4** `FrmRaporlar` (7 özel raporlama sorgusunun tamamı `CommandType.StoredProcedure` ile sekmeli arayüzde) — **Yapıldı**
- [x] **11.5** `FrmIslemLoglari` (`sp_IslemLoglariListele` ile tablo ve işlem türüne göre trigger kayıtları) — **Yapıldı**

### Aşama 12: Derleme ve Doğrulama
- [x] **12.1** `MSBuild.exe` ile Solution'ın (`Debug` ve `Release`) hatasız derlenmesi — **Yapıldı**
- [x] **12.2** Tüm Stored Procedure çağrılarının ve `VintageMagazaDB` bağlantısının uçtan uca doğrulanması — **Yapıldı**

---

## Faz 3: Vintage Dashboard Arayüz Yenilemesi (`Form1` & Eskitme Tema)

### Aşama 13: Dashboard Stored Procedure ve Altyapı
- [x] **13.1** `sp_DashboardVerileri` (KPI, Son Satışlar, Satış Grafiği, Stok/Arşiv Özeti) betiğinin oluşturulması ve çalıştırılması (`sql/10_Dashboard_SP.sql`) — **Yapıldı**
- [x] **13.2** `VintageMagazaOtomasyonu.csproj` içine `System.Windows.Forms.DataVisualization` referansının ve `SqlHelper.ExecuteDataSet` metodunun eklenmesi — **Yapıldı**
- [x] **13.3** `Theme/VintageTheme.cs` renk paletinin eskitme kahve/parşömen tonlarına (`#2B1E16`, `#3B2D24`, `#F2E8D5`, `#E8DCC4`, `#4A3525`, `#6E2C23`, `#B08D42`, `#FAF3E0`, `#261A14`) güncellenmesi — **Yapıldı**

### Aşama 14: `Form1` Vintage Dashboard ve Doğrulama
- [x] **14.1** `Form1` sol sabit menü (Sidebar ~220px, 9 menü butonu + `"Vintage is always a good idea."`), üst banner (`"Good Clothes, Good Mood"`), 4 KPI kartı, Son Satışlar tablosu, `Chart` satış grafiği, Hızlı İşlemler ve Stok/Arşiv Özeti panellerinin uygulanması — **Yapıldı**
- [x] **14.2** `MSBuild.exe` (`Debug` & `Release`) derleme ve tüm 9 formun canlı veritabanı ile doğrulanması — **Yapıldı**

---

## Faz 4: Modern Vintage / Editorial Arayüz & Tek-Pencere Mimarisi

### Aşama 15: Editorial Tema, GDI+ Yuvarlatılmış Kartlar ve Tek-Pencere Mimarisi
- [x] **15.1** `Theme/VintageTheme.cs` modern editorial palet (`#F7F4EE`, `#1F1C19`, `#FFFFFF`, `#E2DCD0`, `#9A4C38`, `#4F6354`, `#1E1B18`, `#6E655E`), GDI+ `10px` yuvarlatılmış kart/buton çizimi ve `DataGridView` mavi seçim hatası (`#EFE6D8`, `#F0EBE1`, `SingleHorizontal`) düzeltmesinin uygulanması — **Yapıldı**
- [x] **15.2** Tüm alt formların (`FrmKategoriler`, `FrmTedarikciler`, `FrmMusteriler`, `FrmUrunler`, `FrmSiparisler`, `FrmSatislar`, `FrmRaporlar`, `FrmIslemLoglari`) gömülü modda (`TopLevel = false`) iç başlık çubuksuz, genişlik/Anchor uyumlu ve `pnlContent` içi log geçişli hale getirilmesi — **Yapıldı**
- [x] **15.3** `Form1` Tek-Pencere (`pnlContent`) mimarisi, sade üst başlık şeridi, dikey sol şeritli 4 yuvarlatılmış KPI kartı, temiz `#9A4C38` `Chart` ve kesilmesiz yerleşimin uygulanması — **Yapıldı**
- [x] **15.4** `MSBuild.exe` (`Debug` & `Release`) derleme, gömülü tek-pencere navigasyonu ve GDI+ çizim doğrulaması — **Yapıldı**

---

## Faz 5: Scrapbook / Kolaj Vintage Arayüzü & Görsel Varlıklar (`Assets`)

### Aşama 16: Görsel Varlıklar ve Scrapbook Arayüz Dönüşümü
- [x] **16.1** `Assets` klasörünün oluşturulması ve özel Scrapbook görsellerinin (`0xjpgx3a1ccc.jpg`, `REFA86A000.jpg`, sidebar deri/denim dokusu, 4 vintage ürün görseli) üretilip `.csproj` içine eklenmesi — **Yapıldı**
- [x] **16.2** `sp_DashboardVerileri` prosedürüne dönem filtresi (`Bu Ay`, `Son 3 Ay`, `Tüm Zamanlar`) ve ilk 4 stoklu ürün listesinin eklenmesi — **Yapıldı**
- [x] **16.3** `VintageTheme.cs` içine yırtık kağıt (torn paper / scrapbook) kenar çizimi, parşömen `#EFE6D8`, koyu deri `#3D261C`, kiremit-bordo `#6E2C23`/`#9A4C38` ve `Georgia Bold Italic` tipografisinin eklenmesi — **Yapıldı**
- [x] **16.4** `Form1` tam genişlik `0xjpgx3a1ccc.jpg` üst banner, `230px` koyu deri/denim sidebar (`REFA86A000.jpg` rozet + `Vintage Forever` alt etiket), `StatusStrip` (`Bağlantı Durumu: Aktif`, `Kullanıcı: Admin`, canlı saat), 4 yırtık kağıt KPI kartı, `Son Satışlar`, dönem filtreli `Satış Grafiği`, 4 resimli `Stok Durumu` ve `Hızlı İşlemler` panellerinin uygulanması — **Yapıldı**
- [x] **16.5** `MSBuild.exe` (`Debug` & `Release`) derleme ve tüm görsellerin/formların çalışma zamanı doğrulaması — **Yapıldı**

### Aşama 17: Tüm Ürünler İçin Özel Görseller & Görsel Ürün Kataloğu (`FrmUrunler`)
- [x] **17.1** Veritabanındaki 16 ürünün tamamı için (`VNT-90-001.jpg` – `VNT-80-016.jpg`) ürün isimlerine uygun görsellerin `Assets\Products\` altına yerleştirilmesi ve `.csproj` çıktısına eklenmesi — **Yapıldı**
- [x] **17.2** `VintageTheme.LoadProductImage` yardımcısının eklenmesi ve `Form1` Stok Durumu kartlarının birebir ürün koduna göre görselleştirilmesi — **Yapıldı**
- [x] **17.3** `FrmUrunler` ekranına küçük resim sütunu (`DataGridViewImageColumn`), seçili ürün büyük önizleme kartı (`PictureBox`) ve Scrapbook **Görsel Vitrin / Tablo** geçiş görünümünün eklenmesi — **Yapıldı**
- [x] **17.4** `MSBuild.exe` (`Debug` & `Release`) derleme ve canlı ekran görüntüsü ile doğrulama — **Yapıldı**

---

## Veritabanı Çalıştırma Sırası
```powershell
sqlcmd -S localhost -E -C -f 65001 -i sql/01_CreateDatabase.sql
sqlcmd -S localhost -E -C -f 65001 -i sql/02_CreateTables.sql
sqlcmd -S localhost -E -C -f 65001 -i sql/03_CreateIndexes.sql
sqlcmd -S localhost -E -C -f 65001 -i sql/04_CreateTriggers.sql
sqlcmd -S localhost -E -C -f 65001 -i sql/05_CreateStoredProcedures_CRUD.sql
sqlcmd -S localhost -E -C -f 65001 -i sql/06_CreateReports_Views_SP.sql
sqlcmd -S localhost -E -C -f 65001 -i sql/07_SeedData.sql
sqlcmd -S localhost -E -C -f 65001 -i sql/08_VerificationTests.sql
```
