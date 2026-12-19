using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using VintageMagazaOtomasyonu.Data;
using VintageMagazaOtomasyonu.Theme;

namespace VintageMagazaOtomasyonu.Forms
{
    public partial class FrmUrunler : Form
    {
        private DataTable _currentData;
        private bool _isGalleryMode = true;
        private Panel _selectedCard;

        public FrmUrunler()
        {
            InitializeComponent();
            ApplyTheme();
            InitCombos();
            LoadLookups();
            LoadData();
            ApplyViewMode();
        }

        private void ApplyTheme()
        {
            Controls.Add(VintageTheme.CreateHeader(
                this,
                "Vintage Ürün Kataloğu (Görsel Vitrin & INSTEAD OF DELETE Arşiv)",
                "sp_UrunleriListele • sp_UrunEkle • sp_UrunGuncelle • sp_UrunSil (Silme -> Arşivde)"));

            VintageTheme.StyleGroupBox(grpForm);
            VintageTheme.StyleInputControls(grpForm);
            VintageTheme.StyleGrid(dgvUrunler);
            dgvUrunler.RowTemplate.Height = 58;

            VintageTheme.ApplyTornPaperCard(pnlOnizleme, drawTape: true, lighterWash: true);
            picUrunOnizleme.SizeMode = PictureBoxSizeMode.Zoom;
            picUrunOnizleme.BackColor = VintageTheme.CardLight;
            lblOnizlemeBaslik.Font = new Font("Georgia", 9.5f, FontStyle.Bold | FontStyle.Italic);
            lblOnizlemeBaslik.ForeColor = VintageTheme.Burgundy;
            lblOnizlemeBaslik.BackColor = Color.Transparent;
            lblOnizlemeKod.Font = new Font("Segoe UI Semibold", 9f);
            lblOnizlemeKod.ForeColor = VintageTheme.TextDark;
            lblOnizlemeKod.BackColor = Color.Transparent;
            lblOnizlemeDurum.Font = new Font("Segoe UI Semibold", 8.5f);
            lblOnizlemeDurum.ForeColor = VintageTheme.TextLight;
            lblOnizlemeDurum.BackColor = VintageTheme.Sage;

            flpVitrin.BackColor = VintageTheme.BgCanvas;
            VintageTheme.EnableDoubleBuffer(flpVitrin);

            VintageTheme.StyleButton(btnListele, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnEkle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnGuncelle, VintageButtonKind.PrimaryOlive);
            VintageTheme.StyleButton(btnSil, VintageButtonKind.DangerBurgundy);
            VintageTheme.StyleButton(btnTemizle, VintageButtonKind.SecondaryBrass);
            VintageTheme.StyleButton(btnGorunum, VintageButtonKind.SecondaryBrass);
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
                _currentData = SqlHelper.ExecuteDataTable(
                    "sp_UrunleriListele",
                    SqlHelper.Param("@Durum", durumFiltre));

                BindGridWithThumbnails(_currentData);
                BuildVisualGallery(_currentData);

                if (_currentData.Rows.Count > 0 && string.IsNullOrWhiteSpace(txtUrunID.Text))
                {
                    PopulateFormFromRow(_currentData.Rows[0]);
                }
            }
            catch (Exception ex)
            {
                VintageTheme.ShowError(ex.Message);
            }
        }

        private void BindGridWithThumbnails(DataTable source)
        {
            DataTable gridTable = source.Copy();
            if (!gridTable.Columns.Contains("Gorsel"))
            {
                gridTable.Columns.Add("Gorsel", typeof(Image));
                gridTable.Columns["Gorsel"].SetOrdinal(0);
            }

            foreach (DataRow r in gridTable.Rows)
            {
                string kod = Convert.ToString(r["UrunKodu"]);
                string kat = Convert.ToString(r["KategoriAdi"]);
                string ad = Convert.ToString(r["UrunAdi"]);
                r["Gorsel"] = VintageTheme.LoadProductImage(kod, kat, ad);
            }

            dgvUrunler.Columns.Clear();
            dgvUrunler.DataSource = gridTable;

            var imgCol = dgvUrunler.Columns["Gorsel"] as DataGridViewImageColumn;
            if (imgCol != null)
            {
                imgCol.HeaderText = "Görsel";
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.Width = 68;
            }

            if (dgvUrunler.Columns.Contains("KategoriID"))
                dgvUrunler.Columns["KategoriID"].Visible = false;
            if (dgvUrunler.Columns.Contains("TedarikciID"))
                dgvUrunler.Columns["TedarikciID"].Visible = false;

            foreach (DataGridViewRow row in dgvUrunler.Rows)
            {
                row.Height = 58;
            }
        }

        private void BuildVisualGallery(DataTable source)
        {
            flpVitrin.SuspendLayout();
            foreach (Control old in flpVitrin.Controls)
            {
                old.Dispose();
            }
            flpVitrin.Controls.Clear();
            _selectedCard = null;

            foreach (DataRow row in source.Rows)
            {
                Panel card = CreateProductGalleryCard(row);
                flpVitrin.Controls.Add(card);
            }

            flpVitrin.ResumeLayout(true);
        }

        private Color GetStatusBadgeColor(string durum)
        {
            if (durum == "Satışta") return VintageTheme.Sage;
            if (durum == "Arşivde") return VintageTheme.Burgundy;
            if (durum == "Rezerve") return VintageTheme.AntiqueBrass;
            return VintageTheme.GridHeaderBg; // Satıldı
        }

        private Panel CreateProductGalleryCard(DataRow row)
        {
            string kod = Convert.ToString(row["UrunKodu"]);
            string ad = Convert.ToString(row["UrunAdi"]);
            string kat = Convert.ToString(row["KategoriAdi"]);
            string donem = Convert.ToString(row["Donem"]);
            string beden = Convert.ToString(row["Beden"]);
            string durum = Convert.ToString(row["Durum"]);
            decimal fiyat = row["SatisFiyati"] == DBNull.Value ? 0 : Convert.ToDecimal(row["SatisFiyati"]);
            int stok = row["StokAdedi"] == DBNull.Value ? 0 : Convert.ToInt32(row["StokAdedi"]);

            var card = new Panel
            {
                Width = 210,
                Height = 258,
                Margin = new Padding(8),
                Padding = new Padding(10, 14, 12, 12),
                Cursor = Cursors.Hand,
                Tag = row
            };
            VintageTheme.ApplyTornPaperCard(card, drawTape: true, lighterWash: true);

            var lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 24,
                Text = string.Format("{0}  •  Stok: {1}", durum, stok),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Semibold", 8.5f),
                BackColor = GetStatusBadgeColor(durum),
                ForeColor = VintageTheme.TextLight,
                Cursor = Cursors.Hand
            };

            var lblMeta = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 22,
                Text = string.Format("{0} • Beden {1} • {2:N0} ₺", donem, beden, fiyat),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Semibold", 8.2f),
                ForeColor = VintageTheme.TextMuted,
                BackColor = Color.Transparent,
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            var lblName = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                Text = ad,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Georgia", 8.8f, FontStyle.Bold),
                ForeColor = VintageTheme.TextDark,
                BackColor = Color.Transparent,
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            var pic = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = VintageTheme.CardLight,
                Image = VintageTheme.LoadProductImage(kod, kat, ad),
                Cursor = Cursors.Hand
            };

            EventHandler selectHandler = (s, e) =>
            {
                SelectGalleryCard(card, row);
            };
            card.Click += selectHandler;
            pic.Click += selectHandler;
            lblName.Click += selectHandler;
            lblMeta.Click += selectHandler;
            lblStatus.Click += selectHandler;

            card.Controls.Add(pic);
            card.Controls.Add(lblName);
            card.Controls.Add(lblMeta);
            card.Controls.Add(lblStatus);
            return card;
        }

        private void SelectGalleryCard(Panel card, DataRow row)
        {
            if (_selectedCard != null)
            {
                _selectedCard.BorderStyle = BorderStyle.None;
            }
            _selectedCard = card;
            if (_selectedCard != null)
            {
                _selectedCard.BorderStyle = BorderStyle.FixedSingle;
            }
            PopulateFormFromRow(row);
        }

        private void PopulateFormFromRow(DataRow row)
        {
            string kod = Convert.ToString(row["UrunKodu"]);
            string ad = Convert.ToString(row["UrunAdi"]);
            string kat = Convert.ToString(row["KategoriAdi"]);
            string durum = Convert.ToString(row["Durum"]);

            txtUrunID.Text = Convert.ToString(row["UrunID"]);
            txtUrunKodu.Text = kod;
            txtUrunAdi.Text = ad;

            if (row["KategoriID"] != DBNull.Value)
                cmbKategori.SelectedValue = Convert.ToInt32(row["KategoriID"]);
            if (row["TedarikciID"] != DBNull.Value)
                cmbTedarikci.SelectedValue = Convert.ToInt32(row["TedarikciID"]);

            txtMarka.Text = Convert.ToString(row["Marka"]);
            txtBeden.Text = Convert.ToString(row["Beden"]);
            cmbDonem.Text = Convert.ToString(row["Donem"]);
            txtRenk.Text = Convert.ToString(row["Renk"]);
            txtMateryal.Text = Convert.ToString(row["Materyal"]);
            cmbKondisyon.Text = Convert.ToString(row["KondisyonDurumu"]);
            txtAlisFiyati.Text = Convert.ToString(row["AlisFiyati"]);
            txtSatisFiyati.Text = Convert.ToString(row["SatisFiyati"]);

            if (row["StokAdedi"] != DBNull.Value)
                nudStok.Value = Math.Max(0, Convert.ToInt32(row["StokAdedi"]));

            cmbDurum.Text = durum;
            txtAciklama.Text = Convert.ToString(row["Aciklama"]);

            string arsivTarihi = row["ArsivTarihi"] == DBNull.Value
                ? "Yok"
                : Convert.ToDateTime(row["ArsivTarihi"]).ToString("dd.MM.yyyy HH:mm");
            lblArsivBilgi.Text = string.Format("Durum: {0} | Arşiv Tarihi: {1}", durum, arsivTarihi);

            UpdatePreviewBox(kod, kat, ad, durum);
        }

        private void UpdatePreviewBox(string kod, string kat, string ad, string durum)
        {
            picUrunOnizleme.Image = VintageTheme.LoadProductImage(kod, kat, ad);
            lblOnizlemeKod.Text = string.IsNullOrWhiteSpace(kod) ? "Ürün Seçiniz" : kod;
            lblOnizlemeDurum.Text = string.IsNullOrWhiteSpace(durum) ? "—" : durum;
            lblOnizlemeDurum.BackColor = GetStatusBadgeColor(durum);
        }

        private void ApplyViewMode()
        {
            flpVitrin.Visible = _isGalleryMode;
            dgvUrunler.Visible = !_isGalleryMode;
            btnGorunum.Text = _isGalleryMode ? "☰ Tablo Görünümü" : "◫ Görsel Vitrin";
            if (_isGalleryMode)
                flpVitrin.BringToFront();
            else
                dgvUrunler.BringToFront();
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
            UpdatePreviewBox(null, null, null, "Satışta");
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

        private void btnGorunum_Click(object sender, EventArgs e)
        {
            _isGalleryMode = !_isGalleryMode;
            ApplyViewMode();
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
                VintageTheme.ShowError("Güncellemek için vitrinden veya tablodan bir ürün seçin.");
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
                VintageTheme.ShowError("Arşive çekmek (silmek) için bir ürün seçin.");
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
            if (e.RowIndex < 0 || _currentData == null || e.RowIndex >= _currentData.Rows.Count) return;
            var drv = dgvUrunler.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv != null)
            {
                PopulateFormFromRow(drv.Row);
            }
        }
    }
}
