using System;
using System.Windows.Forms;
using VintageMagazaOtomasyonu.Data;
using VintageMagazaOtomasyonu.Theme;

namespace VintageMagazaOtomasyonu.Forms
{
    public partial class FrmMusteriler : Form
    {
        public FrmMusteriler()
        {
            InitializeComponent();
            ApplyTheme();
            LoadData();
        }

        private void ApplyTheme()
        {
            Controls.Add(VintageTheme.CreateHeader(
                this,
                "Müşteri Yönetimi (Takip Trigger Aktif)",
                "sp_MusterileriListele • sp_MusteriEkle • sp_MusteriGuncelle • sp_MusteriSil | Trigger: trg_Musteriler_Takip"));

            VintageTheme.StyleGroupBox(grpForm);
            VintageTheme.StyleInputControls(grpForm);
            VintageTheme.StyleGrid(dgvMusteriler);

            VintageTheme.StyleButton(btnListele, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnEkle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnGuncelle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnSil, VintageButtonKind.DangerBurgundy);
            VintageTheme.StyleButton(btnTemizle, VintageButtonKind.SecondaryBrass);
            VintageTheme.StyleButton(btnTriggerLoglari, VintageButtonKind.SecondaryBrass);
        }

        private void LoadData()
        {
            try
            {
                dgvMusteriler.DataSource = SqlHelper.ExecuteDataTable(
                    "sp_MusterileriListele",
                    SqlHelper.Param("@SadeceAktifler", chkSadeceAktif.Checked ? 1 : 0),
                    SqlHelper.OptionalStringParam("@Sehir", txtFiltreSehir.Text));
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtMusteriID.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtSehir.Clear();
            txtAdres.Clear();
            chkAktifMi.Checked = true;
            txtAd.Focus();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) || string.IsNullOrWhiteSpace(txtEposta.Text) ||
                string.IsNullOrWhiteSpace(txtSehir.Text))
            {
                VintageTheme.ShowError("Ad, Soyad, Telefon, E-posta ve Şehir alanları zorunludur.");
                return;
            }

            try
            {
                object newId = SqlHelper.ExecuteScalar(
                    "sp_MusteriEkle",
                    SqlHelper.Param("@Ad", txtAd.Text.Trim()),
                    SqlHelper.Param("@Soyad", txtSoyad.Text.Trim()),
                    SqlHelper.Param("@Telefon", txtTelefon.Text.Trim()),
                    SqlHelper.Param("@Eposta", txtEposta.Text.Trim()),
                    SqlHelper.Param("@Sehir", txtSehir.Text.Trim()),
                    SqlHelper.OptionalStringParam("@Adres", txtAdres.Text),
                    SqlHelper.Param("@AktifMi", chkAktifMi.Checked));

                LoadData();
                ClearInputs();
                VintageTheme.ShowInfo(
                    "Müşteri eklendi (ID: " + newId + ").\n\nTrigger Bilgisi: trg_Musteriler_Takip işlemi IslemLoglari tablosuna INSERT olarak kaydetti.",
                    "Müşteri Eklendi");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtMusteriID.Text, out id))
            {
                VintageTheme.ShowError("Güncellemek için tablodan bir müşteri seçin.");
                return;
            }

            try
            {
                SqlHelper.ExecuteNonQuery(
                    "sp_MusteriGuncelle",
                    SqlHelper.Param("@MusteriID", id),
                    SqlHelper.Param("@Ad", txtAd.Text.Trim()),
                    SqlHelper.Param("@Soyad", txtSoyad.Text.Trim()),
                    SqlHelper.Param("@Telefon", txtTelefon.Text.Trim()),
                    SqlHelper.Param("@Eposta", txtEposta.Text.Trim()),
                    SqlHelper.Param("@Sehir", txtSehir.Text.Trim()),
                    SqlHelper.OptionalStringParam("@Adres", txtAdres.Text),
                    SqlHelper.Param("@AktifMi", chkAktifMi.Checked));

                LoadData();
                VintageTheme.ShowInfo(
                    "Müşteri güncellendi.\n\nTrigger Bilgisi: trg_Musteriler_Takip GuncellemeTarihi alanını yeniledi ve IslemLoglari'na UPDATE kaydı ekledi.",
                    "Müşteri Güncellendi");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtMusteriID.Text, out id))
            {
                VintageTheme.ShowError("Silmek için tablodan bir müşteri seçin.");
                return;
            }

            if (!VintageTheme.ConfirmAction("Seçili müşteriyi silmek istediğinize emin misiniz?"))
                return;

            try
            {
                SqlHelper.ExecuteNonQuery("sp_MusteriSil", SqlHelper.Param("@MusteriID", id));
                LoadData();
                ClearInputs();
                VintageTheme.ShowInfo(
                    "Müşteri silindi.\n\nTrigger Bilgisi: trg_Musteriler_Takip silme işlemini IslemLoglari tablosuna DELETE olarak kaydetti.",
                    "Müşteri Silindi");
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
            VintageTheme.OpenLogsForTable(this, "Musteriler");
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvMusteriler.Rows[e.RowIndex];
            txtMusteriID.Text = Convert.ToString(row.Cells["MusteriID"].Value);
            txtAd.Text = Convert.ToString(row.Cells["Ad"].Value);
            txtSoyad.Text = Convert.ToString(row.Cells["Soyad"].Value);
            txtTelefon.Text = Convert.ToString(row.Cells["Telefon"].Value);
            txtEposta.Text = Convert.ToString(row.Cells["Eposta"].Value);
            txtSehir.Text = Convert.ToString(row.Cells["Sehir"].Value);
            txtAdres.Text = Convert.ToString(row.Cells["Adres"].Value);
            chkAktifMi.Checked = row.Cells["AktifMi"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["AktifMi"].Value);
        }
    }
}
