using System;
using System.Data;
using System.Drawing;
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

        public Form1()
        {
            InitializeComponent();
            ApplyEditorialTheme();
            SetActiveMenuButton(btnNavAnaSayfa);
            LoadDashboardData();
        }

        private void ApplyEditorialTheme()
        {
            VintageTheme.EnableDoubleBuffer(this);
            VintageTheme.EnableDoubleBuffer(pnlContent);
            VintageTheme.EnableDoubleBuffer(tlpDashboard);

            BackColor = VintageTheme.BgCanvas;
            ForeColor = VintageTheme.TextDark;
            Font = VintageTheme.BodyFont;

            // Sol Sabit Menü (#1F1C19)
            pnlSidebar.BackColor = VintageTheme.SidebarBg;
            pnlLogo.BackColor = VintageTheme.SidebarBg;
            pnlLogoDivider.BackColor = Color.FromArgb(52, 46, 40);
            lblSidebarLogo.Font = VintageTheme.LogoFont;
            lblSidebarLogo.ForeColor = VintageTheme.TextLight;
            lblSidebarSub.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            lblSidebarSub.ForeColor = ColorTranslator.FromHtml("#A69D93");

            Button[] menuButtons =
            {
                btnNavAnaSayfa, btnNavUrunler, btnNavTedarik, btnNavKategoriler,
                btnNavSiparisler, btnNavSatislar, btnNavMusteriler, btnNavRaporlar, btnNavLoglar
            };
            foreach (Button btn in menuButtons)
            {
                VintageTheme.StyleButton(btn, VintageButtonKind.MenuEspresso);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(22, 0, 12, 0);
            }

            pnlSidebarFooter.BackColor = VintageTheme.SidebarBg;
            lblDbStatus.Font = new Font("Segoe UI", 8f, FontStyle.Regular);
            lblDbStatus.ForeColor = ColorTranslator.FromHtml("#9E958C");

            // Üst Sade Başlık Şeridi (#FFFFFF + 1px #E2DCD0 alt çizgi)
            pnlTopHeader.BackColor = VintageTheme.CardBg;
            pnlTopHeaderLine.BackColor = VintageTheme.BorderSubtle;
            lblPageTitle.Font = new Font("Georgia", 15f, FontStyle.Bold);
            lblPageTitle.ForeColor = VintageTheme.TextDark;
            lblTopMeta.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            lblTopMeta.ForeColor = VintageTheme.TextMuted;
            lblTopMeta.Text = "Vintage Kıyafet Otomasyonu  •  " + DateTime.Now.ToString("dd MMMM yyyy");

            VintageTheme.StyleButton(btnYenile, VintageButtonKind.SecondaryBrass);
            btnYenile.Font = new Font("Segoe UI Semibold", 8.5f);

            // Ana İçerik Alanı (#F7F4EE)
            pnlMainHost.BackColor = VintageTheme.BgCanvas;
            pnlContent.BackColor = VintageTheme.BgCanvas;
            tlpDashboard.BackColor = VintageTheme.BgCanvas;

            // 4 Yuvarlatılmış KPI Kartı (10px radius, sol dikey şerit)
            StyleKpiCard(pnlKpi1, lblKpi1Title, lblKpi1Value, lblKpi1Sub, VintageTheme.Sage);
            StyleKpiCard(pnlKpi2, lblKpi2Title, lblKpi2Value, lblKpi2Sub, VintageTheme.Terracotta);
            StyleKpiCard(pnlKpi3, lblKpi3Title, lblKpi3Value, lblKpi3Sub, VintageTheme.Terracotta);
            StyleKpiCard(pnlKpi4, lblKpi4Title, lblKpi4Value, lblKpi4Sub, VintageTheme.Sage);

            // Orta & Alt Yuvarlatılmış Kartlar (#FFFFFF, 10px radius, #E2DCD0 ince çerçeve)
            StyleEditorialCard(pnlCardSonSatislar, lblHeaderSonSatislar, null);
            StyleEditorialCard(pnlCardGrafik, lblHeaderGrafik, lblSubGrafik);
            StyleEditorialCard(pnlCardHizli, lblHeaderHizli, null);
            StyleEditorialCard(pnlCardStokOzeti, lblHeaderStokOzeti, lblStokAltBilgi);

            // Tümünü Gör (Modern terracotta flat link butonu)
            btnTumunuGor.FlatStyle = FlatStyle.Flat;
            btnTumunuGor.FlatAppearance.BorderSize = 0;
            btnTumunuGor.BackColor = VintageTheme.CardBg;
            btnTumunuGor.ForeColor = VintageTheme.Terracotta;
            btnTumunuGor.Font = new Font("Segoe UI Semibold", 9f);
            btnTumunuGor.FlatAppearance.MouseOverBackColor = VintageTheme.GridSelectionBg;
            btnTumunuGor.Cursor = Cursors.Hand;

            // Tablolar (Mavi seçim hatası düzeltilmiş, yatay ince çizgili)
            VintageTheme.StyleGrid(dgvSonSatislar, fillColumns: true);
            VintageTheme.StyleGrid(dgvStokOzeti, fillColumns: true);

            // Hızlı İşlem Butonları (Yuvarlatılmış, ferah, hover efektli)
            Button[] quickButtons = { btnHizliUrun, btnHizliSatis, btnHizliMusteri, btnHizliRapor };
            foreach (Button qBtn in quickButtons)
            {
                qBtn.FlatStyle = FlatStyle.Flat;
                qBtn.BackColor = VintageTheme.BgCanvas;
                qBtn.ForeColor = VintageTheme.TextDark;
                qBtn.Font = new Font("Segoe UI Semibold", 10f);
                qBtn.FlatAppearance.BorderSize = 1;
                qBtn.FlatAppearance.BorderColor = VintageTheme.BorderSubtle;
                qBtn.FlatAppearance.MouseOverBackColor = VintageTheme.GridSelectionBg;
                qBtn.Cursor = Cursors.Hand;
                qBtn.AutoEllipsis = true;
            }

            ConfigureSalesChartTheme();
        }

        private void StyleKpiCard(Panel card, Label title, Label value, Label sub, Color stripeColor)
        {
            VintageTheme.ApplyRoundedCard(card, radius: 10, leftStripeColor: stripeColor);
            title.Font = new Font("Segoe UI Semibold", 8.5f);
            title.ForeColor = VintageTheme.TextMuted;
            title.BackColor = VintageTheme.CardBg;

            value.Font = VintageTheme.KpiValueFont;
            value.ForeColor = VintageTheme.TextDark;
            value.BackColor = VintageTheme.CardBg;

            sub.Font = new Font("Segoe UI", 8.5f);
            sub.ForeColor = VintageTheme.TextMuted;
            sub.BackColor = VintageTheme.CardBg;
            sub.AutoEllipsis = true;
        }

        private void StyleEditorialCard(Panel card, Label title, Label subtitle)
        {
            VintageTheme.ApplyRoundedCard(card, radius: 10);
            title.Font = new Font("Georgia", 11.5f, FontStyle.Bold);
            title.ForeColor = VintageTheme.TextDark;
            title.BackColor = VintageTheme.CardBg;

            if (subtitle != null)
            {
                subtitle.Font = new Font("Segoe UI", 8.5f);
                subtitle.ForeColor = VintageTheme.TextMuted;
                subtitle.BackColor = VintageTheme.CardBg;
                subtitle.AutoEllipsis = true;
            }
        }

        private void ConfigureSalesChartTheme()
        {
            chartSatislar.BackColor = VintageTheme.CardBg;
            chartSatislar.BorderlineDashStyle = ChartDashStyle.NotSet;
            chartSatislar.Legends.Clear();

            var area = chartSatislar.ChartAreas[0];
            area.BackColor = VintageTheme.CardBg;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = true;
            area.AxisY.MajorGrid.LineColor = VintageTheme.GridHeaderBg;
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            area.AxisX.LineColor = VintageTheme.BorderSubtle;
            area.AxisY.LineWidth = 0;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.LabelStyle.ForeColor = VintageTheme.TextMuted;
            area.AxisY.LabelStyle.ForeColor = VintageTheme.TextMuted;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI Semibold", 8.5f);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8f);
            area.AxisY.LabelStyle.Format = "#,##0 ₺";
            area.AxisX.Interval = 1;

            var series = chartSatislar.Series[0];
            series.ChartType = SeriesChartType.Column;
            series.Color = VintageTheme.Terracotta;
            series.BorderWidth = 0;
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
                _activeMenuButton.BackColor = VintageTheme.SidebarBg;
                _activeMenuButton.ForeColor = ColorTranslator.FromHtml("#DDD5C7");
            }
            _activeMenuButton = selected;
            if (_activeMenuButton != null)
            {
                _activeMenuButton.BackColor = VintageTheme.Terracotta;
                _activeMenuButton.ForeColor = VintageTheme.TextLight;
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
            lblPageTitle.Text = "Genel Bakış";
            tlpDashboard.Visible = true;
            tlpDashboard.BringToFront();
            LoadDashboardData();
        }

        private void OpenPageInPanel(Button navBtn, string pageTitle, Form child)
        {
            DisposeCurrentChild();
            SetActiveMenuButton(navBtn);
            lblPageTitle.Text = pageTitle;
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

        private void LoadDashboardData()
        {
            string info;
            bool ok = SqlHelper.TestConnection(out info);
            lblDbStatus.Text = ok
                ? "● VintageMagazaDB Bağlı (localhost)"
                : "○ Bağlantı Hatası";
            lblDbStatus.ForeColor = ok
                ? ColorTranslator.FromHtml("#9EB8A3")
                : ColorTranslator.FromHtml("#E09383");

            if (!ok) return;

            try
            {
                DataSet ds = SqlHelper.ExecuteDataSet("sp_DashboardVerileri");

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
                    lblKpi1Sub.Text = string.Format("Satışta • {0} adet stok", toplamStok);

                    lblKpi2Value.Text = string.Format("{0:N2} ₺", bugun);
                    lblKpi2Sub.Text = "Günlük mağaza cirosu";

                    lblKpi3Value.Text = string.Format("{0:N2} ₺", genel);
                    lblKpi3Sub.Text = string.Format("Bu ay: {0:N2} ₺", buAy);

                    lblKpi4Value.Text = musteri.ToString("N0");
                    lblKpi4Sub.Text = string.Format("Arşivde: {0} ürün", arsiv);

                    lblStokAltBilgi.Text = string.Format("{0} aktif • {1} arşivde", satistaki, arsiv);
                }

                if (ds.Tables.Count >= 2)
                {
                    dgvSonSatislar.DataSource = ds.Tables[1];
                    if (dgvSonSatislar.Columns.Contains("Tutar"))
                        dgvSonSatislar.Columns["Tutar"].DefaultCellStyle.Format = "N2";
                }

                if (ds.Tables.Count >= 3)
                {
                    var series = chartSatislar.Series[0];
                    series.Points.Clear();
                    foreach (DataRow row in ds.Tables[2].Rows)
                    {
                        string label = Convert.ToString(row["Etiket"]);
                        decimal val = Convert.ToDecimal(row["GunlukCiro"]);
                        series.Points.AddXY(label, val);
                    }
                }

                if (ds.Tables.Count >= 4)
                {
                    dgvStokOzeti.DataSource = ds.Tables[3];
                }
            }
            catch (Exception ex)
            {
                lblDbStatus.Text = "Hata: " + ex.Message;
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

        private void btnHizliUrun_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavUrunler, "Ürün Kataloğu", new FrmUrunler());
        }

        private void btnHizliSatis_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavSatislar, "Satış İşlemleri", new FrmSatislar());
        }

        private void btnHizliMusteri_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavMusteriler, "Müşteriler", new FrmMusteriler());
        }

        private void btnHizliRapor_Click(object sender, EventArgs e)
        {
            OpenPageInPanel(btnNavRaporlar, "Raporlar & Özel Analizler", new FrmRaporlar());
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            if (_currentEmbeddedForm == null)
            {
                LoadDashboardData();
            }
            else
            {
                // Aktif gömülü sayfayı yeniden yükleyerek verileri tazele
                Button active = _activeMenuButton;
                if (active != null)
                {
                    active.PerformClick();
                }
            }
        }
    }
}
