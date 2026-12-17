namespace VintageMagazaOtomasyonu.Forms
{
    partial class FrmRaporlar
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabRaporlar;
        private System.Windows.Forms.TabPage tabDinamikUrun, tabKategori, tabDonem, tabMusteri, tabTedarikci, tabTarih, tabArsiv;
        private System.Windows.Forms.GroupBox grpFiltreUrun, grpFiltreTarih;
        private System.Windows.Forms.ComboBox cmbDonem, cmbKategori, cmbKondisyon;
        private System.Windows.Forms.TextBox txtBeden, txtMinFiyat, txtMaxFiyat, txtAramaMetni;
        private System.Windows.Forms.DateTimePicker dtpBaslangic, dtpBitis;
        private System.Windows.Forms.Button btnUrunFiltrele, btnUrunTemizle, btnKategoriYenile, btnDonemYenile, btnMusteriYenile, btnTedarikciYenile, btnTarihGetir, btnArsivYenile;
        private System.Windows.Forms.DataGridView dgvDinamikUrun, dgvKategori, dgvDonem, dgvMusteri, dgvTedarikci, dgvTarihSatis, dgvArsiv;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label MakeLbl(string text, int x, int y)
        {
            return new System.Windows.Forms.Label { AutoSize = true, Location = new System.Drawing.Point(x, y), Text = text };
        }

        private void InitializeComponent()
        {
            this.tabRaporlar = new System.Windows.Forms.TabControl();
            this.tabDinamikUrun = new System.Windows.Forms.TabPage("1. Dinamik Ürün Filtreleme");
            this.tabKategori = new System.Windows.Forms.TabPage("2. Kategori Ciro");
            this.tabDonem = new System.Windows.Forms.TabPage("3. Dönem Analizi");
            this.tabMusteri = new System.Windows.Forms.TabPage("4. Sadakat Analizi");
            this.tabTedarikci = new System.Windows.Forms.TabPage("5. Tedarikçi Performans");
            this.tabTarih = new System.Windows.Forms.TabPage("6. Tarih Aralığı Satış");
            this.tabArsiv = new System.Windows.Forms.TabPage("7. Arşiv / Pasif Ürünler");

            this.grpFiltreUrun = new System.Windows.Forms.GroupBox();
            this.cmbDonem = new System.Windows.Forms.ComboBox();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.cmbKondisyon = new System.Windows.Forms.ComboBox();
            this.txtBeden = new System.Windows.Forms.TextBox();
            this.txtMinFiyat = new System.Windows.Forms.TextBox();
            this.txtMaxFiyat = new System.Windows.Forms.TextBox();
            this.txtAramaMetni = new System.Windows.Forms.TextBox();
            this.btnUrunFiltrele = new System.Windows.Forms.Button();
            this.btnUrunTemizle = new System.Windows.Forms.Button();
            this.dgvDinamikUrun = new System.Windows.Forms.DataGridView();

            this.btnKategoriYenile = new System.Windows.Forms.Button();
            this.dgvKategori = new System.Windows.Forms.DataGridView();

            this.btnDonemYenile = new System.Windows.Forms.Button();
            this.dgvDonem = new System.Windows.Forms.DataGridView();

            this.btnMusteriYenile = new System.Windows.Forms.Button();
            this.dgvMusteri = new System.Windows.Forms.DataGridView();

            this.btnTedarikciYenile = new System.Windows.Forms.Button();
            this.dgvTedarikci = new System.Windows.Forms.DataGridView();

            this.grpFiltreTarih = new System.Windows.Forms.GroupBox();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.btnTarihGetir = new System.Windows.Forms.Button();
            this.dgvTarihSatis = new System.Windows.Forms.DataGridView();

            this.btnArsivYenile = new System.Windows.Forms.Button();
            this.dgvArsiv = new System.Windows.Forms.DataGridView();

            this.SuspendLayout();

            // Tab 1: Dinamik Ürün Filtreleme
            this.grpFiltreUrun.Location = new System.Drawing.Point(12, 12);
            this.grpFiltreUrun.Size = new System.Drawing.Size(1100, 126);
            this.grpFiltreUrun.Text = "Sadece Satışta Olan Ürünleri Filtrele (sp_DinamikUrunFiltrele)";

            this.cmbDonem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDonem.Items.AddRange(new object[] { "Tümü", "60'lar", "70'ler", "80'ler", "90'lar", "Y2K", "2010'lar", "Diğer" });
            this.cmbDonem.Location = new System.Drawing.Point(78, 28); this.cmbDonem.Size = new System.Drawing.Size(120, 24);

            this.txtBeden.Location = new System.Drawing.Point(272, 28); this.txtBeden.Size = new System.Drawing.Size(90, 23);

            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.Location = new System.Drawing.Point(446, 28); this.cmbKategori.Size = new System.Drawing.Size(180, 24);

            this.cmbKondisyon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKondisyon.Items.AddRange(new object[] { "Tümü", "Kusursuz (Deadstock)", "Çok İyi", "İyi", "Hafif Kusurlu" });
            this.cmbKondisyon.Location = new System.Drawing.Point(720, 28); this.cmbKondisyon.Size = new System.Drawing.Size(190, 24);

            this.txtMinFiyat.Location = new System.Drawing.Point(78, 68); this.txtMinFiyat.Size = new System.Drawing.Size(100, 23);
            this.txtMaxFiyat.Location = new System.Drawing.Point(272, 68); this.txtMaxFiyat.Size = new System.Drawing.Size(100, 23);
            this.txtAramaMetni.Location = new System.Drawing.Point(476, 68); this.txtAramaMetni.Size = new System.Drawing.Size(260, 23);

            this.btnUrunFiltrele.Location = new System.Drawing.Point(760, 64); this.btnUrunFiltrele.Size = new System.Drawing.Size(150, 34); this.btnUrunFiltrele.Text = "Ürünleri Filtrele";
            this.btnUrunFiltrele.Click += new System.EventHandler(this.btnUrunFiltrele_Click);
            this.btnUrunTemizle.Location = new System.Drawing.Point(926, 64); this.btnUrunTemizle.Size = new System.Drawing.Size(140, 34); this.btnUrunTemizle.Text = "Filtreyi Temizle";
            this.btnUrunTemizle.Click += new System.EventHandler(this.btnUrunTemizle_Click);

            this.grpFiltreUrun.Controls.AddRange(new System.Windows.Forms.Control[] {
                MakeLbl("Dönem:", 14, 31), cmbDonem,
                MakeLbl("Beden:", 214, 31), txtBeden,
                MakeLbl("Kategori:", 376, 31), cmbKategori,
                MakeLbl("Kondisyon:", 638, 31), cmbKondisyon,
                MakeLbl("Min TL:", 14, 71), txtMinFiyat,
                MakeLbl("Max TL:", 206, 71), txtMaxFiyat,
                MakeLbl("Arama Metni:", 386, 71), txtAramaMetni,
                btnUrunFiltrele, btnUrunTemizle
            });

            this.dgvDinamikUrun.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDinamikUrun.Location = new System.Drawing.Point(12, 148);
            this.dgvDinamikUrun.Size = new System.Drawing.Size(1100, 412);
            this.tabDinamikUrun.Controls.Add(this.grpFiltreUrun);
            this.tabDinamikUrun.Controls.Add(this.dgvDinamikUrun);

            // Tab 2: Kategori
            this.btnKategoriYenile.Location = new System.Drawing.Point(12, 14); this.btnKategoriYenile.Size = new System.Drawing.Size(180, 34); this.btnKategoriYenile.Text = "Raporu Yenile";
            this.btnKategoriYenile.Click += new System.EventHandler(this.btnKategoriYenile_Click);
            this.dgvKategori.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKategori.Location = new System.Drawing.Point(12, 58); this.dgvKategori.Size = new System.Drawing.Size(1100, 502);
            this.tabKategori.Controls.AddRange(new System.Windows.Forms.Control[] { btnKategoriYenile, dgvKategori });

            // Tab 3: Dönem
            this.btnDonemYenile.Location = new System.Drawing.Point(12, 14); this.btnDonemYenile.Size = new System.Drawing.Size(180, 34); this.btnDonemYenile.Text = "Raporu Yenile";
            this.btnDonemYenile.Click += new System.EventHandler(this.btnDonemYenile_Click);
            this.dgvDonem.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDonem.Location = new System.Drawing.Point(12, 58); this.dgvDonem.Size = new System.Drawing.Size(1100, 502);
            this.tabDonem.Controls.AddRange(new System.Windows.Forms.Control[] { btnDonemYenile, dgvDonem });

            // Tab 4: Müşteri Sadakat
            this.btnMusteriYenile.Location = new System.Drawing.Point(12, 14); this.btnMusteriYenile.Size = new System.Drawing.Size(180, 34); this.btnMusteriYenile.Text = "Raporu Yenile";
            this.btnMusteriYenile.Click += new System.EventHandler(this.btnMusteriYenile_Click);
            this.dgvMusteri.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMusteri.Location = new System.Drawing.Point(12, 58); this.dgvMusteri.Size = new System.Drawing.Size(1100, 502);
            this.tabMusteri.Controls.AddRange(new System.Windows.Forms.Control[] { btnMusteriYenile, dgvMusteri });

            // Tab 5: Tedarikçi Performans
            this.btnTedarikciYenile.Location = new System.Drawing.Point(12, 14); this.btnTedarikciYenile.Size = new System.Drawing.Size(180, 34); this.btnTedarikciYenile.Text = "Raporu Yenile";
            this.btnTedarikciYenile.Click += new System.EventHandler(this.btnTedarikciYenile_Click);
            this.dgvTedarikci.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTedarikci.Location = new System.Drawing.Point(12, 58); this.dgvTedarikci.Size = new System.Drawing.Size(1100, 502);
            this.tabTedarikci.Controls.AddRange(new System.Windows.Forms.Control[] { btnTedarikciYenile, dgvTedarikci });

            // Tab 6: Tarih Aralığı Satış
            this.grpFiltreTarih.Location = new System.Drawing.Point(12, 12); this.grpFiltreTarih.Size = new System.Drawing.Size(1100, 78);
            this.grpFiltreTarih.Text = "Tarih Aralığı Seçimi (sp_TarihAraligiSatisOzeti)";
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(140, 30); this.dtpBaslangic.Size = new System.Drawing.Size(140, 23);
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(390, 30); this.dtpBitis.Size = new System.Drawing.Size(140, 23);
            this.btnTarihGetir.Location = new System.Drawing.Point(560, 25); this.btnTarihGetir.Size = new System.Drawing.Size(180, 34); this.btnTarihGetir.Text = "Satış Özetini Getir";
            this.btnTarihGetir.Click += new System.EventHandler(this.btnTarihGetir_Click);
            this.grpFiltreTarih.Controls.AddRange(new System.Windows.Forms.Control[] {
                MakeLbl("Başlangıç Tarihi:", 16, 33), dtpBaslangic,
                MakeLbl("Bitiş Tarihi:", 300, 33), dtpBitis,
                btnTarihGetir
            });
            this.dgvTarihSatis.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTarihSatis.Location = new System.Drawing.Point(12, 100); this.dgvTarihSatis.Size = new System.Drawing.Size(1100, 460);
            this.tabTarih.Controls.AddRange(new System.Windows.Forms.Control[] { grpFiltreTarih, dgvTarihSatis });

            // Tab 7: Arşiv / Pasif Ürünler
            this.btnArsivYenile.Location = new System.Drawing.Point(12, 14); this.btnArsivYenile.Size = new System.Drawing.Size(180, 34); this.btnArsivYenile.Text = "Listeyi Yenile";
            this.btnArsivYenile.Click += new System.EventHandler(this.btnArsivYenile_Click);
            this.dgvArsiv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvArsiv.Location = new System.Drawing.Point(12, 58); this.dgvArsiv.Size = new System.Drawing.Size(1100, 502);
            this.tabArsiv.Controls.AddRange(new System.Windows.Forms.Control[] { btnArsivYenile, dgvArsiv });

            this.tabRaporlar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabRaporlar.Location = new System.Drawing.Point(16, 86);
            this.tabRaporlar.Size = new System.Drawing.Size(1132, 600);
            this.tabRaporlar.TabPages.AddRange(new System.Windows.Forms.TabPage[] {
                tabDinamikUrun, tabKategori, tabDonem, tabMusteri, tabTedarikci, tabTarih, tabArsiv
            });

            this.ClientSize = new System.Drawing.Size(1164, 704);
            this.Controls.Add(this.tabRaporlar);
            this.Name = "FrmRaporlar";
            this.Text = "Özel Raporlar & Yönetim Analizleri";
            this.ResumeLayout(false);
        }
    }
}
