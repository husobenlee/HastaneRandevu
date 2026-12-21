namespace HastaneRandevu
{
    partial class RandevuForm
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
            this.lblHasta = new System.Windows.Forms.Label();
            this.cmbHasta = new System.Windows.Forms.ComboBox();
            this.lblDoktor = new System.Windows.Forms.Label();
            this.cmbDoktor = new System.Windows.Forms.ComboBox();
            this.lblTarih = new System.Windows.Forms.Label();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.lblSaat = new System.Windows.Forms.Label();
            this.cmbSaat = new System.Windows.Forms.ComboBox();
            this.lblBildirim = new System.Windows.Forms.Label();
            this.cmbBildirim = new System.Windows.Forms.ComboBox();
            this.btnRandevuAl = new System.Windows.Forms.Button();
            this.lstRandevular = new System.Windows.Forms.ListBox();
            this.btnIptal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblHasta
            //
            this.lblHasta.AutoSize = true;
            this.lblHasta.Location = new System.Drawing.Point(12, 15);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Text = "Hasta:";
            //
            // cmbHasta
            //
            this.cmbHasta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHasta.DropDownWidth = 500;
            this.cmbHasta.Location = new System.Drawing.Point(100, 12);
            this.cmbHasta.Name = "cmbHasta";
            this.cmbHasta.Size = new System.Drawing.Size(250, 23);
            this.cmbHasta.TabIndex = 0;
            this.cmbHasta.DropDown += new System.EventHandler(this.cmbHasta_DropDown);
            //
            // lblDoktor
            //
            this.lblDoktor.AutoSize = true;
            this.lblDoktor.Location = new System.Drawing.Point(12, 50);
            this.lblDoktor.Name = "lblDoktor";
            this.lblDoktor.Text = "Doktor:";
            //
            // cmbDoktor
            //
            this.cmbDoktor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoktor.Location = new System.Drawing.Point(100, 47);
            this.cmbDoktor.Name = "cmbDoktor";
            this.cmbDoktor.Size = new System.Drawing.Size(250, 23);
            this.cmbDoktor.TabIndex = 1;
            //
            // lblTarih
            //
            this.lblTarih.AutoSize = true;
            this.lblTarih.Location = new System.Drawing.Point(12, 85);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Text = "Tarih:";
            //
            // dtpTarih
            //
            this.dtpTarih.Location = new System.Drawing.Point(100, 82);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(250, 23);
            this.dtpTarih.TabIndex = 2;
            //
            // lblSaat
            //
            this.lblSaat.AutoSize = true;
            this.lblSaat.Location = new System.Drawing.Point(12, 120);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Text = "Saat:";
            //
            // cmbSaat
            //
            this.cmbSaat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSaat.Location = new System.Drawing.Point(100, 117);
            this.cmbSaat.Name = "cmbSaat";
            this.cmbSaat.Size = new System.Drawing.Size(250, 23);
            this.cmbSaat.TabIndex = 3;
            //
            // lblBildirim
            //
            this.lblBildirim.AutoSize = true;
            this.lblBildirim.Location = new System.Drawing.Point(12, 155);
            this.lblBildirim.Name = "lblBildirim";
            this.lblBildirim.Text = "Bildirim:";
            //
            // cmbBildirim
            //
            this.cmbBildirim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBildirim.Location = new System.Drawing.Point(100, 152);
            this.cmbBildirim.Name = "cmbBildirim";
            this.cmbBildirim.Size = new System.Drawing.Size(250, 23);
            this.cmbBildirim.TabIndex = 4;
            this.cmbBildirim.SelectedIndexChanged += new System.EventHandler(this.cmbBildirim_SelectedIndexChanged);
            //
            // btnRandevuAl
            //
            this.btnRandevuAl.Location = new System.Drawing.Point(12, 190);
            this.btnRandevuAl.Name = "btnRandevuAl";
            this.btnRandevuAl.Size = new System.Drawing.Size(338, 35);
            this.btnRandevuAl.TabIndex = 5;
            this.btnRandevuAl.Text = "Randevu Al";
            this.btnRandevuAl.UseVisualStyleBackColor = true;
            this.btnRandevuAl.Click += new System.EventHandler(this.btnRandevuAl_Click);
            //
            // lstRandevular
            //
            this.lstRandevular.FormattingEnabled = true;
            this.lstRandevular.HorizontalScrollbar = true;
            this.lstRandevular.ItemHeight = 15;
            this.lstRandevular.Location = new System.Drawing.Point(365, 12);
            this.lstRandevular.Name = "lstRandevular";
            this.lstRandevular.Size = new System.Drawing.Size(520, 259);
            this.lstRandevular.TabIndex = 6;
            //
            // btnIptal
            //
            this.btnIptal.Location = new System.Drawing.Point(365, 280);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(520, 35);
            this.btnIptal.TabIndex = 7;
            this.btnIptal.Text = "Seçili Randevuyu İptal Et";
            this.btnIptal.UseVisualStyleBackColor = true;
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            //
            // RandevuForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 330);
            this.Controls.Add(this.lblHasta);
            this.Controls.Add(this.cmbHasta);
            this.Controls.Add(this.lblDoktor);
            this.Controls.Add(this.cmbDoktor);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.lblSaat);
            this.Controls.Add(this.cmbSaat);
            this.Controls.Add(this.lblBildirim);
            this.Controls.Add(this.cmbBildirim);
            this.Controls.Add(this.btnRandevuAl);
            this.Controls.Add(this.lstRandevular);
            this.Controls.Add(this.btnIptal);
            this.Name = "RandevuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modül 2 - Randevu İşlemleri";
            this.Load += new System.EventHandler(this.RandevuForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.ComboBox cmbHasta;
        private System.Windows.Forms.Label lblDoktor;
        private System.Windows.Forms.ComboBox cmbDoktor;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.ComboBox cmbSaat;
        private System.Windows.Forms.Label lblBildirim;
        private System.Windows.Forms.ComboBox cmbBildirim;
        private System.Windows.Forms.Button btnRandevuAl;
        private System.Windows.Forms.ListBox lstRandevular;
        private System.Windows.Forms.Button btnIptal;
    }
}
