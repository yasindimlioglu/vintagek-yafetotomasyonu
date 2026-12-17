using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using VintageMagazaOtomasyonu.Data;
using VintageMagazaOtomasyonu.Theme;

namespace VintageMagazaOtomasyonu.Forms
{
    public partial class FrmSatislar : Form
    {
        private bool _isLoadingLookups;

        public FrmSatislar()
        {
            InitializeComponent();
            ApplyTheme();
            LoadLookups();
            LoadData();
        }

        private void ApplyTheme()
        {
            Controls.Add(VintageTheme.CreateHeader(
                this,
                "Satış İşlemleri (Otomatik Stok & Durum Trigger Aktif)",
                "sp_SatislariListele • sp_SatisEkle • sp_SatisGuncelle • sp_SatisSil | Trigger: trg_Satislar_TakipVeStok"));

            VintageTheme.StyleGroupBox(grpForm);
            VintageTheme.StyleInputControls(grpForm);
            VintageTheme.StyleGrid(dgvSatislar);

            VintageTheme.StyleButton(btnListele, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnEkle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnGuncelle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnSil, VintageButtonKind.DangerBurgundy);
            VintageTheme.StyleButton(btnTemizle, VintageButtonKind.SecondaryBrass);
            VintageTheme.StyleButton(btnTriggerLoglari, VintageButtonKind.SecondaryBrass);
        }

        private void LoadLookups()
        {
            _isLoadingLookups = true;
            try
            {
                DataTable dtSip = SqlHelper.ExecuteDataTable(
                    "sp_SiparisleriListele",
                    SqlHelper.Param("@SiparisDurumu", DBNull.Value),
                    SqlHelper.Param("@MusteriID", DBNull.Value));
                dtSip.Columns.Add("SiparisBilgi", typeof(string), "SiparisKodu + ' — ' + MusteriAdSoyad + ' (' + SiparisDurumu + ')'");
                cmbSiparis.DataSource = dtSip;
                cmbSiparis.DisplayMember = "SiparisBilgi";
                cmbSiparis.ValueMember = "SiparisID";

                DataTable dtUrun = SqlHelper.ExecuteDataTable(
                    "sp_UrunleriListele",
                    SqlHelper.Param("@Durum", DBNull.Value));
                dtUrun.Columns.Add("UrunBilgi", typeof(string), "UrunKodu + ' — ' + UrunAdi + ' [' + Durum + ', Stok:' + Convert(StokAdedi, 'System.String') + ']'");
                cmbUrun.DataSource = dtUrun;
                cmbUrun.DisplayMember = "UrunBilgi";
                cmbUrun.ValueMember = "UrunID";
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError("Sipariş/Ürün listeleri yüklenemedi: " + ex.Message);
            }
            finally
            {
                _isLoadingLookups = false;
                UpdateSelectedProductInfo();
            }
        }

        private void UpdateSelectedProductInfo()
        {
            var drv = cmbUrun.SelectedItem as DataRowView;
            if (drv == null) return;

            lblUrunDurumBilgi.Text = string.Format(
                "Seçili Ürün Durumu: {0} | Mevcut Stok: {1} | Liste Fiyatı: {2:N2} TL",
                drv["Durum"],
                drv["StokAdedi"],
                drv["SatisFiyati"]);

            if (string.IsNullOrWhiteSpace(txtSatisID.Text))
            {
                txtBirimFiyat.Text = Convert.ToString(drv["SatisFiyati"]);
            }
        }

        private void LoadData()
        {
            try
            {
                dgvSatislar.DataSource = SqlHelper.ExecuteDataTable(
                    "sp_SatislariListele",
                    SqlHelper.Param("@SiparisID", DBNull.Value));
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtSatisID.Clear();
            nudAdet.Value = 1;
            txtIndirim.Text = "0";
            dtpSatisTarihi.Value = DateTime.Now;
            UpdateSelectedProductInfo();
        }

        private bool TryParseDecimals(out decimal birimFiyat, out decimal indirim)
        {
            birimFiyat = 0;
            indirim = 0;
            string bText = txtBirimFiyat.Text.Trim().Replace(",", ".");
            string iText = string.IsNullOrWhiteSpace(txtIndirim.Text) ? "0" : txtIndirim.Text.Trim().Replace(",", ".");

            if (!decimal.TryParse(bText, NumberStyles.Any, CultureInfo.InvariantCulture, out birimFiyat) || birimFiyat < 0)
            {
                VintageTheme.ShowError("Geçerli bir Birim Satış Fiyatı giriniz.");
                return false;
            }
            if (!decimal.TryParse(iText, NumberStyles.Any, CultureInfo.InvariantCulture, out indirim) || indirim < 0)
            {
                VintageTheme.ShowError("Geçerli bir İndirim Tutarı giriniz.");
                return false;
            }
            return true;
        }

        private void cmbUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isLoadingLookups)
                UpdateSelectedProductInfo();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            LoadLookups();
            LoadData();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            decimal birimFiyat, indirim;
            if (!TryParseDecimals(out birimFiyat, out indirim)) return;

            int urunId = Convert.ToInt32(cmbUrun.SelectedValue);
            try
            {
                object newId = SqlHelper.ExecuteScalar(
                    "sp_SatisEkle",
                    SqlHelper.Param("@SiparisID", Convert.ToInt32(cmbSiparis.SelectedValue)),
                    SqlHelper.Param("@UrunID", urunId),
                    SqlHelper.Param("@Adet", (int)nudAdet.Value),
                    SqlHelper.Param("@BirimSatisFiyati", birimFiyat),
                    SqlHelper.Param("@IndirimTutari", indirim),
                    SqlHelper.Param("@SatisTarihi", dtpSatisTarihi.Value));

                LoadLookups();
                cmbUrun.SelectedValue = urunId;
                UpdateSelectedProductInfo();
                LoadData();
                ClearInputs();

                VintageTheme.ShowInfo(
                    "Satış kaydı eklendi (ID: " + newId + ").\n\n" +
                    "Trigger Bilgisi: trg_Satislar_TakipVeStok ürünün stok adedini düşürdü, stok 0 olduysa Durum='Satıldı' yaptı ve IslemLoglari'na kaydetti.",
                    "Satış Başarılı");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message, "Trigger / Satış Hatası");
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtSatisID.Text, out id))
            {
                VintageTheme.ShowError("Güncellemek için tablodan bir satış kaydı seçin.");
                return;
            }

            decimal birimFiyat, indirim;
            if (!TryParseDecimals(out birimFiyat, out indirim)) return;

            try
            {
                SqlHelper.ExecuteNonQuery(
                    "sp_SatisGuncelle",
                    SqlHelper.Param("@SatisID", id),
                    SqlHelper.Param("@UrunID", Convert.ToInt32(cmbUrun.SelectedValue)),
                    SqlHelper.Param("@Adet", (int)nudAdet.Value),
                    SqlHelper.Param("@BirimSatisFiyati", birimFiyat),
                    SqlHelper.Param("@IndirimTutari", indirim));

                LoadLookups();
                LoadData();
                VintageTheme.ShowInfo(
                    "Satış kaydı güncellendi.\n\nTrigger Bilgisi: trg_Satislar_TakipVeStok adet/ürün farkını stoğa yansıttı ve logladı.",
                    "Satış Güncellendi");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtSatisID.Text, out id))
            {
                VintageTheme.ShowError("Silmek için tablodan bir satış kaydı seçin.");
                return;
            }

            if (!VintageTheme.ConfirmAction("Seçili satış kaydını silmek istediğinize emin misiniz?\nTrigger ilgili ürünün stoğunu ve 'Satışta' durumunu geri yükleyecektir."))
                return;

            try
            {
                SqlHelper.ExecuteNonQuery("sp_SatisSil", SqlHelper.Param("@SatisID", id));
                LoadLookups();
                LoadData();
                ClearInputs();
                VintageTheme.ShowInfo(
                    "Satış kaydı silindi.\n\nTrigger Bilgisi: trg_Satislar_TakipVeStok ürün stoğunu geri yükleyip Durum='Satışta' yaptı ve logladı.",
                    "Satış Silindi");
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
            VintageTheme.OpenLogsForTable(this, "Satislar");
        }

        private void dgvSatislar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSatislar.Rows[e.RowIndex];

            txtSatisID.Text = Convert.ToString(row.Cells["SatisID"].Value);
            if (row.Cells["SiparisID"].Value != DBNull.Value)
                cmbSiparis.SelectedValue = Convert.ToInt32(row.Cells["SiparisID"].Value);
            if (row.Cells["UrunID"].Value != DBNull.Value)
                cmbUrun.SelectedValue = Convert.ToInt32(row.Cells["UrunID"].Value);
            if (row.Cells["Adet"].Value != DBNull.Value)
                nudAdet.Value = Math.Max(1, Convert.ToInt32(row.Cells["Adet"].Value));
            txtBirimFiyat.Text = Convert.ToString(row.Cells["BirimSatisFiyati"].Value);
            txtIndirim.Text = Convert.ToString(row.Cells["IndirimTutari"].Value);
            if (row.Cells["SatisTarihi"].Value != DBNull.Value)
                dtpSatisTarihi.Value = Convert.ToDateTime(row.Cells["SatisTarihi"].Value);
        }
    }
}
