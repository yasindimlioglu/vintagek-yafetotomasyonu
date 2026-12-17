namespace VintageMagazaOtomasyonu.Forms
{
    partial class FrmSatislar
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpForm;
        private System.Windows.Forms.TextBox txtSatisID, txtBirimFiyat, txtIndirim;
        private System.Windows.Forms.ComboBox cmbSiparis, cmbUrun;
        private System.Windows.Forms.NumericUpDown nudAdet;
        private System.Windows.Forms.DateTimePicker dtpSatisTarihi;
        private System.Windows.Forms.Label lblId, lblSiparis, lblUrun, lblAdet, lblFiyat, lblIndirim, lblTarih, lblUrunDurumBilgi;
        private System.Windows.Forms.Button btnListele, btnEkle, btnGuncelle, btnSil, btnTemizle, btnTriggerLoglari;
        private System.Windows.Forms.DataGridView dgvSatislar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpForm = new System.Windows.Forms.GroupBox();
            this.lblId = new System.Windows.Forms.Label(); this.txtSatisID = new System.Windows.Forms.TextBox();
            this.lblSiparis = new System.Windows.Forms.Label(); this.cmbSiparis = new System.Windows.Forms.ComboBox();
            this.lblUrun = new System.Windows.Forms.Label(); this.cmbUrun = new System.Windows.Forms.ComboBox();
            this.lblAdet = new System.Windows.Forms.Label(); this.nudAdet = new System.Windows.Forms.NumericUpDown();
            this.lblFiyat = new System.Windows.Forms.Label(); this.txtBirimFiyat = new System.Windows.Forms.TextBox();
            this.lblIndirim = new System.Windows.Forms.Label(); this.txtIndirim = new System.Windows.Forms.TextBox();
            this.lblTarih = new System.Windows.Forms.Label(); this.dtpSatisTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblUrunDurumBilgi = new System.Windows.Forms.Label();
            this.btnListele = new System.Windows.Forms.Button(); this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button(); this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button(); this.btnTriggerLoglari = new System.Windows.Forms.Button();
            this.dgvSatislar = new System.Windows.Forms.DataGridView();

            this.grpForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).BeginInit();
            this.SuspendLayout();

            this.grpForm.Location = new System.Drawing.Point(18, 86);
            this.grpForm.Size = new System.Drawing.Size(1044, 214);
            this.grpForm.TabStop = false;
            this.grpForm.Text = "Satış Kalemi Bilgileri";

            this.lblId.AutoSize = true; this.lblId.Location = new System.Drawing.Point(16, 30); this.lblId.Text = "Satış ID:";
            this.txtSatisID.Location = new System.Drawing.Point(100, 27); this.txtSatisID.ReadOnly = true; this.txtSatisID.Size = new System.Drawing.Size(70, 23);

            this.lblSiparis.AutoSize = true; this.lblSiparis.Location = new System.Drawing.Point(188, 30); this.lblSiparis.Text = "Sipariş:";
            this.cmbSiparis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSiparis.Location = new System.Drawing.Point(252, 27); this.cmbSiparis.Size = new System.Drawing.Size(340, 24);

            this.lblUrun.AutoSize = true; this.lblUrun.Location = new System.Drawing.Point(610, 30); this.lblUrun.Text = "Ürün:";
            this.cmbUrun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrun.Location = new System.Drawing.Point(660, 27); this.cmbUrun.Size = new System.Drawing.Size(366, 24);
            this.cmbUrun.SelectedIndexChanged += new System.EventHandler(this.cmbUrun_SelectedIndexChanged);

            this.lblAdet.AutoSize = true; this.lblAdet.Location = new System.Drawing.Point(16, 68); this.lblAdet.Text = "Adet:";
            this.nudAdet.Location = new System.Drawing.Point(100, 65); this.nudAdet.Minimum = 1; this.nudAdet.Maximum = 100; this.nudAdet.Value = 1; this.nudAdet.Size = new System.Drawing.Size(70, 23);

            this.lblFiyat.AutoSize = true; this.lblFiyat.Location = new System.Drawing.Point(188, 68); this.lblFiyat.Text = "Birim Fiyat (TL):";
            this.txtBirimFiyat.Location = new System.Drawing.Point(306, 65); this.txtBirimFiyat.Size = new System.Drawing.Size(120, 23);

            this.lblIndirim.AutoSize = true; this.lblIndirim.Location = new System.Drawing.Point(444, 68); this.lblIndirim.Text = "İndirim (TL):";
            this.txtIndirim.Location = new System.Drawing.Point(538, 65); this.txtIndirim.Size = new System.Drawing.Size(110, 23); this.txtIndirim.Text = "0";

            this.lblTarih.AutoSize = true; this.lblTarih.Location = new System.Drawing.Point(668, 68); this.lblTarih.Text = "Satış Tarihi:";
            this.dtpSatisTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSatisTarihi.Location = new System.Drawing.Point(758, 65); this.dtpSatisTarihi.Size = new System.Drawing.Size(150, 23);

            this.lblUrunDurumBilgi.AutoSize = true;
            this.lblUrunDurumBilgi.Location = new System.Drawing.Point(16, 108);
            this.lblUrunDurumBilgi.Text = "Seçili ürün stok durumu burada görüntülenir.";

            this.btnListele.Location = new System.Drawing.Point(16, 152); this.btnListele.Size = new System.Drawing.Size(120, 36); this.btnListele.Text = "Listele"; this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            this.btnEkle.Location = new System.Drawing.Point(148, 152); this.btnEkle.Size = new System.Drawing.Size(120, 36); this.btnEkle.Text = "Ekle"; this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            this.btnGuncelle.Location = new System.Drawing.Point(280, 152); this.btnGuncelle.Size = new System.Drawing.Size(120, 36); this.btnGuncelle.Text = "Güncelle"; this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.btnSil.Location = new System.Drawing.Point(412, 152); this.btnSil.Size = new System.Drawing.Size(120, 36); this.btnSil.Text = "Sil"; this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            this.btnTemizle.Location = new System.Drawing.Point(544, 152); this.btnTemizle.Size = new System.Drawing.Size(120, 36); this.btnTemizle.Text = "Temizle"; this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.btnTriggerLoglari.Location = new System.Drawing.Point(786, 152); this.btnTriggerLoglari.Size = new System.Drawing.Size(240, 36); this.btnTriggerLoglari.Text = "Satış Trigger Loglarını Gör"; this.btnTriggerLoglari.Click += new System.EventHandler(this.btnTriggerLoglari_Click);

            this.grpForm.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblId, txtSatisID, lblSiparis, cmbSiparis, lblUrun, cmbUrun,
                lblAdet, nudAdet, lblFiyat, txtBirimFiyat, lblIndirim, txtIndirim, lblTarih, dtpSatisTarihi,
                lblUrunDurumBilgi, btnListele, btnEkle, btnGuncelle, btnSil, btnTemizle, btnTriggerLoglari
            });

            this.dgvSatislar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSatislar.Location = new System.Drawing.Point(18, 312);
            this.dgvSatislar.Size = new System.Drawing.Size(1044, 300);
            this.dgvSatislar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSatislar_CellClick);

            this.ClientSize = new System.Drawing.Size(1080, 630);
            this.Controls.Add(this.dgvSatislar);
            this.Controls.Add(this.grpForm);
            this.Name = "FrmSatislar";
            this.Text = "Satış Yönetimi";
            this.grpForm.ResumeLayout(false);
            this.grpForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
