using System;
using System.Windows.Forms;
using VintageMagazaOtomasyonu.Data;
using VintageMagazaOtomasyonu.Theme;

namespace VintageMagazaOtomasyonu.Forms
{
    public partial class FrmTedarikciler : Form
    {
        public FrmTedarikciler()
        {
            InitializeComponent();
            ApplyTheme();
            cmbTedarikTuru.SelectedIndex = 0;
            LoadData();
        }

        private void ApplyTheme()
        {
            Controls.Add(VintageTheme.CreateHeader(
                this,
                "Tedarikçi Yönetimi",
                "sp_TedarikcileriListele • sp_TedarikciEkle • sp_TedarikciGuncelle • sp_TedarikciSil"));

            VintageTheme.StyleGroupBox(grpForm);
            VintageTheme.StyleInputControls(grpForm);
            VintageTheme.StyleGrid(dgvTedarikciler);

            VintageTheme.StyleButton(btnListele, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnEkle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnGuncelle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnSil, VintageButtonKind.DangerBurgundy);
            VintageTheme.StyleButton(btnTemizle, VintageButtonKind.SecondaryBrass);
        }

        private void LoadData()
        {
            try
            {
                dgvTedarikciler.DataSource = SqlHelper.ExecuteDataTable(
                    "sp_TedarikcileriListele",
                    SqlHelper.Param("@SadeceAktifler", chkSadeceAktif.Checked ? 1 : 0));
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtTedarikciID.Clear();
            txtFirmaAdi.Clear();
            txtYetkiliKisi.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtSehir.Clear();
            cmbTedarikTuru.SelectedIndex = 0;
            chkAktifMi.Checked = true;
            txtFirmaAdi.Focus();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirmaAdi.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtEposta.Text) || string.IsNullOrWhiteSpace(txtSehir.Text))
            {
                VintageTheme.ShowError("Firma Adı, Telefon, E-posta ve Şehir alanları zorunludur.");
                return;
            }

            try
            {
                object newId = SqlHelper.ExecuteScalar(
                    "sp_TedarikciEkle",
                    SqlHelper.Param("@FirmaAdi", txtFirmaAdi.Text.Trim()),
                    SqlHelper.OptionalStringParam("@YetkiliKisi", txtYetkiliKisi.Text),
                    SqlHelper.Param("@Telefon", txtTelefon.Text.Trim()),
                    SqlHelper.Param("@Eposta", txtEposta.Text.Trim()),
                    SqlHelper.Param("@Sehir", txtSehir.Text.Trim()),
                    SqlHelper.Param("@TedarikTuru", cmbTedarikTuru.Text),
                    SqlHelper.Param("@AktifMi", chkAktifMi.Checked));

                LoadData();
                ClearInputs();
                VintageTheme.ShowInfo("Tedarikçi eklendi. (ID: " + newId + ")");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtTedarikciID.Text, out id))
            {
                VintageTheme.ShowError("Güncellemek için tablodan bir tedarikçi seçin.");
                return;
            }

            try
            {
                SqlHelper.ExecuteNonQuery(
                    "sp_TedarikciGuncelle",
                    SqlHelper.Param("@TedarikciID", id),
                    SqlHelper.Param("@FirmaAdi", txtFirmaAdi.Text.Trim()),
                    SqlHelper.OptionalStringParam("@YetkiliKisi", txtYetkiliKisi.Text),
                    SqlHelper.Param("@Telefon", txtTelefon.Text.Trim()),
                    SqlHelper.Param("@Eposta", txtEposta.Text.Trim()),
                    SqlHelper.Param("@Sehir", txtSehir.Text.Trim()),
                    SqlHelper.Param("@TedarikTuru", cmbTedarikTuru.Text),
                    SqlHelper.Param("@AktifMi", chkAktifMi.Checked));

                LoadData();
                VintageTheme.ShowInfo("Tedarikçi bilgileri güncellendi.");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtTedarikciID.Text, out id))
            {
                VintageTheme.ShowError("Silmek için tablodan bir tedarikçi seçin.");
                return;
            }

            if (!VintageTheme.ConfirmAction("Seçili tedarikçiyi silmek istediğinize emin misiniz?"))
                return;

            try
            {
                SqlHelper.ExecuteNonQuery("sp_TedarikciSil", SqlHelper.Param("@TedarikciID", id));
                LoadData();
                ClearInputs();
                VintageTheme.ShowInfo("Tedarikçi silindi.");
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

        private void dgvTedarikciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvTedarikciler.Rows[e.RowIndex];
            txtTedarikciID.Text = Convert.ToString(row.Cells["TedarikciID"].Value);
            txtFirmaAdi.Text = Convert.ToString(row.Cells["FirmaAdi"].Value);
            txtYetkiliKisi.Text = Convert.ToString(row.Cells["YetkiliKisi"].Value);
            txtTelefon.Text = Convert.ToString(row.Cells["Telefon"].Value);
            txtEposta.Text = Convert.ToString(row.Cells["Eposta"].Value);
            txtSehir.Text = Convert.ToString(row.Cells["Sehir"].Value);
            cmbTedarikTuru.Text = Convert.ToString(row.Cells["TedarikTuru"].Value);
            chkAktifMi.Checked = row.Cells["AktifMi"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["AktifMi"].Value);
        }
    }
}
