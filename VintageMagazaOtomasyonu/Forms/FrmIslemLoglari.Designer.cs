namespace VintageMagazaOtomasyonu.Forms
{
    partial class FrmIslemLoglari
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpFiltre;
        private System.Windows.Forms.Label lblTablo, lblTur, lblAdet;
        private System.Windows.Forms.ComboBox cmbTabloAdi, cmbIslemTuru;
        private System.Windows.Forms.NumericUpDown nudKayitSayisi;
        private System.Windows.Forms.Button btnListele, btnTemizle;
        private System.Windows.Forms.DataGridView dgvLoglar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpFiltre = new System.Windows.Forms.GroupBox();
            this.lblTablo = new System.Windows.Forms.Label();
            this.cmbTabloAdi = new System.Windows.Forms.ComboBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.cmbIslemTuru = new System.Windows.Forms.ComboBox();
            this.lblAdet = new System.Windows.Forms.Label();
            this.nudKayitSayisi = new System.Windows.Forms.NumericUpDown();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.dgvLoglar = new System.Windows.Forms.DataGridView();

            this.grpFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKayitSayisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).BeginInit();
            this.SuspendLayout();

            this.grpFiltre.Location = new System.Drawing.Point(18, 86);
            this.grpFiltre.Size = new System.Drawing.Size(1024, 82);
            this.grpFiltre.TabStop = false;
            this.grpFiltre.Text = "Trigger Kayıt Filtresi";

            this.lblTablo.AutoSize = true; this.lblTablo.Location = new System.Drawing.Point(16, 34); this.lblTablo.Text = "Tablo Adı:";
            this.cmbTabloAdi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTabloAdi.Items.AddRange(new object[] { "Tümü", "Urunler", "Satislar", "Siparisler", "Musteriler" });
            this.cmbTabloAdi.Location = new System.Drawing.Point(94, 31); this.cmbTabloAdi.Size = new System.Drawing.Size(160, 24);

            this.lblTur.AutoSize = true; this.lblTur.Location = new System.Drawing.Point(272, 34); this.lblTur.Text = "İşlem Türü:";
            this.cmbIslemTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIslemTuru.Items.AddRange(new object[] { "Tümü", "INSERT", "UPDATE", "DELETE", "ARCHIVE", "CANCEL_RESTORE" });
            this.cmbIslemTuru.Location = new System.Drawing.Point(356, 31); this.cmbIslemTuru.Size = new System.Drawing.Size(170, 24);

            this.lblAdet.AutoSize = true; this.lblAdet.Location = new System.Drawing.Point(546, 34); this.lblAdet.Text = "Kayıt Limiti:";
            this.nudKayitSayisi.Location = new System.Drawing.Point(634, 31); this.nudKayitSayisi.Minimum = 10; this.nudKayitSayisi.Maximum = 1000; this.nudKayitSayisi.Value = 200; this.nudKayitSayisi.Size = new System.Drawing.Size(80, 23);

            this.btnListele.Location = new System.Drawing.Point(740, 26); this.btnListele.Size = new System.Drawing.Size(130, 34); this.btnListele.Text = "Logları Listele";
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);

            this.btnTemizle.Location = new System.Drawing.Point(882, 26); this.btnTemizle.Size = new System.Drawing.Size(124, 34); this.btnTemizle.Text = "Sıfırla";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.grpFiltre.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblTablo, cmbTabloAdi, lblTur, cmbIslemTuru, lblAdet, nudKayitSayisi, btnListele, btnTemizle
            });

            this.dgvLoglar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLoglar.Location = new System.Drawing.Point(18, 180);
            this.dgvLoglar.Size = new System.Drawing.Size(1024, 420);

            this.ClientSize = new System.Drawing.Size(1060, 620);
            this.Controls.Add(this.dgvLoglar);
            this.Controls.Add(this.grpFiltre);
            this.Name = "FrmIslemLoglari";
            this.Text = "Trigger İşlem Logları";
            this.grpFiltre.ResumeLayout(false);
            this.grpFiltre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKayitSayisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
