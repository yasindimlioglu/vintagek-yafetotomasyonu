namespace VintageMagazaOtomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlBanner;
        private System.Windows.Forms.Button btnYenile;

        private System.Windows.Forms.Panel pnlSidebar, pnlSidebarBadge, pnlMenuHost, pnlVintageForever;
        private System.Windows.Forms.Label lblBadgeTop, lblBadgeBottom, lblVintageForever;
        private System.Windows.Forms.Button btnNavAnaSayfa, btnNavUrunler, btnNavTedarik, btnNavKategoriler, btnNavSiparisler, btnNavSatislar, btnNavMusteriler, btnNavRaporlar, btnNavLoglar;

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsLblBaglanti, tsLblKullanici, tsLblSpacer, tsLblSaat;
        private System.Windows.Forms.Timer tmrClock;

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.TableLayoutPanel tlpDashboard, tlpKpi, tlpMiddle, tlpBottom, tlpStokItems, tlpHizli;

        private System.Windows.Forms.Panel pnlKpi1, pnlKpi2, pnlKpi3, pnlKpi4;
        private System.Windows.Forms.Label lblKpi1Title, lblKpi1Value, lblKpi1Sub;
        private System.Windows.Forms.Label lblKpi2Title, lblKpi2Value, lblKpi2Sub;
        private System.Windows.Forms.Label lblKpi3Title, lblKpi3Value, lblKpi3Sub;
        private System.Windows.Forms.Label lblKpi4Title, lblKpi4Value, lblKpi4Sub;

        private System.Windows.Forms.Panel pnlCardSonSatislar, pnlHeaderSonSatislar, pnlCardGrafik, pnlHeaderGrafik;
        private System.Windows.Forms.Label lblHeaderSonSatislar, lblHeaderGrafik;
        private System.Windows.Forms.Button btnTumunuGor;
        private System.Windows.Forms.ComboBox cmbGrafikDonem;
        private System.Windows.Forms.DataGridView dgvSonSatislar;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSatislar;

        private System.Windows.Forms.Panel pnlCardStokDurumu, pnlHeaderStokDurumu, pnlCardHizli, pnlHeaderHizli;
        private System.Windows.Forms.Label lblHeaderStokDurumu, lblStokSub, lblHeaderHizli;
        private System.Windows.Forms.Panel pnlStokItem0, pnlStokItem1, pnlStokItem2, pnlStokItem3;
        private System.Windows.Forms.PictureBox picStok0, picStok1, picStok2, picStok3;
        private System.Windows.Forms.Label lblStokAd0, lblStokAd1, lblStokAd2, lblStokAd3;
        private System.Windows.Forms.Label lblStokBilgi0, lblStokBilgi1, lblStokBilgi2, lblStokBilgi3;
        private System.Windows.Forms.Button btnHizliYeniUrun, btnHizliStokGuncelle, btnHizliSatisYap, btnHizliMusteriEkle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Button CreateSidebarButton(string text, int yPos)
        {
            return new System.Windows.Forms.Button
            {
                Location = new System.Drawing.Point(14, yPos),
                Size = new System.Drawing.Size(202, 40),
                Text = text,
                UseVisualStyleBackColor = false
            };
        }

        private void BuildKpiCard(
            System.Windows.Forms.Panel card,
            System.Windows.Forms.Label lblTitle,
            System.Windows.Forms.Label lblValue,
            System.Windows.Forms.Label lblSub,
            string titleText)
        {
            card.Dock = System.Windows.Forms.DockStyle.Fill;
            card.Margin = new System.Windows.Forms.Padding(7, 5, 7, 5);
            card.Padding = new System.Windows.Forms.Padding(16, 16, 14, 10);

            lblTitle.AutoSize = true;
            lblTitle.Location = new System.Drawing.Point(16, 16);
            lblTitle.Text = titleText;

            lblValue.AutoSize = true;
            lblValue.Location = new System.Drawing.Point(14, 42);
            lblValue.Text = "—";

            lblSub.AutoSize = false;
            lblSub.Location = new System.Drawing.Point(16, 82);
            lblSub.Size = new System.Drawing.Size(220, 20);
            lblSub.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblSub.Text = "Yükleniyor...";

            card.Controls.Add(lblSub);
            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
        }

        private void BuildMiniStockCard(
            System.Windows.Forms.Panel card,
            System.Windows.Forms.PictureBox pic,
            System.Windows.Forms.Label lblName,
            System.Windows.Forms.Label lblStock)
        {
            card.Dock = System.Windows.Forms.DockStyle.Fill;
            card.Margin = new System.Windows.Forms.Padding(6, 6, 6, 4);
            card.Padding = new System.Windows.Forms.Padding(10, 14, 10, 10);

            lblStock.Dock = System.Windows.Forms.DockStyle.Bottom;
            lblStock.Height = 24;
            lblStock.Text = "Stok: —";

            lblName.Dock = System.Windows.Forms.DockStyle.Bottom;
            lblName.Height = 32;
            lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblName.Text = "Ürün";

            pic.Dock = System.Windows.Forms.DockStyle.Fill;

            card.Click += new System.EventHandler(this.StokCard_Click);
            pic.Click += new System.EventHandler(this.StokCard_Click);
            lblName.Click += new System.EventHandler(this.StokCard_Click);
            lblStock.Click += new System.EventHandler(this.StokCard_Click);

            card.Controls.Add(pic);
            card.Controls.Add(lblName);
            card.Controls.Add(lblStock);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlBanner = new System.Windows.Forms.Panel();
            this.btnYenile = new System.Windows.Forms.Button();

            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlSidebarBadge = new System.Windows.Forms.Panel();
            this.lblBadgeTop = new System.Windows.Forms.Label();
            this.lblBadgeBottom = new System.Windows.Forms.Label();
            this.pnlMenuHost = new System.Windows.Forms.Panel();
            this.pnlVintageForever = new System.Windows.Forms.Panel();
            this.lblVintageForever = new System.Windows.Forms.Label();

            this.btnNavAnaSayfa = CreateSidebarButton("  ⌂   Ana Sayfa", 8);
            this.btnNavUrunler = CreateSidebarButton("  ◫   Ürünler", 54);
            this.btnNavTedarik = CreateSidebarButton("  ⚑   Stok / Tedarik", 100);
            this.btnNavKategoriler = CreateSidebarButton("  ▤   Kategoriler", 146);
            this.btnNavSiparisler = CreateSidebarButton("  ✎   Siparişler", 192);
            this.btnNavSatislar = CreateSidebarButton("  ₺   Satışlar", 238);
            this.btnNavMusteriler = CreateSidebarButton("  ☺   Müşteriler", 284);
            this.btnNavRaporlar = CreateSidebarButton("  ◔   Raporlar", 330);
            this.btnNavLoglar = CreateSidebarButton("  ☰   İşlem Logları", 376);

            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.tsLblBaglanti = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsLblKullanici = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsLblSpacer = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsLblSaat = new System.Windows.Forms.ToolStripStatusLabel();
            this.tmrClock = new System.Windows.Forms.Timer(this.components);

            this.pnlContent = new System.Windows.Forms.Panel();
            this.tlpDashboard = new System.Windows.Forms.TableLayoutPanel();
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.tlpMiddle = new System.Windows.Forms.TableLayoutPanel();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();

            this.pnlKpi1 = new System.Windows.Forms.Panel(); this.lblKpi1Title = new System.Windows.Forms.Label(); this.lblKpi1Value = new System.Windows.Forms.Label(); this.lblKpi1Sub = new System.Windows.Forms.Label();
            this.pnlKpi2 = new System.Windows.Forms.Panel(); this.lblKpi2Title = new System.Windows.Forms.Label(); this.lblKpi2Value = new System.Windows.Forms.Label(); this.lblKpi2Sub = new System.Windows.Forms.Label();
            this.pnlKpi3 = new System.Windows.Forms.Panel(); this.lblKpi3Title = new System.Windows.Forms.Label(); this.lblKpi3Value = new System.Windows.Forms.Label(); this.lblKpi3Sub = new System.Windows.Forms.Label();
            this.pnlKpi4 = new System.Windows.Forms.Panel(); this.lblKpi4Title = new System.Windows.Forms.Label(); this.lblKpi4Value = new System.Windows.Forms.Label(); this.lblKpi4Sub = new System.Windows.Forms.Label();

            this.pnlCardSonSatislar = new System.Windows.Forms.Panel();
            this.pnlHeaderSonSatislar = new System.Windows.Forms.Panel();
            this.lblHeaderSonSatislar = new System.Windows.Forms.Label();
            this.btnTumunuGor = new System.Windows.Forms.Button();
            this.dgvSonSatislar = new System.Windows.Forms.DataGridView();

            this.pnlCardGrafik = new System.Windows.Forms.Panel();
            this.pnlHeaderGrafik = new System.Windows.Forms.Panel();
            this.lblHeaderGrafik = new System.Windows.Forms.Label();
            this.cmbGrafikDonem = new System.Windows.Forms.ComboBox();
            this.chartSatislar = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.pnlCardStokDurumu = new System.Windows.Forms.Panel();
            this.pnlHeaderStokDurumu = new System.Windows.Forms.Panel();
            this.lblHeaderStokDurumu = new System.Windows.Forms.Label();
            this.lblStokSub = new System.Windows.Forms.Label();
            this.tlpStokItems = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStokItem0 = new System.Windows.Forms.Panel(); this.picStok0 = new System.Windows.Forms.PictureBox(); this.lblStokAd0 = new System.Windows.Forms.Label(); this.lblStokBilgi0 = new System.Windows.Forms.Label();
            this.pnlStokItem1 = new System.Windows.Forms.Panel(); this.picStok1 = new System.Windows.Forms.PictureBox(); this.lblStokAd1 = new System.Windows.Forms.Label(); this.lblStokBilgi1 = new System.Windows.Forms.Label();
            this.pnlStokItem2 = new System.Windows.Forms.Panel(); this.picStok2 = new System.Windows.Forms.PictureBox(); this.lblStokAd2 = new System.Windows.Forms.Label(); this.lblStokBilgi2 = new System.Windows.Forms.Label();
            this.pnlStokItem3 = new System.Windows.Forms.Panel(); this.picStok3 = new System.Windows.Forms.PictureBox(); this.lblStokAd3 = new System.Windows.Forms.Label(); this.lblStokBilgi3 = new System.Windows.Forms.Label();

            this.pnlCardHizli = new System.Windows.Forms.Panel();
            this.pnlHeaderHizli = new System.Windows.Forms.Panel();
            this.lblHeaderHizli = new System.Windows.Forms.Label();
            this.tlpHizli = new System.Windows.Forms.TableLayoutPanel();
            this.btnHizliYeniUrun = new System.Windows.Forms.Button();
            this.btnHizliStokGuncelle = new System.Windows.Forms.Button();
            this.btnHizliSatisYap = new System.Windows.Forms.Button();
            this.btnHizliMusteriEkle = new System.Windows.Forms.Button();

            this.pnlContent.SuspendLayout();
            this.tlpDashboard.SuspendLayout();
            this.tlpMiddle.SuspendLayout();
            this.pnlCardGrafik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonSatislar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSatislar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStok0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStok1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStok2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStok3)).BeginInit();
            this.SuspendLayout();

            // 1. TOP FULL-WIDTH BANNER (0xjpgx3a1ccc.jpg)
            this.pnlBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBanner.Height = 84;
            this.pnlBanner.Padding = new System.Windows.Forms.Padding(16, 24, 18, 24);
            this.btnYenile.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnYenile.Width = 94;
            this.btnYenile.Text = "↻ Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            this.pnlBanner.Controls.Add(this.btnYenile);

            // 2. BOTTOM STATUSSTRIP (#231A13)
            this.statusStrip.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusStrip.SizingGrip = false;
            this.statusStrip.Padding = new System.Windows.Forms.Padding(12, 2, 14, 2);
            this.tsLblBaglanti.Text = "● Bağlantı Durumu: Kontrol ediliyor...";
            this.tsLblKullanici.Text = "   |   Kullanıcı: Admin";
            this.tsLblSpacer.Spring = true;
            this.tsLblSaat.Text = "00.00.0000 00:00:00";
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsLblBaglanti, this.tsLblKullanici, this.tsLblSpacer, this.tsLblSaat
            });
            this.tmrClock.Interval = 1000;
            this.tmrClock.Tick += new System.EventHandler(this.tmrClock_Tick);

            // 3. LEFT SIDEBAR (~232px)
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Width = 232;
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(0, 10, 2, 10);

            this.pnlSidebarBadge.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebarBadge.Height = 84;
            this.pnlSidebarBadge.Padding = new System.Windows.Forms.Padding(12, 14, 12, 8);
            this.lblBadgeTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBadgeTop.Height = 30;
            this.lblBadgeTop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBadgeTop.Text = "VINTAGE";
            this.lblBadgeBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBadgeBottom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBadgeBottom.Text = "Kıyafet Otomasyonu";
            this.pnlSidebarBadge.Controls.Add(this.lblBadgeBottom);
            this.pnlSidebarBadge.Controls.Add(this.lblBadgeTop);

            this.pnlVintageForever.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlVintageForever.Height = 48;
            this.pnlVintageForever.Padding = new System.Windows.Forms.Padding(8);
            this.lblVintageForever.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVintageForever.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblVintageForever.Text = "✦ Vintage Forever ✦";
            this.pnlVintageForever.Controls.Add(this.lblVintageForever);

            this.btnNavAnaSayfa.Click += new System.EventHandler(this.btnNavAnaSayfa_Click);
            this.btnNavUrunler.Click += new System.EventHandler(this.btnNavUrunler_Click);
            this.btnNavTedarik.Click += new System.EventHandler(this.btnNavTedarik_Click);
            this.btnNavKategoriler.Click += new System.EventHandler(this.btnNavKategoriler_Click);
            this.btnNavSiparisler.Click += new System.EventHandler(this.btnNavSiparisler_Click);
            this.btnNavSatislar.Click += new System.EventHandler(this.btnNavSatislar_Click);
            this.btnNavMusteriler.Click += new System.EventHandler(this.btnNavMusteriler_Click);
            this.btnNavRaporlar.Click += new System.EventHandler(this.btnNavRaporlar_Click);
            this.btnNavLoglar.Click += new System.EventHandler(this.btnNavLoglar_Click);

            this.pnlMenuHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMenuHost.AutoScroll = true;
            this.pnlMenuHost.Controls.AddRange(new System.Windows.Forms.Control[] {
                btnNavAnaSayfa, btnNavUrunler, btnNavTedarik, btnNavKategoriler,
                btnNavSiparisler, btnNavSatislar, btnNavMusteriler, btnNavRaporlar, btnNavLoglar
            });

            this.pnlSidebar.Controls.Add(this.pnlMenuHost);
            this.pnlSidebar.Controls.Add(this.pnlVintageForever);
            this.pnlSidebar.Controls.Add(this.pnlSidebarBadge);

            // 4. KPI CARDS
            BuildKpiCard(pnlKpi1, lblKpi1Title, lblKpi1Value, lblKpi1Sub, "Toplam Ürün");
            BuildKpiCard(pnlKpi2, lblKpi2Title, lblKpi2Value, lblKpi2Sub, "Bugünkü Satış");
            BuildKpiCard(pnlKpi3, lblKpi3Title, lblKpi3Value, lblKpi3Sub, "Aylık Satış");
            BuildKpiCard(pnlKpi4, lblKpi4Title, lblKpi4Value, lblKpi4Sub, "Müşteri Sayısı");

            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpKpi.ColumnCount = 4;
            this.tlpKpi.RowCount = 1;
            for (int i = 0; i < 4; i++)
                this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.Controls.Add(this.pnlKpi1, 0, 0);
            this.tlpKpi.Controls.Add(this.pnlKpi2, 1, 0);
            this.tlpKpi.Controls.Add(this.pnlKpi3, 2, 0);
            this.tlpKpi.Controls.Add(this.pnlKpi4, 3, 0);

            // 5. MIDDLE: SON SATISLAR + SATIS GRAFIGI
            this.pnlCardSonSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardSonSatislar.Margin = new System.Windows.Forms.Padding(7);
            this.pnlCardSonSatislar.Padding = new System.Windows.Forms.Padding(16, 12, 18, 16);

            this.pnlHeaderSonSatislar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderSonSatislar.Height = 36;
            this.pnlHeaderSonSatislar.Padding = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.lblHeaderSonSatislar.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblHeaderSonSatislar.AutoSize = true;
            this.lblHeaderSonSatislar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeaderSonSatislar.Text = "Son Satışlar";
            this.btnTumunuGor.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnTumunuGor.Width = 116;
            this.btnTumunuGor.Text = "Tümünü Gör →";
            this.btnTumunuGor.Click += new System.EventHandler(this.btnTumunuGor_Click);
            this.pnlHeaderSonSatislar.Controls.Add(this.btnTumunuGor);
            this.pnlHeaderSonSatislar.Controls.Add(this.lblHeaderSonSatislar);

            this.dgvSonSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardSonSatislar.Controls.Add(this.dgvSonSatislar);
            this.pnlCardSonSatislar.Controls.Add(this.pnlHeaderSonSatislar);

            this.pnlCardGrafik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardGrafik.Size = new System.Drawing.Size(440, 290);
            this.pnlCardGrafik.Margin = new System.Windows.Forms.Padding(7);
            this.pnlCardGrafik.Padding = new System.Windows.Forms.Padding(16, 12, 18, 16);

            this.pnlHeaderGrafik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderGrafik.Height = 36;
            this.pnlHeaderGrafik.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblHeaderGrafik.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblHeaderGrafik.AutoSize = true;
            this.lblHeaderGrafik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeaderGrafik.Text = "Satış Grafiği";
            this.cmbGrafikDonem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGrafikDonem.Items.AddRange(new object[] { "Bu Ay", "Son 3 Ay", "Tüm Zamanlar" });
            this.cmbGrafikDonem.Dock = System.Windows.Forms.DockStyle.Right;
            this.cmbGrafikDonem.Width = 128;
            this.cmbGrafikDonem.SelectedIndexChanged += new System.EventHandler(this.cmbGrafikDonem_SelectedIndexChanged);
            this.pnlHeaderGrafik.Controls.Add(this.cmbGrafikDonem);
            this.pnlHeaderGrafik.Controls.Add(this.lblHeaderGrafik);

            var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea("MainArea");
            var series = new System.Windows.Forms.DataVisualization.Charting.Series("GunlukCiro");
            this.chartSatislar.ChartAreas.Add(chartArea);
            this.chartSatislar.Series.Add(series);
            this.chartSatislar.Size = new System.Drawing.Size(400, 220);
            this.chartSatislar.MinimumSize = new System.Drawing.Size(50, 50);
            this.chartSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardGrafik.Controls.Add(this.chartSatislar);
            this.pnlCardGrafik.Controls.Add(this.pnlHeaderGrafik);

            this.tlpMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMiddle.ColumnCount = 2;
            this.tlpMiddle.RowCount = 1;
            this.tlpMiddle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpMiddle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpMiddle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMiddle.Controls.Add(this.pnlCardSonSatislar, 0, 0);
            this.tlpMiddle.Controls.Add(this.pnlCardGrafik, 1, 0);

            // 6. BOTTOM: STOK DURUMU (4 RESIMLI URUN ETIKETI) + HIZLI ISLEMLER
            this.pnlCardStokDurumu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardStokDurumu.Margin = new System.Windows.Forms.Padding(7);
            this.pnlCardStokDurumu.Padding = new System.Windows.Forms.Padding(16, 12, 18, 16);

            this.pnlHeaderStokDurumu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderStokDurumu.Height = 32;
            this.lblHeaderStokDurumu.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblHeaderStokDurumu.AutoSize = true;
            this.lblHeaderStokDurumu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeaderStokDurumu.Text = "Stok Durumu";
            this.lblStokSub.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblStokSub.Width = 220;
            this.lblStokSub.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblStokSub.Text = "Öne çıkan vintage ürünler";
            this.pnlHeaderStokDurumu.Controls.Add(this.lblStokSub);
            this.pnlHeaderStokDurumu.Controls.Add(this.lblHeaderStokDurumu);

            BuildMiniStockCard(pnlStokItem0, picStok0, lblStokAd0, lblStokBilgi0);
            BuildMiniStockCard(pnlStokItem1, picStok1, lblStokAd1, lblStokBilgi1);
            BuildMiniStockCard(pnlStokItem2, picStok2, lblStokAd2, lblStokBilgi2);
            BuildMiniStockCard(pnlStokItem3, picStok3, lblStokAd3, lblStokBilgi3);

            this.tlpStokItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStokItems.ColumnCount = 4;
            this.tlpStokItems.RowCount = 1;
            for (int i = 0; i < 4; i++)
                this.tlpStokItems.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStokItems.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStokItems.Controls.Add(this.pnlStokItem0, 0, 0);
            this.tlpStokItems.Controls.Add(this.pnlStokItem1, 1, 0);
            this.tlpStokItems.Controls.Add(this.pnlStokItem2, 2, 0);
            this.tlpStokItems.Controls.Add(this.pnlStokItem3, 3, 0);

            this.pnlCardStokDurumu.Controls.Add(this.tlpStokItems);
            this.pnlCardStokDurumu.Controls.Add(this.pnlHeaderStokDurumu);

            this.pnlCardHizli.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardHizli.Margin = new System.Windows.Forms.Padding(7);
            this.pnlCardHizli.Padding = new System.Windows.Forms.Padding(16, 12, 18, 16);

            this.pnlHeaderHizli.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderHizli.Height = 32;
            this.lblHeaderHizli.AutoSize = true;
            this.lblHeaderHizli.Location = new System.Drawing.Point(0, 4);
            this.lblHeaderHizli.Text = "Hızlı İşlemler";
            this.pnlHeaderHizli.Controls.Add(this.lblHeaderHizli);

            this.tlpHizli.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHizli.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.tlpHizli.ColumnCount = 2;
            this.tlpHizli.RowCount = 2;
            this.tlpHizli.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHizli.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHizli.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHizli.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));

            this.btnHizliYeniUrun.Dock = System.Windows.Forms.DockStyle.Fill; this.btnHizliYeniUrun.Margin = new System.Windows.Forms.Padding(6);
            this.btnHizliYeniUrun.Text = "＋  Yeni Ürün Ekle"; this.btnHizliYeniUrun.Click += new System.EventHandler(this.btnHizliYeniUrun_Click);

            this.btnHizliStokGuncelle.Dock = System.Windows.Forms.DockStyle.Fill; this.btnHizliStokGuncelle.Margin = new System.Windows.Forms.Padding(6);
            this.btnHizliStokGuncelle.Text = "↻  Stok Güncelle"; this.btnHizliStokGuncelle.Click += new System.EventHandler(this.btnHizliStokGuncelle_Click);

            this.btnHizliSatisYap.Dock = System.Windows.Forms.DockStyle.Fill; this.btnHizliSatisYap.Margin = new System.Windows.Forms.Padding(6);
            this.btnHizliSatisYap.Text = "₺  Satış Yap"; this.btnHizliSatisYap.Click += new System.EventHandler(this.btnHizliSatisYap_Click);

            this.btnHizliMusteriEkle.Dock = System.Windows.Forms.DockStyle.Fill; this.btnHizliMusteriEkle.Margin = new System.Windows.Forms.Padding(6);
            this.btnHizliMusteriEkle.Text = "☺  Müşteri Ekle"; this.btnHizliMusteriEkle.Click += new System.EventHandler(this.btnHizliMusteriEkle_Click);

            this.tlpHizli.Controls.Add(this.btnHizliYeniUrun, 0, 0);
            this.tlpHizli.Controls.Add(this.btnHizliStokGuncelle, 1, 0);
            this.tlpHizli.Controls.Add(this.btnHizliSatisYap, 0, 1);
            this.tlpHizli.Controls.Add(this.btnHizliMusteriEkle, 1, 1);

            this.pnlCardHizli.Controls.Add(this.tlpHizli);
            this.pnlCardHizli.Controls.Add(this.pnlHeaderHizli);

            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Controls.Add(this.pnlCardStokDurumu, 0, 0);
            this.tlpBottom.Controls.Add(this.pnlCardHizli, 1, 0);

            // 7. MAIN DASHBOARD & CONTENT PANEL
            this.tlpDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDashboard.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.tlpDashboard.ColumnCount = 1;
            this.tlpDashboard.RowCount = 3;
            this.tlpDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 122F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 51F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 49F));
            this.tlpDashboard.Controls.Add(this.tlpKpi, 0, 0);
            this.tlpDashboard.Controls.Add(this.tlpMiddle, 0, 1);
            this.tlpDashboard.Controls.Add(this.tlpBottom, 0, 2);

            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Controls.Add(this.tlpDashboard);

            // Dock sırası: Fill -> Left -> Bottom -> Top (Banner tam üst genişlik, StatusStrip tam alt genişlik)
            this.ClientSize = new System.Drawing.Size(1400, 860);
            this.MinimumSize = new System.Drawing.Size(1220, 760);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pnlBanner);
            this.Name = "Form1";
            this.Text = "Vintage Kıyafet Otomasyonu";

            this.pnlCardGrafik.ResumeLayout(false);
            this.tlpMiddle.ResumeLayout(false);
            this.tlpDashboard.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonSatislar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSatislar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStok0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStok1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStok2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picStok3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
