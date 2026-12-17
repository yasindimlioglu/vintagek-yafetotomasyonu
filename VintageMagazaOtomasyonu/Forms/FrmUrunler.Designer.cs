namespace VintageMagazaOtomasyonu.Forms
{
    partial class FrmUrunler
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpForm;
        private System.Windows.Forms.TextBox txtUrunID, txtUrunKodu, txtUrunAdi, txtMarka, txtBeden, txtRenk, txtMateryal, txtAlisFiyati, txtSatisFiyati, txtAciklama;
        private System.Windows.Forms.ComboBox cmbKategori, cmbTedarikci, cmbDonem, cmbKondisyon, cmbDurum, cmbFiltreDurum;
        private System.Windows.Forms.NumericUpDown nudStok;
        private System.Windows.Forms.Label lblId, lblKod, lblAd, lblKat, lblTed, lblMarka, lblBeden, lblDonem, lblRenk, lblMat, lblKond, lblAlis, lblSatis, lblStok, lblDurum, lblAciklama, lblFiltre, lblArsivBilgi;
        private System.Windows.Forms.Button btnListele, btnEkle, btnGuncelle, btnSil, btnTemizle, btnTriggerLoglari;
        private System.Windows.Forms.DataGridView dgvUrunler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpForm = new System.Windows.Forms.GroupBox();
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
            this.btnTemizle = new System.Windows.Forms.Button(); this.btnTriggerLoglari = new System.Windows.Forms.Button();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();

            this.grpForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            this.SuspendLayout();

            this.grpForm.Location = new System.Drawing.Point(18, 84);
            this.grpForm.Size = new System.Drawing.Size(1124, 272);
            this.grpForm.TabStop = false;
            this.grpForm.Text = "Vintage Ürün Bilgileri";

            // Row 1
            this.lblId.AutoSize = true; this.lblId.Location = new System.Drawing.Point(14, 28); this.lblId.Text = "ID:";
            this.txtUrunID.Location = new System.Drawing.Point(96, 25); this.txtUrunID.ReadOnly = true; this.txtUrunID.Size = new System.Drawing.Size(60, 23);

            this.lblKod.AutoSize = true; this.lblKod.Location = new System.Drawing.Point(170, 28); this.lblKod.Text = "Ürün Kodu:";
            this.txtUrunKodu.Location = new System.Drawing.Point(254, 25); this.txtUrunKodu.Size = new System.Drawing.Size(130, 23);

            this.lblAd.AutoSize = true; this.lblAd.Location = new System.Drawing.Point(398, 28); this.lblAd.Text = "Ürün Adı:";
            this.txtUrunAdi.Location = new System.Drawing.Point(472, 25); this.txtUrunAdi.Size = new System.Drawing.Size(320, 23);

            this.lblMarka.AutoSize = true; this.lblMarka.Location = new System.Drawing.Point(808, 28); this.lblMarka.Text = "Marka:";
            this.txtMarka.Location = new System.Drawing.Point(864, 25); this.txtMarka.Size = new System.Drawing.Size(240, 23);

            // Row 2
            this.lblKat.AutoSize = true; this.lblKat.Location = new System.Drawing.Point(14, 64); this.lblKat.Text = "Kategori:";
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.Location = new System.Drawing.Point(96, 61); this.cmbKategori.Size = new System.Drawing.Size(210, 24);

            this.lblTed.AutoSize = true; this.lblTed.Location = new System.Drawing.Point(320, 64); this.lblTed.Text = "Tedarikçi:";
            this.cmbTedarikci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTedarikci.Location = new System.Drawing.Point(394, 61); this.cmbTedarikci.Size = new System.Drawing.Size(240, 24);

            this.lblDonem.AutoSize = true; this.lblDonem.Location = new System.Drawing.Point(650, 64); this.lblDonem.Text = "Dönem:";
            this.cmbDonem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDonem.Items.AddRange(new object[] { "60'lar", "70'ler", "80'ler", "90'lar", "Y2K", "2010'lar", "Diğer" });
            this.cmbDonem.Location = new System.Drawing.Point(714, 61); this.cmbDonem.Size = new System.Drawing.Size(130, 24);

            this.lblBeden.AutoSize = true; this.lblBeden.Location = new System.Drawing.Point(860, 64); this.lblBeden.Text = "Beden:";
            this.txtBeden.Location = new System.Drawing.Point(920, 61); this.txtBeden.Size = new System.Drawing.Size(184, 23);

            // Row 3
            this.lblRenk.AutoSize = true; this.lblRenk.Location = new System.Drawing.Point(14, 100); this.lblRenk.Text = "Renk:";
            this.txtRenk.Location = new System.Drawing.Point(96, 97); this.txtRenk.Size = new System.Drawing.Size(150, 23);

            this.lblMat.AutoSize = true; this.lblMat.Location = new System.Drawing.Point(260, 100); this.lblMat.Text = "Materyal:";
            this.txtMateryal.Location = new System.Drawing.Point(334, 97); this.txtMateryal.Size = new System.Drawing.Size(200, 23);

            this.lblKond.AutoSize = true; this.lblKond.Location = new System.Drawing.Point(550, 100); this.lblKond.Text = "Kondisyon:";
            this.cmbKondisyon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKondisyon.Items.AddRange(new object[] { "Kusursuz (Deadstock)", "Çok İyi", "İyi", "Hafif Kusurlu" });
            this.cmbKondisyon.Location = new System.Drawing.Point(634, 97); this.cmbKondisyon.Size = new System.Drawing.Size(210, 24);

            this.lblDurum.AutoSize = true; this.lblDurum.Location = new System.Drawing.Point(860, 100); this.lblDurum.Text = "Durum:";
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Items.AddRange(new object[] { "Satışta", "Satıldı", "Rezerve", "Arşivde" });
            this.cmbDurum.Location = new System.Drawing.Point(920, 97); this.cmbDurum.Size = new System.Drawing.Size(184, 24);

            // Row 4
            this.lblAlis.AutoSize = true; this.lblAlis.Location = new System.Drawing.Point(14, 136); this.lblAlis.Text = "Alış Fiyatı:";
            this.txtAlisFiyati.Location = new System.Drawing.Point(96, 133); this.txtAlisFiyati.Size = new System.Drawing.Size(110, 23);

            this.lblSatis.AutoSize = true; this.lblSatis.Location = new System.Drawing.Point(222, 136); this.lblSatis.Text = "Satış Fiyatı:";
            this.txtSatisFiyati.Location = new System.Drawing.Point(310, 133); this.txtSatisFiyati.Size = new System.Drawing.Size(110, 23);

            this.lblStok.AutoSize = true; this.lblStok.Location = new System.Drawing.Point(436, 136); this.lblStok.Text = "Stok:";
            this.nudStok.Location = new System.Drawing.Point(482, 133); this.nudStok.Maximum = 1000; this.nudStok.Minimum = 0; this.nudStok.Value = 1; this.nudStok.Size = new System.Drawing.Size(70, 23);

            this.lblAciklama.AutoSize = true; this.lblAciklama.Location = new System.Drawing.Point(568, 136); this.lblAciklama.Text = "Açıklama:";
            this.txtAciklama.Location = new System.Drawing.Point(642, 133); this.txtAciklama.Size = new System.Drawing.Size(462, 23);

            // Row 5 (Filter & Status Info)
            this.lblFiltre.AutoSize = true; this.lblFiltre.Location = new System.Drawing.Point(14, 176); this.lblFiltre.Text = "Listeleme Filtresi:";
            this.cmbFiltreDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltreDurum.Items.AddRange(new object[] { "Tümü", "Satışta", "Satıldı", "Rezerve", "Arşivde" });
            this.cmbFiltreDurum.Location = new System.Drawing.Point(140, 173); this.cmbFiltreDurum.Size = new System.Drawing.Size(160, 24);

            this.lblArsivBilgi.AutoSize = true; this.lblArsivBilgi.Location = new System.Drawing.Point(324, 176);
            this.lblArsivBilgi.Text = "Seçili ürün arşiv bilgisi burada görüntülenir.";

            // Buttons Row
            this.btnListele.Location = new System.Drawing.Point(14, 218); this.btnListele.Size = new System.Drawing.Size(120, 36); this.btnListele.Text = "Listele"; this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            this.btnEkle.Location = new System.Drawing.Point(146, 218); this.btnEkle.Size = new System.Drawing.Size(120, 36); this.btnEkle.Text = "Ekle"; this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            this.btnGuncelle.Location = new System.Drawing.Point(278, 218); this.btnGuncelle.Size = new System.Drawing.Size(120, 36); this.btnGuncelle.Text = "Güncelle"; this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.btnSil.Location = new System.Drawing.Point(410, 218); this.btnSil.Size = new System.Drawing.Size(160, 36); this.btnSil.Text = "Sil / Arşive Çek"; this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            this.btnTemizle.Location = new System.Drawing.Point(582, 218); this.btnTemizle.Size = new System.Drawing.Size(120, 36); this.btnTemizle.Text = "Temizle"; this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.btnTriggerLoglari.Location = new System.Drawing.Point(864, 218); this.btnTriggerLoglari.Size = new System.Drawing.Size(240, 36); this.btnTriggerLoglari.Text = "Ürün Arşiv & Trigger Loglarını Gör"; this.btnTriggerLoglari.Click += new System.EventHandler(this.btnTriggerLoglari_Click);

            this.grpForm.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblId, txtUrunID, lblKod, txtUrunKodu, lblAd, txtUrunAdi, lblMarka, txtMarka,
                lblKat, cmbKategori, lblTed, cmbTedarikci, lblDonem, cmbDonem, lblBeden, txtBeden,
                lblRenk, txtRenk, lblMat, txtMateryal, lblKond, cmbKondisyon, lblDurum, cmbDurum,
                lblAlis, txtAlisFiyati, lblSatis, txtSatisFiyati, lblStok, nudStok, lblAciklama, txtAciklama,
                lblFiltre, cmbFiltreDurum, lblArsivBilgi,
                btnListele, btnEkle, btnGuncelle, btnSil, btnTemizle, btnTriggerLoglari
            });

            this.dgvUrunler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUrunler.Location = new System.Drawing.Point(18, 368);
            this.dgvUrunler.Size = new System.Drawing.Size(1124, 304);
            this.dgvUrunler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUrunler_CellClick);

            this.ClientSize = new System.Drawing.Size(1160, 690);
            this.Controls.Add(this.dgvUrunler);
            this.Controls.Add(this.grpForm);
            this.Name = "FrmUrunler";
            this.Text = "Ürün Kataloğu Yönetimi";
            this.grpForm.ResumeLayout(false);
            this.grpForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
