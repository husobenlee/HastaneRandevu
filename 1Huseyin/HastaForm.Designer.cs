namespace HastaneRandevu
{
    partial class HastaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTc = new System.Windows.Forms.Label();
            this.txtTc = new System.Windows.Forms.TextBox();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblDogumYili = new System.Windows.Forms.Label();
            this.txtDogumYili = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.rbSgk = new System.Windows.Forms.RadioButton();
            this.rbOzel = new System.Windows.Forms.RadioButton();
            this.lblKapsam = new System.Windows.Forms.Label();
            this.txtKapsam = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.lstHastalar = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            //
            // lblTc
            //
            this.lblTc.AutoSize = true;
            this.lblTc.Location = new System.Drawing.Point(12, 15);
            this.lblTc.Name = "lblTc";
            this.lblTc.Text = "TC No:";
            //
            // txtTc
            //
            this.txtTc.Location = new System.Drawing.Point(110, 12);
            this.txtTc.Name = "txtTc";
            this.txtTc.Size = new System.Drawing.Size(200, 23);
            this.txtTc.TabIndex = 0;
            //
            // lblAdSoyad
            //
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Location = new System.Drawing.Point(12, 50);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Text = "Ad Soyad:";
            //
            // txtAdSoyad
            //
            this.txtAdSoyad.Location = new System.Drawing.Point(110, 47);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(200, 23);
            this.txtAdSoyad.TabIndex = 1;
            //
            // lblDogumYili
            //
            this.lblDogumYili.AutoSize = true;
            this.lblDogumYili.Location = new System.Drawing.Point(12, 85);
            this.lblDogumYili.Name = "lblDogumYili";
            this.lblDogumYili.Text = "Doğum Yılı:";
            //
            // txtDogumYili
            //
            this.txtDogumYili.Location = new System.Drawing.Point(110, 82);
            this.txtDogumYili.Name = "txtDogumYili";
            this.txtDogumYili.Size = new System.Drawing.Size(200, 23);
            this.txtDogumYili.TabIndex = 2;
            //
            // lblTelefon
            //
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(12, 120);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Text = "Telefon:";
            //
            // txtTelefon
            //
            this.txtTelefon.Location = new System.Drawing.Point(110, 117);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(200, 23);
            this.txtTelefon.TabIndex = 3;
            //
            // rbSgk
            //
            this.rbSgk.AutoSize = true;
            this.rbSgk.Checked = true;
            this.rbSgk.Location = new System.Drawing.Point(110, 150);
            this.rbSgk.Name = "rbSgk";
            this.rbSgk.TabIndex = 4;
            this.rbSgk.TabStop = true;
            this.rbSgk.Text = "SGK";
            //
            // rbOzel
            //
            this.rbOzel.AutoSize = true;
            this.rbOzel.Location = new System.Drawing.Point(180, 150);
            this.rbOzel.Name = "rbOzel";
            this.rbOzel.TabIndex = 5;
            this.rbOzel.Text = "Özel Sigortalı";
            //
            // lblKapsam
            //
            this.lblKapsam.AutoSize = true;
            this.lblKapsam.Location = new System.Drawing.Point(12, 185);
            this.lblKapsam.Name = "lblKapsam";
            this.lblKapsam.Text = "Kapsam (%):";
            //
            // txtKapsam
            //
            this.txtKapsam.Location = new System.Drawing.Point(110, 182);
            this.txtKapsam.Name = "txtKapsam";
            this.txtKapsam.Size = new System.Drawing.Size(200, 23);
            this.txtKapsam.TabIndex = 6;
            //
            // btnEkle
            //
            this.btnEkle.Location = new System.Drawing.Point(12, 220);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(95, 32);
            this.btnEkle.TabIndex = 7;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            //
            // btnGuncelle
            //
            this.btnGuncelle.Location = new System.Drawing.Point(113, 220);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(95, 32);
            this.btnGuncelle.TabIndex = 8;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            //
            // btnSil
            //
            this.btnSil.Location = new System.Drawing.Point(214, 220);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(95, 32);
            this.btnSil.TabIndex = 9;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // lstHastalar
            //
            this.lstHastalar.FormattingEnabled = true;
            this.lstHastalar.HorizontalScrollbar = true;
            this.lstHastalar.ItemHeight = 15;
            this.lstHastalar.Location = new System.Drawing.Point(330, 12);
            this.lstHastalar.Name = "lstHastalar";
            this.lstHastalar.Size = new System.Drawing.Size(600, 244);
            this.lstHastalar.TabIndex = 10;
            this.lstHastalar.SelectedIndexChanged += new System.EventHandler(this.lstHastalar_SelectedIndexChanged);
            //
            // HastaForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 270);
            this.Controls.Add(this.lblTc);
            this.Controls.Add(this.txtTc);
            this.Controls.Add(this.lblAdSoyad);
            this.Controls.Add(this.txtAdSoyad);
            this.Controls.Add(this.lblDogumYili);
            this.Controls.Add(this.txtDogumYili);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.rbSgk);
            this.Controls.Add(this.rbOzel);
            this.Controls.Add(this.lblKapsam);
            this.Controls.Add(this.txtKapsam);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.lstHastalar);
            this.Name = "HastaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modül 1 - Hasta Kayıt";
            this.Load += new System.EventHandler(this.HastaForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTc;
        private System.Windows.Forms.TextBox txtTc;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblDogumYili;
        private System.Windows.Forms.TextBox txtDogumYili;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.RadioButton rbSgk;
        private System.Windows.Forms.RadioButton rbOzel;
        private System.Windows.Forms.Label lblKapsam;
        private System.Windows.Forms.TextBox txtKapsam;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.ListBox lstHastalar;
    }
}
