using System;
using System.Data;
using System.Windows.Forms;
using VintageMagazaOtomasyonu.Data;
using VintageMagazaOtomasyonu.Theme;

namespace VintageMagazaOtomasyonu.Forms
{
    public partial class FrmSiparisler : Form
    {
        public FrmSiparisler()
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
                "Sipariş Yönetimi (İptal Stok İade Trigger Aktif)",
                "sp_SiparisleriListele • sp_SiparisEkle • sp_SiparisGuncelle • sp_SiparisSil | Trigger: trg_Siparisler_TakipVeIptal"));

            VintageTheme.StyleGroupBox(grpForm);
            VintageTheme.StyleInputControls(grpForm);
            VintageTheme.StyleGrid(dgvSiparisler);

            VintageTheme.StyleButton(btnListele, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnEkle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnGuncelle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnSil, VintageButtonKind.DangerBurgundy);
            VintageTheme.StyleButton(btnTemizle, VintageButtonKind.SecondaryBrass);
            VintageTheme.StyleButton(btnTriggerLoglari, VintageButtonKind.SecondaryBrass);
        }

        private void InitCombos()
        {
            cmbOdeme.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;
            cmbFiltreDurum.SelectedIndex = 0;
        }

        private void LoadLookups()
        {
            try
            {
                DataTable dt = SqlHelper.ExecuteDataTable(
                    "sp_MusterileriListele",
                    SqlHelper.Param("@SadeceAktifler", 1),
                    SqlHelper.Param("@Sehir", DBNull.Value));

                dt.Columns.Add("AdSoyad", typeof(string), "Ad + ' ' + Soyad + ' (' + Sehir + ')'");
                cmbMusteri.DataSource = dt;
                cmbMusteri.DisplayMember = "AdSoyad";
                cmbMusteri.ValueMember = "MusteriID";
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError("Müşteri listesi yüklenemedi: " + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                string durum = cmbFiltreDurum.SelectedIndex <= 0 ? null : cmbFiltreDurum.Text;
                dgvSiparisler.DataSource = SqlHelper.ExecuteDataTable(
                    "sp_SiparisleriListele",
                    SqlHelper.Param("@SiparisDurumu", durum),
                    SqlHelper.Param("@MusteriID", DBNull.Value));
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtSiparisID.Clear();
            txtSiparisKodu.Clear();
            txtAdres.Clear();
            txtNotlar.Clear();
            dtpSiparisTarihi.Value = DateTime.Now;
            InitCombos();
            txtSiparisKodu.Focus();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSiparisKodu.Text) || string.IsNullOrWhiteSpace(txtAdres.Text))
            {
                VintageTheme.ShowError("Sipariş Kodu ve Teslimat Adresi zorunludur.");
                return;
            }

            try
            {
                object newId = SqlHelper.ExecuteScalar(
                    "sp_SiparisEkle",
                    SqlHelper.Param("@SiparisKodu", txtSiparisKodu.Text.Trim()),
                    SqlHelper.Param("@MusteriID", Convert.ToInt32(cmbMusteri.SelectedValue)),
                    SqlHelper.Param("@OdemeYontemi", cmbOdeme.Text),
                    SqlHelper.Param("@SiparisDurumu", cmbDurum.Text),
                    SqlHelper.Param("@TeslimatAdresi", txtAdres.Text.Trim()),
                    SqlHelper.OptionalStringParam("@Notlar", txtNotlar.Text),
                    SqlHelper.Param("@SiparisTarihi", dtpSiparisTarihi.Value));

                LoadData();
                ClearInputs();
                VintageTheme.ShowInfo(
                    "Sipariş oluşturuldu (ID: " + newId + ").\n\nTrigger Bilgisi: trg_Siparisler_TakipVeIptal yeni siparişi IslemLoglari tablosuna kaydetti.",
                    "Sipariş Oluşturuldu");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtSiparisID.Text, out id))
            {
                VintageTheme.ShowError("Güncellemek için tablodan bir sipariş seçin.");
                return;
            }

            try
            {
                SqlHelper.ExecuteNonQuery(
                    "sp_SiparisGuncelle",
                    SqlHelper.Param("@SiparisID", id),
                    SqlHelper.Param("@OdemeYontemi", cmbOdeme.Text),
                    SqlHelper.Param("@SiparisDurumu", cmbDurum.Text),
                    SqlHelper.Param("@TeslimatAdresi", txtAdres.Text.Trim()),
                    SqlHelper.OptionalStringParam("@Notlar", txtNotlar.Text));

                LoadData();

                if (cmbDurum.Text == "İptal Edildi")
                {
                    VintageTheme.ShowInfo(
                        "Sipariş 'İptal Edildi' durumuna çekildi.\n\n" +
                        "Trigger Bilgisi: trg_Siparisler_TakipVeIptal bu siparişteki ürünlerin stoklarını otomatik geri yükledi, " +
                        "ürün durumlarını yeniden 'Satışta' yaptı ve IslemLoglari tablosuna CANCEL_RESTORE kaydı işledi.",
                        "Sipariş İptal & Otomatik Stok İadesi");
                }
                else
                {
                    VintageTheme.ShowInfo(
                        "Sipariş güncellendi.\n\nTrigger Bilgisi: trg_Siparisler_TakipVeIptal değişikliği IslemLoglari tablosuna kaydetti.",
                        "Sipariş Güncellendi");
                }
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtSiparisID.Text, out id))
            {
                VintageTheme.ShowError("Silmek için tablodan bir sipariş seçin.");
                return;
            }

            if (!VintageTheme.ConfirmAction("Seçili siparişi (ve bağlı satış kalemlerini) silmek istediğinize emin misiniz?\nTrigger bağlı ürün stoklarını otomatik iade edecektir."))
                return;

            try
            {
                SqlHelper.ExecuteNonQuery("sp_SiparisSil", SqlHelper.Param("@SiparisID", id));
                LoadData();
                ClearInputs();
                VintageTheme.ShowInfo("Sipariş silindi ve stok/log trigger'ları çalıştırıldı.");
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
            VintageTheme.OpenLogsForTable(this, "Siparisler");
        }

        private void dgvSiparisler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSiparisler.Rows[e.RowIndex];
            txtSiparisID.Text = Convert.ToString(row.Cells["SiparisID"].Value);
            txtSiparisKodu.Text = Convert.ToString(row.Cells["SiparisKodu"].Value);
            if (row.Cells["MusteriID"].Value != DBNull.Value)
                cmbMusteri.SelectedValue = Convert.ToInt32(row.Cells["MusteriID"].Value);
            if (row.Cells["SiparisTarihi"].Value != DBNull.Value)
                dtpSiparisTarihi.Value = Convert.ToDateTime(row.Cells["SiparisTarihi"].Value);
            cmbOdeme.Text = Convert.ToString(row.Cells["OdemeYontemi"].Value);
            cmbDurum.Text = Convert.ToString(row.Cells["SiparisDurumu"].Value);
            txtAdres.Text = Convert.ToString(row.Cells["TeslimatAdresi"].Value);
        }
    }
}
