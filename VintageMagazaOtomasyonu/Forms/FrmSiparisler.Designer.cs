namespace VintageMagazaOtomasyonu.Forms
{
    partial class FrmSiparisler
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpForm;
        private System.Windows.Forms.TextBox txtSiparisID, txtSiparisKodu, txtAdres, txtNotlar;
        private System.Windows.Forms.ComboBox cmbMusteri, cmbOdeme, cmbDurum, cmbFiltreDurum;
        private System.Windows.Forms.DateTimePicker dtpSiparisTarihi;
        private System.Windows.Forms.Label lblId, lblKod, lblMusteri, lblTarih, lblOdeme, lblDurum, lblAdres, lblNotlar, lblFiltre;
        private System.Windows.Forms.Button btnListele, btnEkle, btnGuncelle, btnSil, btnTemizle, btnTriggerLoglari;
        private System.Windows.Forms.DataGridView dgvSiparisler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpForm = new System.Windows.Forms.GroupBox();
            this.lblId = new System.Windows.Forms.Label(); this.txtSiparisID = new System.Windows.Forms.TextBox();
            this.lblKod = new System.Windows.Forms.Label(); this.txtSiparisKodu = new System.Windows.Forms.TextBox();
            this.lblMusteri = new System.Windows.Forms.Label(); this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.lblTarih = new System.Windows.Forms.Label(); this.dtpSiparisTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblOdeme = new System.Windows.Forms.Label(); this.cmbOdeme = new System.Windows.Forms.ComboBox();
            this.lblDurum = new System.Windows.Forms.Label(); this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblAdres = new System.Windows.Forms.Label(); this.txtAdres = new System.Windows.Forms.TextBox();
            this.lblNotlar = new System.Windows.Forms.Label(); this.txtNotlar = new System.Windows.Forms.TextBox();
            this.lblFiltre = new System.Windows.Forms.Label(); this.cmbFiltreDurum = new System.Windows.Forms.ComboBox();
            this.btnListele = new System.Windows.Forms.Button(); this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button(); this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button(); this.btnTriggerLoglari = new System.Windows.Forms.Button();
            this.dgvSiparisler = new System.Windows.Forms.DataGridView();

            this.grpForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).BeginInit();
            this.SuspendLayout();

            this.grpForm.Location = new System.Drawing.Point(18, 86);
            this.grpForm.Size = new System.Drawing.Size(1024, 214);
            this.grpForm.TabStop = false;
            this.grpForm.Text = "Sipariş Başlık Bilgileri";

            this.lblId.AutoSize = true; this.lblId.Location = new System.Drawing.Point(16, 30); this.lblId.Text = "ID:";
            this.txtSiparisID.Location = new System.Drawing.Point(110, 27); this.txtSiparisID.ReadOnly = true; this.txtSiparisID.Size = new System.Drawing.Size(65, 23);

            this.lblKod.AutoSize = true; this.lblKod.Location = new System.Drawing.Point(190, 30); this.lblKod.Text = "Sipariş Kodu:";
            this.txtSiparisKodu.Location = new System.Drawing.Point(288, 27); this.txtSiparisKodu.Size = new System.Drawing.Size(150, 23);

            this.lblMusteri.AutoSize = true; this.lblMusteri.Location = new System.Drawing.Point(456, 30); this.lblMusteri.Text = "Müşteri:";
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.Location = new System.Drawing.Point(524, 27); this.cmbMusteri.Size = new System.Drawing.Size(260, 24);

            this.lblTarih.AutoSize = true; this.lblTarih.Location = new System.Drawing.Point(800, 30); this.lblTarih.Text = "Tarih:";
            this.dtpSiparisTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSiparisTarihi.Location = new System.Drawing.Point(850, 27); this.dtpSiparisTarihi.Size = new System.Drawing.Size(154, 23);

            this.lblOdeme.AutoSize = true; this.lblOdeme.Location = new System.Drawing.Point(16, 68); this.lblOdeme.Text = "Ödeme:";
            this.cmbOdeme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdeme.Items.AddRange(new object[] { "Kredi Kartı", "Nakit", "Havale/EFT", "Kapıda Ödeme" });
            this.cmbOdeme.Location = new System.Drawing.Point(110, 65); this.cmbOdeme.Size = new System.Drawing.Size(160, 24);

            this.lblDurum.AutoSize = true; this.lblDurum.Location = new System.Drawing.Point(288, 68); this.lblDurum.Text = "Sipariş Durumu:";
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Items.AddRange(new object[] { "Hazırlanıyor", "Kargolandı", "Teslim Edildi", "İptal Edildi" });
            this.cmbDurum.Location = new System.Drawing.Point(406, 65); this.cmbDurum.Size = new System.Drawing.Size(160, 24);

            this.lblAdres.AutoSize = true; this.lblAdres.Location = new System.Drawing.Point(584, 68); this.lblAdres.Text = "Teslimat Adresi:";
            this.txtAdres.Location = new System.Drawing.Point(700, 65); this.txtAdres.Size = new System.Drawing.Size(304, 23);

            this.lblNotlar.AutoSize = true; this.lblNotlar.Location = new System.Drawing.Point(16, 106); this.lblNotlar.Text = "Notlar:";
            this.txtNotlar.Location = new System.Drawing.Point(110, 103); this.txtNotlar.Size = new System.Drawing.Size(550, 23);

            this.lblFiltre.AutoSize = true; this.lblFiltre.Location = new System.Drawing.Point(680, 106); this.lblFiltre.Text = "Durum Filtresi:";
            this.cmbFiltreDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltreDurum.Items.AddRange(new object[] { "Tümü", "Hazırlanıyor", "Kargolandı", "Teslim Edildi", "İptal Edildi" });
            this.cmbFiltreDurum.Location = new System.Drawing.Point(790, 103); this.cmbFiltreDurum.Size = new System.Drawing.Size(214, 24);

            this.btnListele.Location = new System.Drawing.Point(16, 152); this.btnListele.Size = new System.Drawing.Size(120, 36); this.btnListele.Text = "Listele"; this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            this.btnEkle.Location = new System.Drawing.Point(148, 152); this.btnEkle.Size = new System.Drawing.Size(120, 36); this.btnEkle.Text = "Ekle"; this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            this.btnGuncelle.Location = new System.Drawing.Point(280, 152); this.btnGuncelle.Size = new System.Drawing.Size(120, 36); this.btnGuncelle.Text = "Güncelle"; this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.btnSil.Location = new System.Drawing.Point(412, 152); this.btnSil.Size = new System.Drawing.Size(120, 36); this.btnSil.Text = "Sil"; this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            this.btnTemizle.Location = new System.Drawing.Point(544, 152); this.btnTemizle.Size = new System.Drawing.Size(120, 36); this.btnTemizle.Text = "Temizle"; this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.btnTriggerLoglari.Location = new System.Drawing.Point(764, 152); this.btnTriggerLoglari.Size = new System.Drawing.Size(240, 36); this.btnTriggerLoglari.Text = "Sipariş Trigger Loglarını Gör"; this.btnTriggerLoglari.Click += new System.EventHandler(this.btnTriggerLoglari_Click);

            this.grpForm.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblId, txtSiparisID, lblKod, txtSiparisKodu, lblMusteri, cmbMusteri, lblTarih, dtpSiparisTarihi,
                lblOdeme, cmbOdeme, lblDurum, cmbDurum, lblAdres, txtAdres, lblNotlar, txtNotlar, lblFiltre, cmbFiltreDurum,
                btnListele, btnEkle, btnGuncelle, btnSil, btnTemizle, btnTriggerLoglari
            });

            this.dgvSiparisler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSiparisler.Location = new System.Drawing.Point(18, 312);
            this.dgvSiparisler.Size = new System.Drawing.Size(1024, 300);
            this.dgvSiparisler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSiparisler_CellClick);

            this.ClientSize = new System.Drawing.Size(1060, 630);
            this.Controls.Add(this.dgvSiparisler);
            this.Controls.Add(this.grpForm);
            this.Name = "FrmSiparisler";
            this.Text = "Sipariş Yönetimi";
            this.grpForm.ResumeLayout(false);
            this.grpForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
