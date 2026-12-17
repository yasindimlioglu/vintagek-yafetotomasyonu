using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using VintageMagazaOtomasyonu.Data;
using VintageMagazaOtomasyonu.Theme;

namespace VintageMagazaOtomasyonu.Forms
{
    public partial class FrmRaporlar : Form
    {
        public FrmRaporlar()
        {
            InitializeComponent();
            ApplyTheme();
            InitFilters();
            LoadAllReports();
        }

        private void ApplyTheme()
        {
            Controls.Add(VintageTheme.CreateHeader(
                this,
                "Özel Raporlar & Yönetim Analizleri",
                "7 Özel Sorgu — Tamamı Stored Procedure (CommandType.StoredProcedure) ile Çalışır"));

            tabRaporlar.Font = VintageTheme.BodyBoldFont;
            foreach (TabPage page in tabRaporlar.TabPages)
            {
                page.BackColor = VintageTheme.BgStone;
            }

            VintageTheme.StyleGroupBox(grpFiltreUrun);
            VintageTheme.StyleInputControls(grpFiltreUrun);
            grpFiltreUrun.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            VintageTheme.StyleGroupBox(grpFiltreTarih);
            VintageTheme.StyleInputControls(grpFiltreTarih);
            grpFiltreTarih.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            VintageTheme.StyleGrid(dgvDinamikUrun);
            VintageTheme.StyleGrid(dgvKategori, fillColumns: true);
            VintageTheme.StyleGrid(dgvDonem, fillColumns: true);
            VintageTheme.StyleGrid(dgvMusteri);
            VintageTheme.StyleGrid(dgvTedarikci);
            VintageTheme.StyleGrid(dgvTarihSatis);
            VintageTheme.StyleGrid(dgvArsiv);

            VintageTheme.StyleButton(btnUrunFiltrele, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnUrunTemizle, VintageButtonKind.SecondaryBrass);
            VintageTheme.StyleButton(btnKategoriYenile, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnDonemYenile, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnMusteriYenile, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnTedarikciYenile, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnTarihGetir, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnArsivYenile, VintageButtonKind.PrimaryOlive);
        }

        private void InitFilters()
        {
            cmbDonem.SelectedIndex = 0;
            cmbKondisyon.SelectedIndex = 0;

            dtpBaslangic.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dtpBitis.Value = DateTime.Now.Date.AddDays(1).AddSeconds(-1);

            try
            {
                DataTable dtKat = SqlHelper.ExecuteDataTable("sp_KategorileriListele", SqlHelper.Param("@SadeceAktifler", 1));
                DataRow allRow = dtKat.NewRow();
                allRow["KategoriID"] = 0;
                allRow["KategoriAdi"] = "Tümü";
                dtKat.Rows.InsertAt(allRow, 0);

                cmbKategori.DataSource = dtKat;
                cmbKategori.DisplayMember = "KategoriAdi";
                cmbKategori.ValueMember = "KategoriID";
                cmbKategori.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError("Kategoriler yüklenemedi: " + ex.Message);
            }
        }

        private void LoadAllReports()
        {
            LoadDinamikUrun();
            LoadSimpleReport("sp_RaporKategoriBazliSatis", dgvKategori);
            LoadSimpleReport("sp_RaporDonemlereGoreEnCokSatanlar", dgvDonem);
            LoadSimpleReport("sp_RaporEnDegerliMusteriler", dgvMusteri);
            LoadSimpleReport("sp_RaporTedarikciPerformans", dgvTedarikci);
            LoadTarihAraligi();
            LoadSimpleReport("sp_RaporArsivVeSatilanUrunler", dgvArsiv);
        }

        private void LoadSimpleReport(string spName, DataGridView grid)
        {
            try
            {
                grid.DataSource = SqlHelper.ExecuteDataTable(spName);
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(spName + " raporu alınırken hata: " + ex.Message);
            }
        }

        private void LoadDinamikUrun()
        {
            try
            {
                object donem = cmbDonem.SelectedIndex <= 0 ? (object)DBNull.Value : cmbDonem.Text;
                object kondisyon = cmbKondisyon.SelectedIndex <= 0 ? (object)DBNull.Value : cmbKondisyon.Text;
                int katId = cmbKategori.SelectedValue == null ? 0 : Convert.ToInt32(cmbKategori.SelectedValue);
                object kategoriParam = katId == 0 ? (object)DBNull.Value : katId;

                object minFiyat = DBNull.Value;
                if (!string.IsNullOrWhiteSpace(txtMinFiyat.Text))
                {
                    decimal val;
                    if (decimal.TryParse(txtMinFiyat.Text.Trim().Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out val))
                        minFiyat = val;
                    else
                    {
                        VintageTheme.ShowError("Geçerli bir Min Fiyat giriniz.");
                        return;
                    }
                }

                object maxFiyat = DBNull.Value;
                if (!string.IsNullOrWhiteSpace(txtMaxFiyat.Text))
                {
                    decimal val;
                    if (decimal.TryParse(txtMaxFiyat.Text.Trim().Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out val))
                        maxFiyat = val;
                    else
                    {
                        VintageTheme.ShowError("Geçerli bir Max Fiyat giriniz.");
                        return;
                    }
                }

                dgvDinamikUrun.DataSource = SqlHelper.ExecuteDataTable(
                    "sp_DinamikUrunFiltrele",
                    SqlHelper.Param("@Donem", donem),
                    SqlHelper.OptionalStringParam("@Beden", txtBeden.Text),
                    SqlHelper.Param("@KategoriID", kategoriParam),
                    SqlHelper.Param("@KondisyonDurumu", kondisyon),
                    SqlHelper.Param("@MinFiyat", minFiyat),
                    SqlHelper.Param("@MaxFiyat", maxFiyat),
                    SqlHelper.OptionalStringParam("@AramaMetni", txtAramaMetni.Text));
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void LoadTarihAraligi()
        {
            try
            {
                DateTime bas = dtpBaslangic.Value.Date;
                DateTime bit = dtpBitis.Value.Date.AddDays(1).AddSeconds(-1);
                dgvTarihSatis.DataSource = SqlHelper.ExecuteDataTable(
                    "sp_TarihAraligiSatisOzeti",
                    SqlHelper.Param("@BaslangicTarihi", bas),
                    SqlHelper.Param("@BitisTarihi", bit));
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnUrunFiltrele_Click(object sender, EventArgs e)
        {
            LoadDinamikUrun();
        }

        private void btnUrunTemizle_Click(object sender, EventArgs e)
        {
            cmbDonem.SelectedIndex = 0;
            cmbKategori.SelectedIndex = 0;
            cmbKondisyon.SelectedIndex = 0;
            txtBeden.Clear();
            txtMinFiyat.Clear();
            txtMaxFiyat.Clear();
            txtAramaMetni.Clear();
            LoadDinamikUrun();
        }

        private void btnKategoriYenile_Click(object sender, EventArgs e)
        {
            LoadSimpleReport("sp_RaporKategoriBazliSatis", dgvKategori);
        }

        private void btnDonemYenile_Click(object sender, EventArgs e)
        {
            LoadSimpleReport("sp_RaporDonemlereGoreEnCokSatanlar", dgvDonem);
        }

        private void btnMusteriYenile_Click(object sender, EventArgs e)
        {
            LoadSimpleReport("sp_RaporEnDegerliMusteriler", dgvMusteri);
        }

        private void btnTedarikciYenile_Click(object sender, EventArgs e)
        {
            LoadSimpleReport("sp_RaporTedarikciPerformans", dgvTedarikci);
        }

        private void btnTarihGetir_Click(object sender, EventArgs e)
        {
            LoadTarihAraligi();
        }

        private void btnArsivYenile_Click(object sender, EventArgs e)
        {
            LoadSimpleReport("sp_RaporArsivVeSatilanUrunler", dgvArsiv);
        }
    }
}
