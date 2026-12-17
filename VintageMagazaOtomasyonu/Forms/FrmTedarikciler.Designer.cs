namespace VintageMagazaOtomasyonu.Forms
{
    partial class FrmTedarikciler
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpForm;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtTedarikciID;
        private System.Windows.Forms.Label lblFirma;
        private System.Windows.Forms.TextBox txtFirmaAdi;
        private System.Windows.Forms.Label lblYetkili;
        private System.Windows.Forms.TextBox txtYetkiliKisi;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblSehir;
        private System.Windows.Forms.TextBox txtSehir;
        private System.Windows.Forms.Label lblTuru;
        private System.Windows.Forms.ComboBox cmbTedarikTuru;
        private System.Windows.Forms.CheckBox chkAktifMi;
        private System.Windows.Forms.CheckBox chkSadeceAktif;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgvTedarikciler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpForm = new System.Windows.Forms.GroupBox();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.chkSadeceAktif = new System.Windows.Forms.CheckBox();
            this.chkAktifMi = new System.Windows.Forms.CheckBox();
            this.cmbTedarikTuru = new System.Windows.Forms.ComboBox();
            this.lblTuru = new System.Windows.Forms.Label();
            this.txtSehir = new System.Windows.Forms.TextBox();
            this.lblSehir = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtYetkiliKisi = new System.Windows.Forms.TextBox();
            this.lblYetkili = new System.Windows.Forms.Label();
            this.txtFirmaAdi = new System.Windows.Forms.TextBox();
            this.lblFirma = new System.Windows.Forms.Label();
            this.txtTedarikciID = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.dgvTedarikciler = new System.Windows.Forms.DataGridView();
            this.grpForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTedarikciler)).BeginInit();
            this.SuspendLayout();

            this.grpForm.Controls.Add(this.btnTemizle);
            this.grpForm.Controls.Add(this.btnSil);
            this.grpForm.Controls.Add(this.btnGuncelle);
            this.grpForm.Controls.Add(this.btnEkle);
            this.grpForm.Controls.Add(this.btnListele);
            this.grpForm.Controls.Add(this.chkSadeceAktif);
            this.grpForm.Controls.Add(this.chkAktifMi);
            this.grpForm.Controls.Add(this.cmbTedarikTuru);
            this.grpForm.Controls.Add(this.lblTuru);
            this.grpForm.Controls.Add(this.txtSehir);
            this.grpForm.Controls.Add(this.lblSehir);
            this.grpForm.Controls.Add(this.txtEposta);
            this.grpForm.Controls.Add(this.lblEposta);
            this.grpForm.Controls.Add(this.txtTelefon);
            this.grpForm.Controls.Add(this.lblTelefon);
            this.grpForm.Controls.Add(this.txtYetkiliKisi);
            this.grpForm.Controls.Add(this.lblYetkili);
            this.grpForm.Controls.Add(this.txtFirmaAdi);
            this.grpForm.Controls.Add(this.lblFirma);
            this.grpForm.Controls.Add(this.txtTedarikciID);
            this.grpForm.Controls.Add(this.lblId);
            this.grpForm.Location = new System.Drawing.Point(18, 86);
            this.grpForm.Size = new System.Drawing.Size(964, 190);
            this.grpForm.TabStop = false;
            this.grpForm.Text = "Tedarikçi Bilgileri";

            this.lblId.AutoSize = true; this.lblId.Location = new System.Drawing.Point(16, 30); this.lblId.Text = "ID:";
            this.txtTedarikciID.Location = new System.Drawing.Point(110, 27); this.txtTedarikciID.ReadOnly = true; this.txtTedarikciID.Size = new System.Drawing.Size(70, 23);

            this.lblFirma.AutoSize = true; this.lblFirma.Location = new System.Drawing.Point(200, 30); this.lblFirma.Text = "Firma Adı:";
            this.txtFirmaAdi.Location = new System.Drawing.Point(290, 27); this.txtFirmaAdi.Size = new System.Drawing.Size(270, 23);

            this.lblYetkili.AutoSize = true; this.lblYetkili.Location = new System.Drawing.Point(580, 30); this.lblYetkili.Text = "Yetkili Kişi:";
            this.txtYetkiliKisi.Location = new System.Drawing.Point(676, 27); this.txtYetkiliKisi.Size = new System.Drawing.Size(266, 23);

            this.lblTelefon.AutoSize = true; this.lblTelefon.Location = new System.Drawing.Point(16, 68); this.lblTelefon.Text = "Telefon:";
            this.txtTelefon.Location = new System.Drawing.Point(110, 65); this.txtTelefon.Size = new System.Drawing.Size(170, 23);

            this.lblEposta.AutoSize = true; this.lblEposta.Location = new System.Drawing.Point(300, 68); this.lblEposta.Text = "E-posta:";
            this.txtEposta.Location = new System.Drawing.Point(376, 65); this.txtEposta.Size = new System.Drawing.Size(240, 23);

            this.lblSehir.AutoSize = true; this.lblSehir.Location = new System.Drawing.Point(634, 68); this.lblSehir.Text = "Şehir:";
            this.txtSehir.Location = new System.Drawing.Point(690, 65); this.txtSehir.Size = new System.Drawing.Size(252, 23);

            this.lblTuru.AutoSize = true; this.lblTuru.Location = new System.Drawing.Point(16, 106); this.lblTuru.Text = "Tedarik Türü:";
            this.cmbTedarikTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTedarikTuru.Items.AddRange(new object[] { "Koleksiyoner", "İkinci El Toptancı", "Bireysel Satıcı", "Müzayede" });
            this.cmbTedarikTuru.Location = new System.Drawing.Point(110, 103); this.cmbTedarikTuru.Size = new System.Drawing.Size(200, 24);

            this.chkAktifMi.AutoSize = true; this.chkAktifMi.Checked = true; this.chkAktifMi.Location = new System.Drawing.Point(336, 105); this.chkAktifMi.Text = "Aktif Tedarikçi";
            this.chkSadeceAktif.AutoSize = true; this.chkSadeceAktif.Location = new System.Drawing.Point(476, 105); this.chkSadeceAktif.Text = "Yalnızca Aktifleri Listele";

            this.btnListele.Location = new System.Drawing.Point(16, 142); this.btnListele.Size = new System.Drawing.Size(120, 34); this.btnListele.Text = "Listele"; this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            this.btnEkle.Location = new System.Drawing.Point(148, 142); this.btnEkle.Size = new System.Drawing.Size(120, 34); this.btnEkle.Text = "Ekle"; this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            this.btnGuncelle.Location = new System.Drawing.Point(280, 142); this.btnGuncelle.Size = new System.Drawing.Size(120, 34); this.btnGuncelle.Text = "Güncelle"; this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.btnSil.Location = new System.Drawing.Point(412, 142); this.btnSil.Size = new System.Drawing.Size(120, 34); this.btnSil.Text = "Sil"; this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            this.btnTemizle.Location = new System.Drawing.Point(544, 142); this.btnTemizle.Size = new System.Drawing.Size(120, 34); this.btnTemizle.Text = "Temizle"; this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.dgvTedarikciler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTedarikciler.Location = new System.Drawing.Point(18, 288);
            this.dgvTedarikciler.Size = new System.Drawing.Size(964, 300);
            this.dgvTedarikciler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTedarikciler_CellClick);

            this.ClientSize = new System.Drawing.Size(1000, 606);
            this.Controls.Add(this.dgvTedarikciler);
            this.Controls.Add(this.grpForm);
            this.Name = "FrmTedarikciler";
            this.Text = "Tedarikçi Yönetimi";
            this.grpForm.ResumeLayout(false);
            this.grpForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTedarikciler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
