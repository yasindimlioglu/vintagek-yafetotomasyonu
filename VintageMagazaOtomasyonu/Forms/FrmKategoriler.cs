using System;
using System.Windows.Forms;
using VintageMagazaOtomasyonu.Data;
using VintageMagazaOtomasyonu.Theme;

namespace VintageMagazaOtomasyonu.Forms
{
    public partial class FrmKategoriler : Form
    {
        public FrmKategoriler()
        {
            InitializeComponent();
            ApplyTheme();
            LoadData();
        }

        private void ApplyTheme()
        {
            Controls.Add(VintageTheme.CreateHeader(
                this,
                "Kategori Yönetimi",
                "sp_KategorileriListele • sp_KategoriEkle • sp_KategoriGuncelle • sp_KategoriSil"));

            VintageTheme.StyleGroupBox(grpForm);
            VintageTheme.StyleInputControls(grpForm);
            VintageTheme.StyleGrid(dgvKategoriler, fillColumns: true);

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
                dgvKategoriler.DataSource = SqlHelper.ExecuteDataTable(
                    "sp_KategorileriListele",
                    SqlHelper.Param("@SadeceAktifler", chkSadeceAktif.Checked ? 1 : 0));
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtKategoriID.Clear();
            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            chkAktifMi.Checked = true;
            txtKategoriAdi.Focus();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                VintageTheme.ShowError("Kategori Adı boş bırakılamaz.");
                return;
            }

            try
            {
                object newId = SqlHelper.ExecuteScalar(
                    "sp_KategoriEkle",
                    SqlHelper.Param("@KategoriAdi", txtKategoriAdi.Text.Trim()),
                    SqlHelper.OptionalStringParam("@Aciklama", txtAciklama.Text),
                    SqlHelper.Param("@AktifMi", chkAktifMi.Checked));

                LoadData();
                ClearInputs();
                VintageTheme.ShowInfo("Kategori başarıyla eklendi. (ID: " + newId + ")");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtKategoriID.Text, out id))
            {
                VintageTheme.ShowError("Güncellemek için tablodan bir kategori seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                VintageTheme.ShowError("Kategori Adı boş bırakılamaz.");
                return;
            }

            try
            {
                SqlHelper.ExecuteNonQuery(
                    "sp_KategoriGuncelle",
                    SqlHelper.Param("@KategoriID", id),
                    SqlHelper.Param("@KategoriAdi", txtKategoriAdi.Text.Trim()),
                    SqlHelper.OptionalStringParam("@Aciklama", txtAciklama.Text),
                    SqlHelper.Param("@AktifMi", chkAktifMi.Checked));

                LoadData();
                VintageTheme.ShowInfo("Kategori güncellendi.");
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtKategoriID.Text, out id))
            {
                VintageTheme.ShowError("Silmek için tablodan bir kategori seçin.");
                return;
            }

            if (!VintageTheme.ConfirmAction("Seçili kategoriyi silmek istediğinize emin misiniz?"))
                return;

            try
            {
                SqlHelper.ExecuteNonQuery("sp_KategoriSil", SqlHelper.Param("@KategoriID", id));
                LoadData();
                ClearInputs();
                VintageTheme.ShowInfo("Kategori silindi.");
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

        private void dgvKategoriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvKategoriler.Rows[e.RowIndex];
            txtKategoriID.Text = Convert.ToString(row.Cells["KategoriID"].Value);
            txtKategoriAdi.Text = Convert.ToString(row.Cells["KategoriAdi"].Value);
            txtAciklama.Text = Convert.ToString(row.Cells["Aciklama"].Value);
            chkAktifMi.Checked = row.Cells["AktifMi"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["AktifMi"].Value);
        }
    }
}
