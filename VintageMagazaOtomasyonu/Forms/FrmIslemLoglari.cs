using System;
using System.Windows.Forms;
using VintageMagazaOtomasyonu.Data;
using VintageMagazaOtomasyonu.Theme;

namespace VintageMagazaOtomasyonu.Forms
{
    public partial class FrmIslemLoglari : Form
    {
        public FrmIslemLoglari() : this(null)
        {
        }

        public FrmIslemLoglari(string defaultTablo)
        {
            InitializeComponent();
            ApplyTheme();

            cmbIslemTuru.SelectedIndex = 0;
            if (!string.IsNullOrWhiteSpace(defaultTablo) && cmbTabloAdi.Items.Contains(defaultTablo))
                cmbTabloAdi.SelectedItem = defaultTablo;
            else
                cmbTabloAdi.SelectedIndex = 0;

            LoadLogs();
        }

        private void ApplyTheme()
        {
            Controls.Add(VintageTheme.CreateHeader(
                this,
                "Trigger İşlem Logları (IslemLoglari)",
                "sp_IslemLoglariListele • AFTER INSERT/UPDATE/DELETE, CANCEL_RESTORE ve INSTEAD OF DELETE Arşiv Kayıtları"));

            VintageTheme.StyleGroupBox(grpFiltre);
            VintageTheme.StyleInputControls(grpFiltre);
            VintageTheme.StyleGrid(dgvLoglar, fillColumns: true);
            VintageTheme.StyleButton(btnListele, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnTemizle, VintageButtonKind.SecondaryBrass);
        }

        private void LoadLogs()
        {
            try
            {
                object tablo = cmbTabloAdi.SelectedIndex <= 0 ? (object)DBNull.Value : cmbTabloAdi.Text;
                object tur = cmbIslemTuru.SelectedIndex <= 0 ? (object)DBNull.Value : cmbIslemTuru.Text;

                dgvLoglar.DataSource = SqlHelper.ExecuteDataTable(
                    "sp_IslemLoglariListele",
                    SqlHelper.Param("@TabloAdi", tablo),
                    SqlHelper.Param("@IslemTuru", tur),
                    SqlHelper.Param("@KayitSayisi", (int)nudKayitSayisi.Value));
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            LoadLogs();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            cmbTabloAdi.SelectedIndex = 0;
            cmbIslemTuru.SelectedIndex = 0;
            nudKayitSayisi.Value = 200;
            LoadLogs();
        }
    }
}
