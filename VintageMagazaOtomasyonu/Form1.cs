using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using VintageMagazaOtomasyonu.Data;
using VintageMagazaOtomasyonu.Forms;
using VintageMagazaOtomasyonu.Theme;

namespace VintageMagazaOtomasyonu
{
    public partial class Form1 : Form
    {
        private Button _activeMenuButton;
        private Form _currentEmbeddedForm;
        private string _activePageTitle = "Genel Bakış";
        private bool _isInitializing = true;

        public Form1()
        {
            InitializeComponent();
            ApplyScrapbookTheme();
            cmbGrafikDonem.SelectedIndex = 0; // "Bu Ay"
            _isInitializing = false;
            SetActiveMenuButton(btnNavAnaSayfa);
            UpdateClockText();
            tmrClock.Start();
            LoadDashboardData();
        }

        private void ApplyScrapbookTheme()
        {
            VintageTheme.EnableDoubleBuffer(this);
            VintageTheme.EnableDoubleBuffer(pnlBanner);
            VintageTheme.EnableDoubleBuffer(pnlSidebar);
            VintageTheme.EnableDoubleBuffer(pnlContent);
            VintageTheme.EnableDoubleBuffer(tlpDashboard);

            BackColor = VintageTheme.BgCanvas;
            ForeColor = VintageTheme.TextDark;
            Font = VintageTheme.BodyFont;

            // 1. Üst Tam Genişlik Banner (0xjpgx3a1ccc.jpg)
            pnlBanner.BackColor = VintageTheme.SidebarBg;
            pnlBanner.Paint += PnlBanner_Paint;
            VintageTheme.StyleButton(btnYenile, VintageButtonKind.SecondaryBrass);
            btnYenile.Font = new Font("Segoe UI Semibold", 8.5f);

            // 2. Sol Sabit Sidebar (~232px, koyu yıpranmış deri/denim dokusu)
            pnlSidebar.BackColor = VintageTheme.SidebarBg;
            pnlSidebar.Paint += PnlSidebar_Paint;
            pnlMenuHost.BackColor = Color.Transparent;

            // Üst Rozet (REFA86A000.jpg - VINTAGE Kıyafet Otomasyonu)
            VintageTheme.ApplyTornPaperCard(pnlSidebarBadge, drawTape: true, lighterWash: false);
            pnlSidebarBadge.BackColor = Color.Transparent;
            lblBadgeTop.Font = new Font("Georgia", 13.5f, FontStyle.Bold | FontStyle.Italic);
            lblBadgeTop.ForeColor = VintageTheme.Burgundy;
            lblBadgeTop.BackColor = Color.Transparent;
            lblBadgeBottom.Font = new Font("Georgia", 9f, FontStyle.Bold | FontStyle.Italic);
            lblBadgeBottom.ForeColor = VintageTheme.TextDark;
            lblBadgeBottom.BackColor = Color.Transparent;

            // Alt Etiket (Vintage Forever)
            VintageTheme.ApplyTornPaperCard(pnlVintageForever, drawTape: false, lighterWash: false);
            pnlVintageForever.BackColor = Color.Transparent;
            lblVintageForever.Font = new Font("Georgia", 10.5f, FontStyle.Bold | FontStyle.Italic);
            lblVintageForever.ForeColor = VintageTheme.Burgundy;
            lblVintageForever.BackColor = Color.Transparent;

            // Menü Butonları (#3D2C22, aktif #6E2C23)
            Button[] menuButtons =
            {
                btnNavAnaSayfa, btnNavUrunler, btnNavTedarik, btnNavKategoriler,
                btnNavSiparisler, btnNavSatislar, btnNavMusteriler, btnNavRaporlar, btnNavLoglar
            };
            foreach (Button btn in menuButtons)
            {
                VintageTheme.StyleButton(btn, VintageButtonKind.MenuEspresso);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(14, 0, 8, 0);
                btn.Paint += MenuButton_Paint;
            }

            // 3. Alt Durum Çubuğu (StatusStrip #231A13)
            statusStrip.BackColor = VintageTheme.StatusBg;
            statusStrip.ForeColor = VintageTheme.TextLight;
            statusStrip.Font = new Font("Segoe UI Semibold", 8.5f);
            tsLblBaglanti.ForeColor = ColorTranslator.FromHtml("#A8D0A0");
            tsLblKullanici.ForeColor = VintageTheme.TextLight;
            tsLblSaat.ForeColor = VintageTheme.GridSelectionBg;

            // 4. Ana İçerik ve Yırtık Kağıt KPI Kartları
            pnlContent.BackColor = VintageTheme.BgCanvas;
            tlpDashboard.BackColor = VintageTheme.BgCanvas;

            StyleKpiCard(pnlKpi1, lblKpi1Title, lblKpi1Value, lblKpi1Sub, VintageTheme.TextDark);
            StyleKpiCard(pnlKpi2, lblKpi2Title, lblKpi2Value, lblKpi2Sub, VintageTheme.Burgundy);
            StyleKpiCard(pnlKpi3, lblKpi3Title, lblKpi3Value, lblKpi3Sub, VintageTheme.Burgundy);
            StyleKpiCard(pnlKpi4, lblKpi4Title, lblKpi4Value, lblKpi4Sub, VintageTheme.TextDark);

            // 5. Orta & Alt Yırtık Kağıt Kartları
            StyleScrapbookSectionCard(pnlCardSonSatislar, lblHeaderSonSatislar, lighterWash: false);
            StyleScrapbookSectionCard(pnlCardGrafik, lblHeaderGrafik, lighterWash: true);
            StyleScrapbookSectionCard(pnlCardStokDurumu, lblHeaderStokDurumu, lighterWash: false);
            StyleScrapbookSectionCard(pnlCardHizli, lblHeaderHizli, lighterWash: false);

            pnlHeaderSonSatislar.BackColor = Color.Transparent;
            pnlHeaderGrafik.BackColor = Color.Transparent;
            pnlHeaderStokDurumu.BackColor = Color.Transparent;
            pnlHeaderHizli.BackColor = Color.Transparent;
            tlpStokItems.BackColor = Color.Transparent;
            tlpHizli.BackColor = Color.Transparent;

            lblStokSub.Font = new Font("Segoe UI Semibold", 8.5f);
            lblStokSub.ForeColor = VintageTheme.TextMuted;
            lblStokSub.BackColor = Color.Transparent;

            // Tümünü Gör -> link/buton
            btnTumunuGor.FlatStyle = FlatStyle.Flat;
            btnTumunuGor.FlatAppearance.BorderSize = 0;
            btnTumunuGor.BackColor = Color.Transparent;
            btnTumunuGor.ForeColor = VintageTheme.Burgundy;
            btnTumunuGor.Font = new Font("Segoe UI Semibold", 9f);
            btnTumunuGor.FlatAppearance.MouseOverBackColor = VintageTheme.GridSelectionBg;
            btnTumunuGor.Cursor = Cursors.Hand;

            // Grafik Dönem ComboBox
            cmbGrafikDonem.Font = new Font("Segoe UI Semibold", 8.5f);
            cmbGrafikDonem.BackColor = VintageTheme.CardLight;
            cmbGrafikDonem.ForeColor = VintageTheme.TextDark;

            // Son Satışlar DataGridView
            VintageTheme.StyleGrid(dgvSonSatislar, fillColumns: true);

            // Stok Durumu 4 Mini Yırtık Kağıt Ürün Etiketi
            StyleMiniProductCard(pnlStokItem0, picStok0, lblStokAd0, lblStokBilgi0);
            StyleMiniProductCard(pnlStokItem1, picStok1, lblStokAd1, lblStokBilgi1);
            StyleMiniProductCard(pnlStokItem2, picStok2, lblStokAd2, lblStokBilgi2);
            StyleMiniProductCard(pnlStokItem3, picStok3, lblStokAd3, lblStokBilgi3);

            // Hızlı İşlemler (Eskitme Kağıt Butonlar)
            VintageTheme.StyleScrapbookQuickButton(btnHizliYeniUrun);
            VintageTheme.StyleScrapbookQuickButton(btnHizliStokGuncelle);
            VintageTheme.StyleScrapbookQuickButton(btnHizliSatisYap);
            VintageTheme.StyleScrapbookQuickButton(btnHizliMusteriEkle);

            ConfigureSalesChartTheme();
        }

        private void PnlBanner_Paint(object sender, PaintEventArgs e)
        {
            var rect = pnlBanner.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            Image bannerImg = VintageTheme.LoadAssetImage("0xjpgx3a1ccc.jpg");
            if (bannerImg != null)
            {
                VintageTheme.DrawCoverImage(e.Graphics, bannerImg, rect);
                using (var overlay = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(125, 24, 15, 10),
                    Color.FromArgb(145, 31, 20, 14),
                    LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(overlay, rect);
                }
            }
            else
            {
                using (var b = new SolidBrush(VintageTheme.SidebarWood))
                {
                    e.Graphics.FillRectangle(b, rect);
                }
            }

            // İnce antik altın alt şerit
            using (var brassPen = new Pen(VintageTheme.AntiqueBrass, 2f))
            {
                e.Graphics.DrawLine(brassPen, 0, rect.Height - 1, rect.Width, rect.Height - 1);
            }

            // Ortalanmış Scrapbook Banner Başlığı + Aktif Sayfa Bilgisi
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            string mainTitle = "VINTAGE KIYAFET OTOMASYONU";
            string subLine = "•   " + _activePageTitle + "   •";

            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var shadowBrush = new SolidBrush(Color.FromArgb(170, 15, 9, 5)))
            using (var titleBrush = new SolidBrush(VintageTheme.TextLight))
            using (var subBrush = new SolidBrush(VintageTheme.GridSelectionBg))
            {
                var titleRect = new Rectangle(120, 8, rect.Width - 240, 44);
                var shadowRect = new Rectangle(titleRect.X + 2, titleRect.Y + 2, titleRect.Width, titleRect.Height);
                e.Graphics.DrawString(mainTitle, VintageTheme.BannerTitleFont, shadowBrush, shadowRect, sf);
                e.Graphics.DrawString(mainTitle, VintageTheme.BannerTitleFont, titleBrush, titleRect, sf);

                var subRect = new Rectangle(120, 50, rect.Width - 240, 26);
                e.Graphics.DrawString(subLine, VintageTheme.SubTitleFont, subBrush, subRect, sf);
            }
        }

        private void PnlSidebar_Paint(object sender, PaintEventArgs e)
        {
            var rect = pnlSidebar.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            Image tex = VintageTheme.LoadAssetImage("sidebar_leather_denim.jpg");
            if (tex != null)
            {
                VintageTheme.DrawCoverImage(e.Graphics, tex, rect);
                using (var darkWash = new SolidBrush(Color.FromArgb(85, 24, 18, 14)))
                {
                    e.Graphics.FillRectangle(darkWash, rect);
                }
            }
            else
            {
                using (var b = new SolidBrush(VintageTheme.SidebarBg))
                {
                    e.Graphics.FillRectangle(b, rect);
                }
            }

            using (var borderPen = new Pen(VintageTheme.AntiqueBrass, 2f))
            {
                e.Graphics.DrawLine(borderPen, rect.Width - 1, 0, rect.Width - 1, rect.Height);
            }
        }

        private void MenuButton_Paint(object sender, PaintEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null || btn != _activeMenuButton) return;

            using (var accent = new SolidBrush(VintageTheme.AntiqueBrass))
            {
                e.Graphics.FillRectangle(accent, 0, 3, 4, btn.Height - 6);
            }
        }

        private void StyleKpiCard(Panel card, Label title, Label value, Label sub, Color titleColor)
        {
            VintageTheme.ApplyTornPaperCard(card, drawTape: true, lighterWash: false);
            title.Font = new Font("Georgia", 10.5f, FontStyle.Bold | FontStyle.Italic);
            title.ForeColor = titleColor;
            title.BackColor = Color.Transparent;

            value.Font = VintageTheme.KpiValueFont;
            value.ForeColor = VintageTheme.TextDark;
            value.BackColor = Color.Transparent;

            sub.Font = new Font("Segoe UI Semibold", 8.5f);
            sub.ForeColor = VintageTheme.TextMuted;
            sub.BackColor = Color.Transparent;
            sub.AutoEllipsis = true;
        }

        private void StyleScrapbookSectionCard(Panel card, Label title, bool lighterWash)
        {
            VintageTheme.ApplyTornPaperCard(card, drawTape: false, lighterWash: lighterWash);
            title.Font = VintageTheme.SectionFont;
            title.ForeColor = VintageTheme.TextDark;
            title.BackColor = Color.Transparent;
        }

        private void StyleMiniProductCard(Panel card, PictureBox pic, Label lblName, Label lblStock)
        {
            VintageTheme.ApplyTornPaperCard(card, drawTape: true, lighterWash: true);
            card.Cursor = Cursors.Hand;

            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = VintageTheme.CardLight;
            pic.Cursor = Cursors.Hand;

            lblName.Font = new Font("Georgia", 8.5f, FontStyle.Bold);
            lblName.ForeColor = VintageTheme.TextDark;
            lblName.BackColor = Color.Transparent;
            lblName.AutoEllipsis = true;
            lblName.Cursor = Cursors.Hand;

            lblStock.Font = new Font("Segoe UI Semibold", 8.5f);
            lblStock.BackColor = VintageTheme.Burgundy;
            lblStock.ForeColor = VintageTheme.TextLight;
            lblStock.TextAlign = ContentAlignment.MiddleCenter;
            lblStock.Cursor = Cursors.Hand;
        }

        private void ConfigureSalesChartTheme()
        {
            chartSatislar.BackColor = VintageTheme.CardLight;
            chartSatislar.BorderlineDashStyle = ChartDashStyle.NotSet;
            chartSatislar.Legends.Clear();

            var area = chartSatislar.ChartAreas[0];
            area.BackColor = VintageTheme.CardLight;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = true;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(90, 196, 179, 155);
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            area.AxisX.LineColor = VintageTheme.BorderSubtle;
            area.AxisY.LineWidth = 0;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.LabelStyle.ForeColor = VintageTheme.TextDark;
            area.AxisY.LabelStyle.ForeColor = VintageTheme.TextMuted;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI Semibold", 8.5f);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8f);
            area.AxisY.LabelStyle.Format = "#,##0 ₺";
            area.AxisX.Interval = 1;

            var series = chartSatislar.Series[0];
            series.ChartType = SeriesChartType.Column;
            series.Color = VintageTheme.Terracotta;
            series.BorderColor = VintageTheme.Burgundy;
            series.BorderWidth = 1;
            series.IsValueShownAsLabel = true;
            series.LabelForeColor = VintageTheme.TextDark;
            series.Font = new Font("Segoe UI Semibold", 8.5f);
            series.LabelFormat = "#,##0 ₺";
            series["PointWidth"] = "0.48";
        }

        private void SetActiveMenuButton(Button selected)
        {
            if (_activeMenuButton != null)
            {
                _activeMenuButton.BackColor = VintageTheme.SidebarBtn;
                _activeMenuButton.Invalidate();
            }
            _activeMenuButton = selected;
            if (_activeMenuButton != null)
            {
                _activeMenuButton.BackColor = VintageTheme.Burgundy;
                _activeMenuButton.Invalidate();
            }
        }

        private void DisposeCurrentChild()
        {
            if (_currentEmbeddedForm != null)
            {
                pnlContent.Controls.Remove(_currentEmbeddedForm);
                _currentEmbeddedForm.Dispose();
                _currentEmbeddedForm = null;
            }
        }

        private void ShowDashboardHome()
        {
            DisposeCurrentChild();
            SetActiveMenuButton(btnNavAnaSayfa);
            _activePageTitle = "Genel Bakış";
            pnlBanner.Invalidate();
            tlpDashboard.Visible = true;
            tlpDashboard.BringToFront();
            LoadDashboardData();
        }

        private void OpenPageInPanel(Button navBtn, string pageTitle, Form child)
        {
            DisposeCurrentChild();
            SetActiveMenuButton(navBtn);
            _activePageTitle = pageTitle;
            pnlBanner.Invalidate();
            tlpDashboard.Visible = false;

            _currentEmbeddedForm = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            VintageTheme.PrepareForEmbeddedHost(child, pnlContent.ClientSize.Width, pnlContent.ClientSize.Height);

            pnlContent.Controls.Add(child);
            child.Show();
            child.BringToFront();
        }

        public void NavigateToLogs(string tableFilter)
        {
            OpenPageInPanel(btnNavLoglar, "İşlem Logları (Trigger Denetimi)", new FrmIslemLoglari(tableFilter));
        }

        private Image GetThumbnailForProduct(string categoryName, string productName, int slotIndex)
        {
            string[] orderedSet =
            {
                "urun_2_leather.jpg",
                "urun_1_denim.jpg",
                "urun_3_dress.jpg",
                "urun_4_bag.jpg"
            };
            return VintageTheme.LoadAssetImage(orderedSet[slotIndex % orderedSet.Length]);
        }

        private void LoadDashboardData()
        {
            string info;
            bool ok = SqlHelper.TestConnection(out info);
            tsLblBaglanti.Text = ok
                ? "● Bağlantı Durumu: Aktif (VintageMagazaDB)"
                : "○ Bağlantı Durumu: Hata";
            tsLblBaglanti.ForeColor = ok
                ? ColorTranslator.FromHtml("#A8D0A0")
                : ColorTranslator.FromHtml("#F29C8E");

            if (!ok) return;

            try
            {
                string donemSecim = string.IsNullOrWhiteSpace(cmbGrafikDonem.Text) ? "Bu Ay" : cmbGrafikDonem.Text;
                DataSet ds = SqlHelper.ExecuteDataSet(
                    "sp_DashboardVerileri",
                    SqlHelper.Param("@DonemFiltre", donemSecim));

                if (ds.Tables.Count >= 1 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow r = ds.Tables[0].Rows[0];
                    int satistaki = Convert.ToInt32(r["SatistakiUrunSayisi"]);
                    int toplamStok = Convert.ToInt32(r["ToplamStokAdedi"]);
                    decimal bugun = Convert.ToDecimal(r["BugunkuSatisCiro"]);
                    decimal genel = Convert.ToDecimal(r["GenelToplamCiro"]);
                    decimal buAy = Convert.ToDecimal(r["BuAyCiro"]);
                    int musteri = Convert.ToInt32(r["MusteriSayisi"]);
                    int arsiv = Convert.ToInt32(r["ArsivdekiUrunSayisi"]);

                    lblKpi1Value.Text = satistaki.ToString("N0");
                    lblKpi1Sub.Text = string.Format("Satışta • {0} stok", toplamStok);

                    lblKpi2Value.Text = string.Format("{0:N2} ₺", bugun);
                    lblKpi2Sub.Text = "Günlük mağaza cirosu";

                    lblKpi3Value.Text = string.Format("{0:N2} ₺", buAy);
                    lblKpi3Sub.Text = string.Format("Genel Toplam: {0:N2} ₺", genel);

                    lblKpi4Value.Text = musteri.ToString("N0");
                    lblKpi4Sub.Text = string.Format("Arşivde: {0} ürün", arsiv);

                    lblStokSub.Text = string.Format("Aktif: {0}  •  Arşivde: {1}", satistaki, arsiv);
                }

                if (ds.Tables.Count >= 2)
                {
                    dgvSonSatislar.DataSource = ds.Tables[1];
                    if (dgvSonSatislar.Columns.Contains("Tarih")) dgvSonSatislar.Columns["Tarih"].FillWeight = 82;
                    if (dgvSonSatislar.Columns.Contains("Ürün")) dgvSonSatislar.Columns["Ürün"].FillWeight = 215;
                    if (dgvSonSatislar.Columns.Contains("Adet")) dgvSonSatislar.Columns["Adet"].FillWeight = 46;
                    if (dgvSonSatislar.Columns.Contains("Tutar"))
                    {
                        dgvSonSatislar.Columns["Tutar"].FillWeight = 82;
                        dgvSonSatislar.Columns["Tutar"].DefaultCellStyle.Format = "N2";
                    }
                    if (dgvSonSatislar.Columns.Contains("Müşteri")) dgvSonSatislar.Columns["Müşteri"].FillWeight = 115;
                }

                if (ds.Tables.Count >= 3)
                {
                    var series = chartSatislar.Series[0];
                    series.Points.Clear();
                    decimal maxVal = 0;
                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        string label = Convert.ToString(row["Etiket"]);
                        decimal val = Convert.ToDecimal(row["GunlukCiro"]);
                        if (val > maxVal) maxVal = val;
                        series.Points.AddXY(label, val);
                    }

                    var area = chartSatislar.ChartAreas[0];
                    if (maxVal > 0)
                    {
                        double ceilTop = Math.Ceiling((double)(maxVal * 1.25m) / 500.0) * 500.0;
                        area.AxisY.Maximum = ceilTop;
                    }
                    else
                    {
                        area.AxisY.Maximum = double.NaN;
                    }
                }

                if (ds.Tables.Count >= 5)
                {
                    PopulateTopStockCards(ds.Tables[4]);
                }
            }
            catch (Exception ex)
            {
                tsLblBaglanti.Text = "○ Veri Hatası: " + ex.Message;
            }
        }

        private void PopulateTopStockCards(DataTable topProducts)
        {
            Panel[] cards = { pnlStokItem0, pnlStokItem1, pnlStokItem2, pnlStokItem3 };
            PictureBox[] pics = { picStok0, picStok1, picStok2, picStok3 };
            Label[] names = { lblStokAd0, lblStokAd1, lblStokAd2, lblStokAd3 };
            Label[] stocks = { lblStokBilgi0, lblStokBilgi1, lblStokBilgi2, lblStokBilgi3 };

            for (int i = 0; i < 4; i++)
            {
                if (i < topProducts.Rows.Count)
                {
                    DataRow r = topProducts.Rows[i];
                    string ad = Convert.ToString(r["UrunAdi"]);
                    string kat = Convert.ToString(r["KategoriAdi"]);
                    string donem = Convert.ToString(r["Donem"]);
                    int stok = Convert.ToInt32(r["StokAdedi"]);
                    decimal fiyat = Convert.ToDecimal(r["SatisFiyati"]);

                    cards[i].Visible = true;
                    pics[i].Image = GetThumbnailForProduct(kat, ad, i);
                    names[i].Text = string.Format("{0} ({1})", ad, donem);
                    stocks[i].Text = string.Format("Stok: {0}  •  {1:N0} ₺", stok, fiyat);
                }
                else
                {
                    cards[i].Visible = false;
                }
            }
        }

        private void UpdateClockText()
        {
            tsLblSaat.Text = DateTime.Now.ToString("dd.MM.yyyy   HH:mm:ss");
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            UpdateClockText();
        }

        private void cmbGrafikDonem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isInitializing && _currentEmbeddedForm == null)
            {
                LoadDashboardData();
            }
        }

        private void btnNavAnaSayfa_Click(object sender, EventArgs e)
        {
            ShowDashboardHome();
        }

        private void btnNavUrunler_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavUrunler, "Ürün Kataloğu", new FrmUrunler());
        }

        private void btnNavTedarik_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavTedarik, "Stok & Tedarikçiler", new FrmTedarikciler());
        }

        private void btnNavKategoriler_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavKategoriler, "Kategoriler", new FrmKategoriler());
        }

        private void btnNavSiparisler_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavSiparisler, "Sipariş Yönetimi", new FrmSiparisler());
        }

        private void btnNavSatislar_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavSatislar, "Satış İşlemleri", new FrmSatislar());
        }

        private void btnNavMusteriler_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavMusteriler, "Müşteriler", new FrmMusteriler());
        }

        private void btnNavRaporlar_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavRaporlar, "Raporlar & Özel Analizler", new FrmRaporlar());
        }

        private void btnNavLoglar_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavLoglar, "İşlem Logları (Trigger Denetimi)", new FrmIslemLoglari());
        }

        private void btnTumunuGor_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavSatislar, "Satış İşlemleri", new FrmSatislar());
        }

        private void StokCard_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavUrunler, "Ürün Kataloğu", new FrmUrunler());
        }

        private void btnHizliYeniUrun_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavUrunler, "Ürün Kataloğu", new FrmUrunler());
        }

        private void btnHizliStokGuncelle_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavUrunler, "Ürün Kataloğu (Stok Güncelle)", new FrmUrunler());
        }

        private void btnHizliSatisYap_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavSatislar, "Satış İşlemleri", new FrmSatislar());
        }

        private void btnHizliMusteriEkle_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavMusteriler, "Müşteriler", new FrmMusteriler());
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            if (_currentEmbeddedForm == null)
            {
                LoadDashboardData();
            }
            else if (_activeMenuButton != null)
            {
                _activeMenuButton.PerformClick();
            }
        }
    }
}
