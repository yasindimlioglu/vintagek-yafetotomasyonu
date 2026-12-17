using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using VintageMagazaOtomasyonu.Data;
using VintageMagazaOtomasyonu.Theme;

namespace VintageMagazaOtomasyonu.Forms
{
    public partial class FrmUrunler : Form
    {
        public FrmUrunler()
        {
            InitializeComponent();
            ApplyTheme();
            InitCombos();
            LoadLookups();
            LoadData();
        }

        private void ApplyTheme()
        {
            Controls.Add(VintageTheme.CreateHeader(
                this,
                "Vintage Ürün Kataloğu (INSTEAD OF DELETE Arşiv Trigger Aktif)",
                "sp_UrunleriListele • sp_UrunEkle • sp_UrunGuncelle • sp_UrunSil (Silme -> Arşivde)"));

            VintageTheme.StyleGroupBox(grpForm);
            VintageTheme.StyleInputControls(grpForm);
            VintageTheme.StyleGrid(dgvUrunler);

            VintageTheme.StyleButton(btnListele, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnEkle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnGuncelle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnSil, VintageButtonKind.DangerBurgundy);
            VintageTheme.StyleButton(btnTemizle, VintageButtonKind.SecondaryBrass);
            VintageTheme.StyleButton(btnTriggerLoglari, VintageButtonKind.SecondaryBrass);
        }

        private void InitCombos()
        {
            cmbDonem.SelectedIndex = 3; // 90'lar
            cmbKondisyon.SelectedIndex = 1; // Çok İyi
            cmbDurum.SelectedIndex = 0; // Satışta
            cmbFiltreDurum.SelectedIndex = 0; // Tümü
        }

        private void LoadLookups()
        {
            try
            {
                DataTable dtKat = SqlHelper.ExecuteDataTable("sp_KategorileriListele", SqlHelper.Param("@SadeceAktifler", 1));
                cmbKategori.DataSource = dtKat;
                cmbKategori.DisplayMember = "KategoriAdi";
                cmbKategori.ValueMember = "KategoriID";

                DataTable dtTed = SqlHelper.ExecuteDataTable("sp_TedarikcileriListele", SqlHelper.Param("@SadeceAktifler", 1));
                cmbTedarikci.DataSource = dtTed;
                cmbTedarikci.DisplayMember = "FirmaAdi";
                cmbTedarikci.ValueMember = "TedarikciID";
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError("Referans listeleri yüklenemedi: " + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                string durumFiltre = cmbFiltreDurum.SelectedIndex <= 0 ? null : cmbFiltreDurum.Text;
                dgvUrunler.DataSource = SqlHelper.ExecuteDataTable(
                    "sp_UrunleriListele",
                    SqlHelper.Param("@Durum", durumFiltre));

                if (dgvUrunler.Columns.Contains("KategoriID"))
                    dgvUrunler.Columns["KategoriID"].Visible = false;
                if (dgvUrunler.Columns.Contains("TedarikciID"))
                    dgvUrunler.Columns["TedarikciID"].Visible = false;
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtUrunID.Clear();
            txtUrunKodu.Clear();
            txtUrunAdi.Clear();
            txtMarka.Clear();
            txtBeden.Clear();
            txtRenk.Clear();
            txtMateryal.Clear();
            txtAlisFiyati.Clear();
            txtSatisFiyati.Clear();
            nudStok.Value = 1;
            txtAciklama.Clear();
            lblArsivBilgi.Text = "Seçili ürün arşiv bilgisi burada görüntülenir.";
            InitCombos();
            txtUrunKodu.Focus();
        }

        private bool TryParsePrices(out decimal alis, out decimal satis)
        {
            alis = 0;
            satis = 0;
            string aText = txtAlisFiyati.Text.Trim().Replace(",", ".");
            string sText = txtSatisFiyati.Text.Trim().Replace(",", ".");

            if (!decimal.TryParse(aText, NumberStyles.Any, CultureInfo.InvariantCulture, out alis) || alis < 0)
            {
                VintageTheme.ShowError("Geçerli bir Alış Fiyatı giriniz.");
                return false;
            }

            if (!decimal.TryParse(sText, NumberStyles.Any, CultureInfo.InvariantCulture, out satis) || satis < 0)
            {
                VintageTheme.ShowError("Geçerli bir Satış Fiyatı giriniz.");
                return false;
            }

            return true;
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUrunKodu.Text) || string.IsNullOrWhiteSpace(txtUrunAdi.Text) ||
                string.IsNullOrWhiteSpace(txtBeden.Text) || string.IsNullOrWhiteSpace(txtRenk.Text))
            {
                VintageTheme.ShowError("Ürün Kodu, Ürün Adı, Beden ve Renk alanları zorunludur.");
                return;
            }

            decimal alis, satis;
            if (!TryParsePrices(out alis, out satis)) return;

            try
            {
                object newId = SqlHelper.ExecuteScalar(
                    "sp_UrunEkle",
                    SqlHelper.Param("@UrunKodu", txtUrunKodu.Text.Trim()),
                    SqlHelper.Param("@UrunAdi", txtUrunAdi.Text.Trim()),
                    SqlHelper.Param("@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue)),
                    SqlHelper.Param("@TedarikciID", Convert.ToInt32(cmbTedarikci.SelectedValue)),
                    SqlHelper.OptionalStringParam("@Marka", txtMarka.Text),
                    SqlHelper.Param("@Beden", txtBeden.Text.Trim()),
                    SqlHelper.Param("@Donem", cmbDonem.Text),
                    SqlHelper.Param("@Renk", txtRenk.Text.Trim()),
                    SqlHelper.OptionalStringParam("@Materyal", txtMateryal.Text),
                    SqlHelper.Param("@KondisyonDurumu", cmbKondisyon.Text),
                    SqlHelper.Param("@AlisFiyati", alis),
                    SqlHelper.Param("@SatisFiyati", satis),
                    SqlHelper.Param("@StokAdedi", (int)nudStok.Value),
                    SqlHelper.Param("@Durum", cmbDurum.Text),
                    SqlHelper.Param("@GirisTarihi", DBNull.Value),
                    SqlHelper.OptionalStringParam("@Aciklama", txtAciklama.Text));

                LoadData();
                ClearInputs();
                VintageTheme.ShowInfo(
                    "Vintage ürün eklendi (ID: " + newId + ").\n\nTrigger Bilgisi: trg_Urunler_Takip yeni ürün girişini IslemLoglari tablosuna kaydetti.",
                    "Ürün Eklendi");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtUrunID.Text, out id))
            {
                VintageTheme.ShowError("Güncellemek için tablodan bir ürün seçin.");
                return;
            }

            decimal alis, satis;
            if (!TryParsePrices(out alis, out satis)) return;

            try
            {
                SqlHelper.ExecuteNonQuery(
                    "sp_UrunGuncelle",
                    SqlHelper.Param("@UrunID", id),
                    SqlHelper.Param("@UrunKodu", txtUrunKodu.Text.Trim()),
                    SqlHelper.Param("@UrunAdi", txtUrunAdi.Text.Trim()),
                    SqlHelper.Param("@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue)),
                    SqlHelper.Param("@TedarikciID", Convert.ToInt32(cmbTedarikci.SelectedValue)),
                    SqlHelper.OptionalStringParam("@Marka", txtMarka.Text),
                    SqlHelper.Param("@Beden", txtBeden.Text.Trim()),
                    SqlHelper.Param("@Donem", cmbDonem.Text),
                    SqlHelper.Param("@Renk", txtRenk.Text.Trim()),
                    SqlHelper.OptionalStringParam("@Materyal", txtMateryal.Text),
                    SqlHelper.Param("@KondisyonDurumu", cmbKondisyon.Text),
                    SqlHelper.Param("@AlisFiyati", alis),
                    SqlHelper.Param("@SatisFiyati", satis),
                    SqlHelper.Param("@StokAdedi", (int)nudStok.Value),
                    SqlHelper.Param("@Durum", cmbDurum.Text),
                    SqlHelper.OptionalStringParam("@Aciklama", txtAciklama.Text));

                LoadData();
                VintageTheme.ShowInfo(
                    "Ürün güncellendi.\n\nTrigger Bilgisi: trg_Urunler_Takip fiyat/durum değişimini IslemLoglari tablosuna işledi.",
                    "Ürün Güncellendi");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtUrunID.Text, out id))
            {
                VintageTheme.ShowError("Arşive çekmek (silmek) için tablodan bir ürün seçin.");
                return;
            }

            if (!VintageTheme.ConfirmAction(
                "Bu ürünü silmek istediğinizden emin misiniz?\n\n" +
                "Not: Urunler tablosundaki INSTEAD OF DELETE trigger'ı nedeniyle kayıt fiziksel olarak SİLİNMEZ; " +
                "Durum='Arşivde' olarak işaretlenir ve Arşiv Tarihine kaydedilir.",
                "INSTEAD OF DELETE Arşivleme Onayı"))
                return;

            try
            {
                SqlHelper.ExecuteNonQuery("sp_UrunSil", SqlHelper.Param("@UrunID", id));
                LoadData();
                VintageTheme.ShowInfo(
                    "INSTEAD OF DELETE Trigger Çalıştı!\n\n" +
                    "Ürün veritabanından silinmedi; Durum='Arşivde' olarak güncellendi, ArsivTarihi işlendi ve IslemLoglari'na ARCHIVE kaydı eklendi.",
                    "Ürün Arşive Çekildi");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnTriggerLoglari_Click(object sender, EventArgs e)
        {
            VintageTheme.OpenLogsForTable(this, "Urunler");
        }

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvUrunler.Rows[e.RowIndex];

            txtUrunID.Text = Convert.ToString(row.Cells["UrunID"].Value);
            txtUrunKodu.Text = Convert.ToString(row.Cells["UrunKodu"].Value);
            txtUrunAdi.Text = Convert.ToString(row.Cells["UrunAdi"].Value);

            if (row.Cells["KategoriID"].Value != DBNull.Value)
                cmbKategori.SelectedValue = Convert.ToInt32(row.Cells["KategoriID"].Value);
            if (row.Cells["TedarikciID"].Value != DBNull.Value)
                cmbTedarikci.SelectedValue = Convert.ToInt32(row.Cells["TedarikciID"].Value);

            txtMarka.Text = Convert.ToString(row.Cells["Marka"].Value);
            txtBeden.Text = Convert.ToString(row.Cells["Beden"].Value);
            cmbDonem.Text = Convert.ToString(row.Cells["Donem"].Value);
            txtRenk.Text = Convert.ToString(row.Cells["Renk"].Value);
            txtMateryal.Text = Convert.ToString(row.Cells["Materyal"].Value);
            cmbKondisyon.Text = Convert.ToString(row.Cells["KondisyonDurumu"].Value);
            txtAlisFiyati.Text = Convert.ToString(row.Cells["AlisFiyati"].Value);
            txtSatisFiyati.Text = Convert.ToString(row.Cells["SatisFiyati"].Value);

            if (row.Cells["StokAdedi"].Value != DBNull.Value)
                nudStok.Value = Math.Max(0, Convert.ToInt32(row.Cells["StokAdedi"].Value));

            cmbDurum.Text = Convert.ToString(row.Cells["Durum"].Value);
            txtAciklama.Text = Convert.ToString(row.Cells["Aciklama"].Value);

            string arsivTarihi = row.Cells["ArsivTarihi"].Value == DBNull.Value
                ? "Yok"
                : Convert.ToDateTime(row.Cells["ArsivTarihi"].Value).ToString("dd.MM.yyyy HH:mm");
            lblArsivBilgi.Text = string.Format("Durum: {0} | Arşiv Tarihi: {1}", cmbDurum.Text, arsivTarihi);
        }
    }
}
