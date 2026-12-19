namespace VintageMagazaOtomasyonu.Forms
{
    partial class FrmUrunler
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpForm;
        private System.Windows.Forms.Panel pnlOnizleme;
        private System.Windows.Forms.PictureBox picUrunOnizleme;
        private System.Windows.Forms.Label lblOnizlemeBaslik, lblOnizlemeKod, lblOnizlemeDurum;
        private System.Windows.Forms.TextBox txtUrunID, txtUrunKodu, txtUrunAdi, txtMarka, txtBeden, txtRenk, txtMateryal, txtAlisFiyati, txtSatisFiyati, txtAciklama;
        private System.Windows.Forms.ComboBox cmbKategori, cmbTedarikci, cmbDonem, cmbKondisyon, cmbDurum, cmbFiltreDurum;
        private System.Windows.Forms.NumericUpDown nudStok;
        private System.Windows.Forms.Label lblId, lblKod, lblAd, lblKat, lblTed, lblMarka, lblBeden, lblDonem, lblRenk, lblMat, lblKond, lblAlis, lblSatis, lblStok, lblDurum, lblAciklama, lblFiltre, lblArsivBilgi;
        private System.Windows.Forms.Button btnListele, btnEkle, btnGuncelle, btnSil, btnTemizle, btnGorunum, btnTriggerLoglari;
        private System.Windows.Forms.DataGridView dgvUrunler;
        private System.Windows.Forms.FlowLayoutPanel flpVitrin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpForm = new System.Windows.Forms.GroupBox();
            this.pnlOnizleme = new System.Windows.Forms.Panel();
            this.picUrunOnizleme = new System.Windows.Forms.PictureBox();
            this.lblOnizlemeBaslik = new System.Windows.Forms.Label();
            this.lblOnizlemeKod = new System.Windows.Forms.Label();
            this.lblOnizlemeDurum = new System.Windows.Forms.Label();

            this.lblId = new System.Windows.Forms.Label(); this.txtUrunID = new System.Windows.Forms.TextBox();
            this.lblKod = new System.Windows.Forms.Label(); this.txtUrunKodu = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label(); this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.lblKat = new System.Windows.Forms.Label(); this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblTed = new System.Windows.Forms.Label(); this.cmbTedarikci = new System.Windows.Forms.ComboBox();
            this.lblMarka = new System.Windows.Forms.Label(); this.txtMarka = new System.Windows.Forms.TextBox();
            this.lblBeden = new System.Windows.Forms.Label(); this.txtBeden = new System.Windows.Forms.TextBox();
            this.lblDonem = new System.Windows.Forms.Label(); this.cmbDonem = new System.Windows.Forms.ComboBox();
            this.lblRenk = new System.Windows.Forms.Label(); this.txtRenk = new System.Windows.Forms.TextBox();
            this.lblMat = new System.Windows.Forms.Label(); this.txtMateryal = new System.Windows.Forms.TextBox();
            this.lblKond = new System.Windows.Forms.Label(); this.cmbKondisyon = new System.Windows.Forms.ComboBox();
            this.lblAlis = new System.Windows.Forms.Label(); this.txtAlisFiyati = new System.Windows.Forms.TextBox();
            this.lblSatis = new System.Windows.Forms.Label(); this.txtSatisFiyati = new System.Windows.Forms.TextBox();
            this.lblStok = new System.Windows.Forms.Label(); this.nudStok = new System.Windows.Forms.NumericUpDown();
            this.lblDurum = new System.Windows.Forms.Label(); this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblAciklama = new System.Windows.Forms.Label(); this.txtAciklama = new System.Windows.Forms.TextBox();
            this.lblFiltre = new System.Windows.Forms.Label(); this.cmbFiltreDurum = new System.Windows.Forms.ComboBox();
            this.lblArsivBilgi = new System.Windows.Forms.Label();
            this.btnListele = new System.Windows.Forms.Button(); this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button(); this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button(); this.btnGorunum = new System.Windows.Forms.Button();
            this.btnTriggerLoglari = new System.Windows.Forms.Button();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.flpVitrin = new System.Windows.Forms.FlowLayoutPanel();

            this.grpForm.SuspendLayout();
            this.pnlOnizleme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUrunOnizleme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            this.SuspendLayout();

            // Sol Bilgi & CRUD Kartı
            this.grpForm.Location = new System.Drawing.Point(16, 82);
            this.grpForm.Size = new System.Drawing.Size(912, 266);
            this.grpForm.TabStop = false;
            this.grpForm.Text = "Vintage Ürün Bilgileri";

            // Row 1
            this.lblId.AutoSize = true; this.lblId.Location = new System.Drawing.Point(12, 28); this.lblId.Text = "ID:";
            this.txtUrunID.Location = new System.Drawing.Point(86, 25); this.txtUrunID.ReadOnly = true; this.txtUrunID.Size = new System.Drawing.Size(54, 23);

            this.lblKod.AutoSize = true; this.lblKod.Location = new System.Drawing.Point(150, 28); this.lblKod.Text = "Kod:";
            this.txtUrunKodu.Location = new System.Drawing.Point(190, 25); this.txtUrunKodu.Size = new System.Drawing.Size(116, 23);

            this.lblAd.AutoSize = true; this.lblAd.Location = new System.Drawing.Point(316, 28); this.lblAd.Text = "Ürün Adı:";
            this.txtUrunAdi.Location = new System.Drawing.Point(388, 25); this.txtUrunAdi.Size = new System.Drawing.Size(270, 23);

            this.lblMarka.AutoSize = true; this.lblMarka.Location = new System.Drawing.Point(670, 28); this.lblMarka.Text = "Marka:";
            this.txtMarka.Location = new System.Drawing.Point(726, 25); this.txtMarka.Size = new System.Drawing.Size(170, 23);

            // Row 2
            this.lblKat.AutoSize = true; this.lblKat.Location = new System.Drawing.Point(12, 62); this.lblKat.Text = "Kategori:";
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.Location = new System.Drawing.Point(86, 59); this.cmbKategori.Size = new System.Drawing.Size(176, 24);

            this.lblTed.AutoSize = true; this.lblTed.Location = new System.Drawing.Point(272, 62); this.lblTed.Text = "Tedarikçi:";
            this.cmbTedarikci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTedarikci.Location = new System.Drawing.Point(344, 59); this.cmbTedarikci.Size = new System.Drawing.Size(210, 24);

            this.lblDonem.AutoSize = true; this.lblDonem.Location = new System.Drawing.Point(564, 62); this.lblDonem.Text = "Dönem:";
            this.cmbDonem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDonem.Items.AddRange(new object[] { "60'lar", "70'ler", "80'ler", "90'lar", "Y2K", "2010'lar", "Diğer" });
            this.cmbDonem.Location = new System.Drawing.Point(622, 59); this.cmbDonem.Size = new System.Drawing.Size(102, 24);

            this.lblBeden.AutoSize = true; this.lblBeden.Location = new System.Drawing.Point(736, 62); this.lblBeden.Text = "Beden:";
            this.txtBeden.Location = new System.Drawing.Point(790, 59); this.txtBeden.Size = new System.Drawing.Size(106, 23);

            // Row 3
            this.lblRenk.AutoSize = true; this.lblRenk.Location = new System.Drawing.Point(12, 96); this.lblRenk.Text = "Renk:";
            this.txtRenk.Location = new System.Drawing.Point(86, 93); this.txtRenk.Size = new System.Drawing.Size(126, 23);

            this.lblMat.AutoSize = true; this.lblMat.Location = new System.Drawing.Point(222, 96); this.lblMat.Text = "Materyal:";
            this.txtMateryal.Location = new System.Drawing.Point(294, 93); this.txtMateryal.Size = new System.Drawing.Size(166, 23);

            this.lblKond.AutoSize = true; this.lblKond.Location = new System.Drawing.Point(470, 96); this.lblKond.Text = "Kondisyon:";
            this.cmbKondisyon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKondisyon.Items.AddRange(new object[] { "Kusursuz (Deadstock)", "Çok İyi", "İyi", "Hafif Kusurlu" });
            this.cmbKondisyon.Location = new System.Drawing.Point(550, 93); this.cmbKondisyon.Size = new System.Drawing.Size(160, 24);

            this.lblDurum.AutoSize = true; this.lblDurum.Location = new System.Drawing.Point(720, 96); this.lblDurum.Text = "Durum:";
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Items.AddRange(new object[] { "Satışta", "Satıldı", "Rezerve", "Arşivde" });
            this.cmbDurum.Location = new System.Drawing.Point(778, 93); this.cmbDurum.Size = new System.Drawing.Size(118, 24);

            // Row 4
            this.lblAlis.AutoSize = true; this.lblAlis.Location = new System.Drawing.Point(12, 130); this.lblAlis.Text = "Alış (₺):";
            this.txtAlisFiyati.Location = new System.Drawing.Point(86, 127); this.txtAlisFiyati.Size = new System.Drawing.Size(92, 23);

            this.lblSatis.AutoSize = true; this.lblSatis.Location = new System.Drawing.Point(188, 130); this.lblSatis.Text = "Satış (₺):";
            this.txtSatisFiyati.Location = new System.Drawing.Point(254, 127); this.txtSatisFiyati.Size = new System.Drawing.Size(92, 23);

            this.lblStok.AutoSize = true; this.lblStok.Location = new System.Drawing.Point(356, 130); this.lblStok.Text = "Stok:";
            this.nudStok.Location = new System.Drawing.Point(398, 127); this.nudStok.Maximum = 1000; this.nudStok.Minimum = 0; this.nudStok.Value = 1; this.nudStok.Size = new System.Drawing.Size(60, 23);

            this.lblAciklama.AutoSize = true; this.lblAciklama.Location = new System.Drawing.Point(470, 130); this.lblAciklama.Text = "Açıklama:";
            this.txtAciklama.Location = new System.Drawing.Point(542, 127); this.txtAciklama.Size = new System.Drawing.Size(354, 23);

            // Row 5 (Filter & Archive Info)
            this.lblFiltre.AutoSize = true; this.lblFiltre.Location = new System.Drawing.Point(12, 168); this.lblFiltre.Text = "Durum Filtresi:";
            this.cmbFiltreDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltreDurum.Items.AddRange(new object[] { "Tümü", "Satışta", "Satıldı", "Rezerve", "Arşivde" });
            this.cmbFiltreDurum.Location = new System.Drawing.Point(116, 165); this.cmbFiltreDurum.Size = new System.Drawing.Size(134, 24);

            this.lblArsivBilgi.AutoSize = true; this.lblArsivBilgi.Location = new System.Drawing.Point(268, 168);
            this.lblArsivBilgi.Text = "Seçili ürün arşiv bilgisi burada görüntülenir.";

            // Row 6 (Buttons)
            this.btnListele.Location = new System.Drawing.Point(12, 212); this.btnListele.Size = new System.Drawing.Size(92, 36); this.btnListele.Text = "Listele"; this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            this.btnEkle.Location = new System.Drawing.Point(112, 212); this.btnEkle.Size = new System.Drawing.Size(88, 36); this.btnEkle.Text = "Ekle"; this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            this.btnGuncelle.Location = new System.Drawing.Point(208, 212); this.btnGuncelle.Size = new System.Drawing.Size(96, 36); this.btnGuncelle.Text = "Güncelle"; this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.btnSil.Location = new System.Drawing.Point(312, 212); this.btnSil.Size = new System.Drawing.Size(134, 36); this.btnSil.Text = "Sil / Arşive Çek"; this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            this.btnTemizle.Location = new System.Drawing.Point(454, 212); this.btnTemizle.Size = new System.Drawing.Size(88, 36); this.btnTemizle.Text = "Temizle"; this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.btnGorunum.Location = new System.Drawing.Point(552, 212); this.btnGorunum.Size = new System.Drawing.Size(156, 36); this.btnGorunum.Text = "☰ Tablo Görünümü"; this.btnGorunum.Click += new System.EventHandler(this.btnGorunum_Click);
            this.btnTriggerLoglari.Location = new System.Drawing.Point(716, 212); this.btnTriggerLoglari.Size = new System.Drawing.Size(180, 36); this.btnTriggerLoglari.Text = "Arşiv && Trigger Logları"; this.btnTriggerLoglari.Click += new System.EventHandler(this.btnTriggerLoglari_Click);

            this.grpForm.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblId, txtUrunID, lblKod, txtUrunKodu, lblAd, txtUrunAdi, lblMarka, txtMarka,
                lblKat, cmbKategori, lblTed, cmbTedarikci, lblDonem, cmbDonem, lblBeden, txtBeden,
                lblRenk, txtRenk, lblMat, txtMateryal, lblKond, cmbKondisyon, lblDurum, cmbDurum,
                lblAlis, txtAlisFiyati, lblSatis, txtSatisFiyati, lblStok, nudStok, lblAciklama, txtAciklama,
                lblFiltre, cmbFiltreDurum, lblArsivBilgi,
                btnListele, btnEkle, btnGuncelle, btnSil, btnTemizle, btnGorunum, btnTriggerLoglari
            });

            // Sağ Seçili Ürün Görsel Önizleme Kartı
            this.pnlOnizleme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlOnizleme.Location = new System.Drawing.Point(940, 82);
            this.pnlOnizleme.Size = new System.Drawing.Size(204, 266);
            this.pnlOnizleme.Padding = new System.Windows.Forms.Padding(12, 16, 14, 12);

            this.lblOnizlemeBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOnizlemeBaslik.Height = 22;
            this.lblOnizlemeBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblOnizlemeBaslik.Text = "Ürün Görseli";

            this.lblOnizlemeDurum.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOnizlemeDurum.Height = 24;
            this.lblOnizlemeDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblOnizlemeDurum.Text = "Satışta";

            this.lblOnizlemeKod.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOnizlemeKod.Height = 22;
            this.lblOnizlemeKod.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblOnizlemeKod.Text = "VNT-90-001";

            this.picUrunOnizleme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOnizleme.Controls.Add(this.picUrunOnizleme);
            this.pnlOnizleme.Controls.Add(this.lblOnizlemeKod);
            this.pnlOnizleme.Controls.Add(this.lblOnizlemeDurum);
            this.pnlOnizleme.Controls.Add(this.lblOnizlemeBaslik);

            // Alt Alan: Görsel Vitrin (FlowLayoutPanel) + Görselli Tablo (DataGridView)
            this.flpVitrin.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flpVitrin.AutoScroll = true;
            this.flpVitrin.Location = new System.Drawing.Point(16, 358);
            this.flpVitrin.Size = new System.Drawing.Size(1128, 314);
            this.flpVitrin.Padding = new System.Windows.Forms.Padding(4);

            this.dgvUrunler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUrunler.Location = new System.Drawing.Point(16, 358);
            this.dgvUrunler.Size = new System.Drawing.Size(1128, 314);
            this.dgvUrunler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUrunler_CellClick);

            this.ClientSize = new System.Drawing.Size(1160, 690);
            this.Controls.Add(this.flpVitrin);
            this.Controls.Add(this.dgvUrunler);
            this.Controls.Add(this.pnlOnizleme);
            this.Controls.Add(this.grpForm);
            this.Name = "FrmUrunler";
            this.Text = "Ürün Kataloğu Yönetimi";
            this.grpForm.ResumeLayout(false);
            this.grpForm.PerformLayout();
            this.pnlOnizleme.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picUrunOnizleme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
