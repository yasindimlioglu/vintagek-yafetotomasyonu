namespace VintageMagazaOtomasyonu.Forms
{
    partial class FrmMusteriler
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpForm;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtMusteriID;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblSehir;
        private System.Windows.Forms.TextBox txtSehir;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.CheckBox chkAktifMi;
        private System.Windows.Forms.CheckBox chkSadeceAktif;
        private System.Windows.Forms.Label lblFiltreSehir;
        private System.Windows.Forms.TextBox txtFiltreSehir;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnTriggerLoglari;
        private System.Windows.Forms.DataGridView dgvMusteriler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpForm = new System.Windows.Forms.GroupBox();
            this.btnTriggerLoglari = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.txtFiltreSehir = new System.Windows.Forms.TextBox();
            this.lblFiltreSehir = new System.Windows.Forms.Label();
            this.chkSadeceAktif = new System.Windows.Forms.CheckBox();
            this.chkAktifMi = new System.Windows.Forms.CheckBox();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtSehir = new System.Windows.Forms.TextBox();
            this.lblSehir = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtMusteriID = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            this.grpForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            this.SuspendLayout();

            this.grpForm.Controls.Add(this.btnTriggerLoglari);
            this.grpForm.Controls.Add(this.btnTemizle);
            this.grpForm.Controls.Add(this.btnSil);
            this.grpForm.Controls.Add(this.btnGuncelle);
            this.grpForm.Controls.Add(this.btnEkle);
            this.grpForm.Controls.Add(this.btnListele);
            this.grpForm.Controls.Add(this.txtFiltreSehir);
            this.grpForm.Controls.Add(this.lblFiltreSehir);
            this.grpForm.Controls.Add(this.chkSadeceAktif);
            this.grpForm.Controls.Add(this.chkAktifMi);
            this.grpForm.Controls.Add(this.txtAdres);
            this.grpForm.Controls.Add(this.lblAdres);
            this.grpForm.Controls.Add(this.txtSehir);
            this.grpForm.Controls.Add(this.lblSehir);
            this.grpForm.Controls.Add(this.txtEposta);
            this.grpForm.Controls.Add(this.lblEposta);
            this.grpForm.Controls.Add(this.txtTelefon);
            this.grpForm.Controls.Add(this.lblTelefon);
            this.grpForm.Controls.Add(this.txtSoyad);
            this.grpForm.Controls.Add(this.lblSoyad);
            this.grpForm.Controls.Add(this.txtAd);
            this.grpForm.Controls.Add(this.lblAd);
            this.grpForm.Controls.Add(this.txtMusteriID);
            this.grpForm.Controls.Add(this.lblId);
            this.grpForm.Location = new System.Drawing.Point(18, 86);
            this.grpForm.Size = new System.Drawing.Size(984, 198);
            this.grpForm.TabStop = false;
            this.grpForm.Text = "Müşteri Bilgileri";

            this.lblId.AutoSize = true; this.lblId.Location = new System.Drawing.Point(16, 30); this.lblId.Text = "ID:";
            this.txtMusteriID.Location = new System.Drawing.Point(96, 27); this.txtMusteriID.ReadOnly = true; this.txtMusteriID.Size = new System.Drawing.Size(70, 23);

            this.lblAd.AutoSize = true; this.lblAd.Location = new System.Drawing.Point(184, 30); this.lblAd.Text = "Ad:";
            this.txtAd.Location = new System.Drawing.Point(226, 27); this.txtAd.Size = new System.Drawing.Size(170, 23);

            this.lblSoyad.AutoSize = true; this.lblSoyad.Location = new System.Drawing.Point(416, 30); this.lblSoyad.Text = "Soyad:";
            this.txtSoyad.Location = new System.Drawing.Point(476, 27); this.txtSoyad.Size = new System.Drawing.Size(180, 23);

            this.lblTelefon.AutoSize = true; this.lblTelefon.Location = new System.Drawing.Point(676, 30); this.lblTelefon.Text = "Telefon:";
            this.txtTelefon.Location = new System.Drawing.Point(746, 27); this.txtTelefon.Size = new System.Drawing.Size(218, 23);

            this.lblEposta.AutoSize = true; this.lblEposta.Location = new System.Drawing.Point(16, 68); this.lblEposta.Text = "E-posta:";
            this.txtEposta.Location = new System.Drawing.Point(96, 65); this.txtEposta.Size = new System.Drawing.Size(240, 23);

            this.lblSehir.AutoSize = true; this.lblSehir.Location = new System.Drawing.Point(354, 68); this.lblSehir.Text = "Şehir:";
            this.txtSehir.Location = new System.Drawing.Point(410, 65); this.txtSehir.Size = new System.Drawing.Size(150, 23);

            this.lblAdres.AutoSize = true; this.lblAdres.Location = new System.Drawing.Point(576, 68); this.lblAdres.Text = "Adres:";
            this.txtAdres.Location = new System.Drawing.Point(634, 65); this.txtAdres.Size = new System.Drawing.Size(330, 23);

            this.chkAktifMi.AutoSize = true; this.chkAktifMi.Checked = true; this.chkAktifMi.Location = new System.Drawing.Point(16, 106); this.chkAktifMi.Text = "Aktif Müşteri";
            this.chkSadeceAktif.AutoSize = true; this.chkSadeceAktif.Location = new System.Drawing.Point(150, 106); this.chkSadeceAktif.Text = "Yalnızca Aktifleri Listele";
            this.lblFiltreSehir.AutoSize = true; this.lblFiltreSehir.Location = new System.Drawing.Point(354, 106); this.lblFiltreSehir.Text = "Şehir Filtresi:";
            this.txtFiltreSehir.Location = new System.Drawing.Point(454, 103); this.txtFiltreSehir.Size = new System.Drawing.Size(160, 23);

            this.btnListele.Location = new System.Drawing.Point(16, 146); this.btnListele.Size = new System.Drawing.Size(116, 34); this.btnListele.Text = "Listele"; this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            this.btnEkle.Location = new System.Drawing.Point(144, 146); this.btnEkle.Size = new System.Drawing.Size(116, 34); this.btnEkle.Text = "Ekle"; this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            this.btnGuncelle.Location = new System.Drawing.Point(272, 146); this.btnGuncelle.Size = new System.Drawing.Size(116, 34); this.btnGuncelle.Text = "Güncelle"; this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.btnSil.Location = new System.Drawing.Point(400, 146); this.btnSil.Size = new System.Drawing.Size(116, 34); this.btnSil.Text = "Sil"; this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            this.btnTemizle.Location = new System.Drawing.Point(528, 146); this.btnTemizle.Size = new System.Drawing.Size(116, 34); this.btnTemizle.Text = "Temizle"; this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.btnTriggerLoglari.Location = new System.Drawing.Point(752, 146); this.btnTriggerLoglari.Size = new System.Drawing.Size(212, 34); this.btnTriggerLoglari.Text = "Müşteri Trigger Loglarını Gör"; this.btnTriggerLoglari.Click += new System.EventHandler(this.btnTriggerLoglari_Click);

            this.dgvMusteriler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMusteriler.Location = new System.Drawing.Point(18, 296);
            this.dgvMusteriler.Size = new System.Drawing.Size(984, 300);
            this.dgvMusteriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMusteriler_CellClick);

            this.ClientSize = new System.Drawing.Size(1020, 614);
            this.Controls.Add(this.dgvMusteriler);
            this.Controls.Add(this.grpForm);
            this.Name = "FrmMusteriler";
            this.Text = "Müşteri Yönetimi";
            this.grpForm.ResumeLayout(false);
            this.grpForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
