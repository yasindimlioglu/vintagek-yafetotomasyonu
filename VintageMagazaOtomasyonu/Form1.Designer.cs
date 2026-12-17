namespace VintageMagazaOtomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar, pnlLogo, pnlLogoDivider, pnlSidebarFooter;
        private System.Windows.Forms.Label lblSidebarLogo, lblSidebarSub, lblDbStatus;
        private System.Windows.Forms.Button btnNavAnaSayfa, btnNavUrunler, btnNavTedarik, btnNavKategoriler, btnNavSiparisler, btnNavSatislar, btnNavMusteriler, btnNavRaporlar, btnNavLoglar;

        private System.Windows.Forms.Panel pnlMainHost, pnlTopHeader, pnlTopHeaderLine, pnlContent;
        private System.Windows.Forms.Label lblPageTitle, lblTopMeta;
        private System.Windows.Forms.Button btnYenile;

        private System.Windows.Forms.TableLayoutPanel tlpDashboard, tlpKpi, tlpMiddle, tlpBottom, tlpHizli;

        private System.Windows.Forms.Panel pnlKpi1, pnlKpi2, pnlKpi3, pnlKpi4;
        private System.Windows.Forms.Label lblKpi1Title, lblKpi1Value, lblKpi1Sub;
        private System.Windows.Forms.Label lblKpi2Title, lblKpi2Value, lblKpi2Sub;
        private System.Windows.Forms.Label lblKpi3Title, lblKpi3Value, lblKpi3Sub;
        private System.Windows.Forms.Label lblKpi4Title, lblKpi4Value, lblKpi4Sub;

        private System.Windows.Forms.Panel pnlCardSonSatislar, pnlHeaderSonSatislar, pnlCardGrafik, pnlHeaderGrafik;
        private System.Windows.Forms.Label lblHeaderSonSatislar, lblHeaderGrafik, lblSubGrafik;
        private System.Windows.Forms.Button btnTumunuGor;
        private System.Windows.Forms.DataGridView dgvSonSatislar;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSatislar;

        private System.Windows.Forms.Panel pnlCardHizli, pnlHeaderHizli, pnlCardStokOzeti, pnlHeaderStokOzeti;
        private System.Windows.Forms.Label lblHeaderHizli, lblHeaderStokOzeti, lblStokAltBilgi;
        private System.Windows.Forms.Button btnHizliUrun, btnHizliSatis, btnHizliMusteri, btnHizliRapor;
        private System.Windows.Forms.DataGridView dgvStokOzeti;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Button CreateMenuButton(string text)
        {
            return new System.Windows.Forms.Button
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 42,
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
            card.Margin = new System.Windows.Forms.Padding(8);
            card.Padding = new System.Windows.Forms.Padding(18, 14, 14, 12);

            lblTitle.AutoSize = true;
            lblTitle.Location = new System.Drawing.Point(20, 14);
            lblTitle.Text = titleText;

            lblValue.AutoSize = true;
            lblValue.Location = new System.Drawing.Point(18, 40);
            lblValue.Text = "—";

            lblSub.AutoSize = false;
            lblSub.Location = new System.Drawing.Point(20, 82);
            lblSub.Size = new System.Drawing.Size(220, 20);
            lblSub.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblSub.Text = "Yükleniyor...";

            card.Controls.Add(lblSub);
            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.pnlLogoDivider = new System.Windows.Forms.Panel();
            this.lblSidebarLogo = new System.Windows.Forms.Label();
            this.lblSidebarSub = new System.Windows.Forms.Label();
            this.pnlSidebarFooter = new System.Windows.Forms.Panel();
            this.lblDbStatus = new System.Windows.Forms.Label();

            this.btnNavAnaSayfa = CreateMenuButton("◈   Ana Sayfa");
            this.btnNavUrunler = CreateMenuButton("✦   Ürünler");
            this.btnNavTedarik = CreateMenuButton("✦   Stok / Tedarik");
            this.btnNavKategoriler = CreateMenuButton("✦   Kategoriler");
            this.btnNavSiparisler = CreateMenuButton("✦   Siparişler");
            this.btnNavSatislar = CreateMenuButton("✦   Satışlar");
            this.btnNavMusteriler = CreateMenuButton("✦   Müşteriler");
            this.btnNavRaporlar = CreateMenuButton("✦   Raporlar");
            this.btnNavLoglar = CreateMenuButton("✦   İşlem Logları");

            this.pnlMainHost = new System.Windows.Forms.Panel();
            this.pnlTopHeader = new System.Windows.Forms.Panel();
            this.pnlTopHeaderLine = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblTopMeta = new System.Windows.Forms.Label();
            this.btnYenile = new System.Windows.Forms.Button();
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
            this.lblSubGrafik = new System.Windows.Forms.Label();
            this.chartSatislar = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.pnlCardHizli = new System.Windows.Forms.Panel();
            this.pnlHeaderHizli = new System.Windows.Forms.Panel();
            this.lblHeaderHizli = new System.Windows.Forms.Label();
            this.tlpHizli = new System.Windows.Forms.TableLayoutPanel();
            this.btnHizliUrun = new System.Windows.Forms.Button();
            this.btnHizliSatis = new System.Windows.Forms.Button();
            this.btnHizliMusteri = new System.Windows.Forms.Button();
            this.btnHizliRapor = new System.Windows.Forms.Button();

            this.pnlCardStokOzeti = new System.Windows.Forms.Panel();
            this.pnlHeaderStokOzeti = new System.Windows.Forms.Panel();
            this.lblHeaderStokOzeti = new System.Windows.Forms.Label();
            this.lblStokAltBilgi = new System.Windows.Forms.Label();
            this.dgvStokOzeti = new System.Windows.Forms.DataGridView();

            this.pnlMainHost.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.tlpDashboard.SuspendLayout();
            this.tlpMiddle.SuspendLayout();
            this.pnlCardGrafik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonSatislar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokOzeti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSatislar)).BeginInit();
            this.SuspendLayout();

            // 1. SIDEBAR (220px, #1F1C19)
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Width = 220;
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(0);

            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Height = 82;
            this.lblSidebarLogo.AutoSize = true;
            this.lblSidebarLogo.Location = new System.Drawing.Point(20, 18);
            this.lblSidebarLogo.Text = "Vintage Butik";
            this.lblSidebarSub.AutoSize = true;
            this.lblSidebarSub.Location = new System.Drawing.Point(22, 46);
            this.lblSidebarSub.Text = "Kıyafet Otomasyonu";
            this.pnlLogoDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLogoDivider.Height = 1;
            this.pnlLogo.Controls.Add(this.lblSidebarLogo);
            this.pnlLogo.Controls.Add(this.lblSidebarSub);
            this.pnlLogo.Controls.Add(this.pnlLogoDivider);

            this.pnlSidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarFooter.Height = 44;
            this.pnlSidebarFooter.Padding = new System.Windows.Forms.Padding(16, 10, 12, 10);
            this.lblDbStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDbStatus.AutoEllipsis = true;
            this.lblDbStatus.Text = "Bağlanıyor...";
            this.lblDbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pnlSidebarFooter.Controls.Add(this.lblDbStatus);

            this.btnNavAnaSayfa.Click += new System.EventHandler(this.btnNavAnaSayfa_Click);
            this.btnNavUrunler.Click += new System.EventHandler(this.btnNavUrunler_Click);
            this.btnNavTedarik.Click += new System.EventHandler(this.btnNavTedarik_Click);
            this.btnNavKategoriler.Click += new System.EventHandler(this.btnNavKategoriler_Click);
            this.btnNavSiparisler.Click += new System.EventHandler(this.btnNavSiparisler_Click);
            this.btnNavSatislar.Click += new System.EventHandler(this.btnNavSatislar_Click);
            this.btnNavMusteriler.Click += new System.EventHandler(this.btnNavMusteriler_Click);
            this.btnNavRaporlar.Click += new System.EventHandler(this.btnNavRaporlar_Click);
            this.btnNavLoglar.Click += new System.EventHandler(this.btnNavLoglar_Click);

            this.pnlSidebar.Controls.Add(this.pnlSidebarFooter);
            this.pnlSidebar.Controls.Add(this.btnNavLoglar);
            this.pnlSidebar.Controls.Add(this.btnNavRaporlar);
            this.pnlSidebar.Controls.Add(this.btnNavMusteriler);
            this.pnlSidebar.Controls.Add(this.btnNavSatislar);
            this.pnlSidebar.Controls.Add(this.btnNavSiparisler);
            this.pnlSidebar.Controls.Add(this.btnNavKategoriler);
            this.pnlSidebar.Controls.Add(this.btnNavTedarik);
            this.pnlSidebar.Controls.Add(this.btnNavUrunler);
            this.pnlSidebar.Controls.Add(this.btnNavAnaSayfa);
            this.pnlSidebar.Controls.Add(this.pnlLogo);

            // 2. TOP SLIM HEADER STRIP (60px)
            this.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopHeader.Height = 60;
            this.pnlTopHeaderLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTopHeaderLine.Height = 1;

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Location = new System.Drawing.Point(24, 16);
            this.lblPageTitle.Text = "Genel Bakış";

            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.Location = new System.Drawing.Point(1072, 14);
            this.btnYenile.Size = new System.Drawing.Size(86, 32);
            this.btnYenile.Text = "↻ Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.lblTopMeta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTopMeta.AutoSize = false;
            this.lblTopMeta.Size = new System.Drawing.Size(340, 22);
            this.lblTopMeta.Location = new System.Drawing.Point(716, 19);
            this.lblTopMeta.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTopMeta.Text = "Vintage Kıyafet Otomasyonu";

            this.pnlTopHeader.Controls.Add(this.btnYenile);
            this.pnlTopHeader.Controls.Add(this.lblTopMeta);
            this.pnlTopHeader.Controls.Add(this.lblPageTitle);
            this.pnlTopHeader.Controls.Add(this.pnlTopHeaderLine);

            // 3. KPI CARDS
            BuildKpiCard(pnlKpi1, lblKpi1Title, lblKpi1Value, lblKpi1Sub, "TOPLAM ÜRÜN");
            BuildKpiCard(pnlKpi2, lblKpi2Title, lblKpi2Value, lblKpi2Sub, "BUGÜNKÜ SATIŞ");
            BuildKpiCard(pnlKpi3, lblKpi3Title, lblKpi3Value, lblKpi3Sub, "TOPLAM SATIŞ");
            BuildKpiCard(pnlKpi4, lblKpi4Title, lblKpi4Value, lblKpi4Sub, "MÜŞTERİ SAYISI");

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

            // 4. MIDDLE SECTION: SON SATISLAR + CHART
            this.pnlCardSonSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardSonSatislar.Margin = new System.Windows.Forms.Padding(8);
            this.pnlCardSonSatislar.Padding = new System.Windows.Forms.Padding(16, 12, 16, 14);
            this.pnlHeaderSonSatislar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderSonSatislar.Height = 36;
            this.lblHeaderSonSatislar.AutoSize = true;
            this.lblHeaderSonSatislar.Location = new System.Drawing.Point(0, 6);
            this.lblHeaderSonSatislar.Text = "Son Satışlar";
            this.btnTumunuGor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTumunuGor.Location = new System.Drawing.Point(490, 2);
            this.btnTumunuGor.Size = new System.Drawing.Size(110, 28);
            this.btnTumunuGor.Text = "Tümünü Gör →";
            this.btnTumunuGor.Click += new System.EventHandler(this.btnTumunuGor_Click);
            this.pnlHeaderSonSatislar.Controls.Add(this.btnTumunuGor);
            this.pnlHeaderSonSatislar.Controls.Add(this.lblHeaderSonSatislar);
            this.dgvSonSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardSonSatislar.Controls.Add(this.dgvSonSatislar);
            this.pnlCardSonSatislar.Controls.Add(this.pnlHeaderSonSatislar);

            this.pnlCardGrafik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardGrafik.Size = new System.Drawing.Size(440, 300);
            this.pnlCardGrafik.Margin = new System.Windows.Forms.Padding(8);
            this.pnlCardGrafik.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlHeaderGrafik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderGrafik.Height = 36;
            this.lblHeaderGrafik.AutoSize = true;
            this.lblHeaderGrafik.Location = new System.Drawing.Point(0, 6);
            this.lblHeaderGrafik.Text = "Satış Grafiği";
            this.lblSubGrafik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubGrafik.AutoSize = false;
            this.lblSubGrafik.Size = new System.Drawing.Size(160, 20);
            this.lblSubGrafik.Location = new System.Drawing.Point(240, 8);
            this.lblSubGrafik.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSubGrafik.Text = "Günlük Ciro (₺)";
            this.pnlHeaderGrafik.Controls.Add(this.lblSubGrafik);
            this.pnlHeaderGrafik.Controls.Add(this.lblHeaderGrafik);

            var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea("MainArea");
            var series = new System.Windows.Forms.DataVisualization.Charting.Series("GunlukCiro");
            this.chartSatislar.ChartAreas.Add(chartArea);
            this.chartSatislar.Series.Add(series);
            this.chartSatislar.Size = new System.Drawing.Size(400, 240);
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

            // 5. BOTTOM SECTION: HIZLI ISLEMLER + STOK/ARSIV OZETI
            this.pnlCardHizli.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardHizli.Margin = new System.Windows.Forms.Padding(8);
            this.pnlCardHizli.Padding = new System.Windows.Forms.Padding(16, 12, 16, 14);
            this.pnlHeaderHizli.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderHizli.Height = 34;
            this.lblHeaderHizli.AutoSize = true;
            this.lblHeaderHizli.Location = new System.Drawing.Point(0, 5);
            this.lblHeaderHizli.Text = "Hızlı İşlemler";
            this.pnlHeaderHizli.Controls.Add(this.lblHeaderHizli);

            this.tlpHizli.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHizli.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tlpHizli.ColumnCount = 2;
            this.tlpHizli.RowCount = 2;
            this.tlpHizli.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHizli.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHizli.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpHizli.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));

            this.btnHizliUrun.Dock = System.Windows.Forms.DockStyle.Fill; this.btnHizliUrun.Margin = new System.Windows.Forms.Padding(6);
            this.btnHizliUrun.Text = "＋   Yeni Ürün Ekle"; this.btnHizliUrun.Click += new System.EventHandler(this.btnHizliUrun_Click);

            this.btnHizliSatis.Dock = System.Windows.Forms.DockStyle.Fill; this.btnHizliSatis.Margin = new System.Windows.Forms.Padding(6);
            this.btnHizliSatis.Text = "₺   Satış Yap"; this.btnHizliSatis.Click += new System.EventHandler(this.btnHizliSatis_Click);

            this.btnHizliMusteri.Dock = System.Windows.Forms.DockStyle.Fill; this.btnHizliMusteri.Margin = new System.Windows.Forms.Padding(6);
            this.btnHizliMusteri.Text = "☺   Müşteri Ekle"; this.btnHizliMusteri.Click += new System.EventHandler(this.btnHizliMusteri_Click);

            this.btnHizliRapor.Dock = System.Windows.Forms.DockStyle.Fill; this.btnHizliRapor.Margin = new System.Windows.Forms.Padding(6);
            this.btnHizliRapor.Text = "▤   Raporları Gör"; this.btnHizliRapor.Click += new System.EventHandler(this.btnHizliRapor_Click);

            this.tlpHizli.Controls.Add(this.btnHizliUrun, 0, 0);
            this.tlpHizli.Controls.Add(this.btnHizliSatis, 1, 0);
            this.tlpHizli.Controls.Add(this.btnHizliMusteri, 0, 1);
            this.tlpHizli.Controls.Add(this.btnHizliRapor, 1, 1);

            this.pnlCardHizli.Controls.Add(this.tlpHizli);
            this.pnlCardHizli.Controls.Add(this.pnlHeaderHizli);

            this.pnlCardStokOzeti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardStokOzeti.Margin = new System.Windows.Forms.Padding(8);
            this.pnlCardStokOzeti.Padding = new System.Windows.Forms.Padding(16, 12, 16, 14);
            this.pnlHeaderStokOzeti.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderStokOzeti.Height = 34;
            this.lblHeaderStokOzeti.AutoSize = true;
            this.lblHeaderStokOzeti.Location = new System.Drawing.Point(0, 5);
            this.lblHeaderStokOzeti.Text = "Stok / Arşiv Özeti";
            this.lblStokAltBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStokAltBilgi.AutoSize = false;
            this.lblStokAltBilgi.Size = new System.Drawing.Size(220, 20);
            this.lblStokAltBilgi.Location = new System.Drawing.Point(340, 7);
            this.lblStokAltBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblStokAltBilgi.Text = "Yükleniyor...";
            this.pnlHeaderStokOzeti.Controls.Add(this.lblStokAltBilgi);
            this.pnlHeaderStokOzeti.Controls.Add(this.lblHeaderStokOzeti);

            this.dgvStokOzeti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardStokOzeti.Controls.Add(this.dgvStokOzeti);
            this.pnlCardStokOzeti.Controls.Add(this.pnlHeaderStokOzeti);

            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Controls.Add(this.pnlCardHizli, 0, 0);
            this.tlpBottom.Controls.Add(this.pnlCardStokOzeti, 1, 0);

            // 6. MAIN DASHBOARD + SINGLE PAGE PANEL HOST
            this.tlpDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDashboard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 14);
            this.tlpDashboard.ColumnCount = 1;
            this.tlpDashboard.RowCount = 3;
            this.tlpDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 128F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 53F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 47F));
            this.tlpDashboard.Controls.Add(this.tlpKpi, 0, 0);
            this.tlpDashboard.Controls.Add(this.tlpMiddle, 0, 1);
            this.tlpDashboard.Controls.Add(this.tlpBottom, 0, 2);

            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Controls.Add(this.tlpDashboard);

            this.pnlMainHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainHost.Controls.Add(this.pnlContent);
            this.pnlMainHost.Controls.Add(this.pnlTopHeader);

            this.ClientSize = new System.Drawing.Size(1400, 860);
            this.MinimumSize = new System.Drawing.Size(1220, 740);
            this.Controls.Add(this.pnlMainHost);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "Form1";
            this.Text = "Vintage Kıyafet Otomasyonu";

            this.pnlCardGrafik.ResumeLayout(false);
            this.tlpMiddle.ResumeLayout(false);
            this.tlpDashboard.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlMainHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonSatislar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokOzeti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSatislar)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
