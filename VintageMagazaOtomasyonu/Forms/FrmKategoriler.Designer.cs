namespace VintageMagazaOtomasyonu.Forms
{
    partial class FrmKategoriler
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpForm;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtKategoriID;
        private System.Windows.Forms.Label lblAdi;
        private System.Windows.Forms.TextBox txtKategoriAdi;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.CheckBox chkAktifMi;
        private System.Windows.Forms.CheckBox chkSadeceAktif;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgvKategoriler;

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
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtKategoriAdi = new System.Windows.Forms.TextBox();
            this.lblAdi = new System.Windows.Forms.Label();
            this.txtKategoriID = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.dgvKategoriler = new System.Windows.Forms.DataGridView();
            this.grpForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).BeginInit();
            this.SuspendLayout();

            this.grpForm.Controls.Add(this.btnTemizle);
            this.grpForm.Controls.Add(this.btnSil);
            this.grpForm.Controls.Add(this.btnGuncelle);
            this.grpForm.Controls.Add(this.btnEkle);
            this.grpForm.Controls.Add(this.btnListele);
            this.grpForm.Controls.Add(this.chkSadeceAktif);
            this.grpForm.Controls.Add(this.chkAktifMi);
            this.grpForm.Controls.Add(this.txtAciklama);
            this.grpForm.Controls.Add(this.lblAciklama);
            this.grpForm.Controls.Add(this.txtKategoriAdi);
            this.grpForm.Controls.Add(this.lblAdi);
            this.grpForm.Controls.Add(this.txtKategoriID);
            this.grpForm.Controls.Add(this.lblId);
            this.grpForm.Location = new System.Drawing.Point(18, 86);
            this.grpForm.Name = "grpForm";
            this.grpForm.Size = new System.Drawing.Size(884, 152);
            this.grpForm.TabIndex = 0;
            this.grpForm.TabStop = false;
            this.grpForm.Text = "Kategori Bilgileri";

            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(16, 30);
            this.lblId.Text = "Kategori ID:";

            this.txtKategoriID.Location = new System.Drawing.Point(110, 27);
            this.txtKategoriID.ReadOnly = true;
            this.txtKategoriID.Size = new System.Drawing.Size(80, 23);

            this.lblAdi.AutoSize = true;
            this.lblAdi.Location = new System.Drawing.Point(210, 30);
            this.lblAdi.Text = "Kategori Adı:";

            this.txtKategoriAdi.Location = new System.Drawing.Point(312, 27);
            this.txtKategoriAdi.Size = new System.Drawing.Size(260, 23);

            this.chkAktifMi.AutoSize = true;
            this.chkAktifMi.Checked = true;
            this.chkAktifMi.Location = new System.Drawing.Point(600, 29);
            this.chkAktifMi.Text = "Aktif";

            this.chkSadeceAktif.AutoSize = true;
            this.chkSadeceAktif.Location = new System.Drawing.Point(685, 29);
            this.chkSadeceAktif.Text = "Yalnızca Aktifleri Listele";

            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new System.Drawing.Point(16, 68);
            this.lblAciklama.Text = "Açıklama:";

            this.txtAciklama.Location = new System.Drawing.Point(110, 65);
            this.txtAciklama.Size = new System.Drawing.Size(752, 23);

            this.btnListele.Location = new System.Drawing.Point(16, 104);
            this.btnListele.Size = new System.Drawing.Size(120, 34);
            this.btnListele.Text = "Listele";
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            this.btnEkle.Location = new System.Drawing.Point(148, 104);
            this.btnEkle.Size = new System.Drawing.Size(120, 34);
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnGuncelle.Location = new System.Drawing.Point(280, 104);
            this.btnGuncelle.Size = new System.Drawing.Size(120, 34);
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.Location = new System.Drawing.Point(412, 104);
            this.btnSil.Size = new System.Drawing.Size(120, 34);
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnTemizle.Location = new System.Drawing.Point(544, 104);
            this.btnTemizle.Size = new System.Drawing.Size(120, 34);
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.dgvKategoriler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKategoriler.Location = new System.Drawing.Point(18, 250);
            this.dgvKategoriler.Name = "dgvKategoriler";
            this.dgvKategoriler.Size = new System.Drawing.Size(884, 300);
            this.dgvKategoriler.TabIndex = 1;
            this.dgvKategoriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKategoriler_CellClick);

            this.ClientSize = new System.Drawing.Size(920, 568);
            this.Controls.Add(this.dgvKategoriler);
            this.Controls.Add(this.grpForm);
            this.Name = "FrmKategoriler";
            this.Text = "Kategori Yönetimi";
            this.grpForm.ResumeLayout(false);
            this.grpForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
