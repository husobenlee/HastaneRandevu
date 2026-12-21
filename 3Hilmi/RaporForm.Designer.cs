namespace HastaneRandevu
{
    partial class RaporForm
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
            this.lblRapor = new System.Windows.Forms.Label();
            this.lstRapor = new System.Windows.Forms.ListBox();
            this.btnYenile = new System.Windows.Forms.Button();
            this.lblIptaller = new System.Windows.Forms.Label();
            this.lstIptaller = new System.Windows.Forms.ListBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.lstSonuc = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            //
            // lblRapor
            //
            this.lblRapor.AutoSize = true;
            this.lblRapor.Location = new System.Drawing.Point(12, 12);
            this.lblRapor.Name = "lblRapor";
            this.lblRapor.Text = "Raporlar:";
            //
            // lstRapor
            //
            this.lstRapor.FormattingEnabled = true;
            this.lstRapor.HorizontalScrollbar = true;
            this.lstRapor.ItemHeight = 15;
            this.lstRapor.Location = new System.Drawing.Point(12, 32);
            this.lstRapor.Name = "lstRapor";
            this.lstRapor.Size = new System.Drawing.Size(430, 319);
            this.lstRapor.TabIndex = 0;
            //
            // btnYenile
            //
            this.btnYenile.Location = new System.Drawing.Point(12, 358);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(430, 30);
            this.btnYenile.TabIndex = 1;
            this.btnYenile.Text = "Raporları Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            //
            // lblIptaller
            //
            this.lblIptaller.AutoSize = true;
            this.lblIptaller.Location = new System.Drawing.Point(12, 398);
            this.lblIptaller.Name = "lblIptaller";
            this.lblIptaller.Text = "Canlı iptal bildirimleri (event):";
            //
            // lstIptaller
            //
            this.lstIptaller.FormattingEnabled = true;
            this.lstIptaller.HorizontalScrollbar = true;
            this.lstIptaller.ItemHeight = 15;
            this.lstIptaller.Location = new System.Drawing.Point(12, 418);
            this.lstIptaller.Name = "lstIptaller";
            this.lstIptaller.Size = new System.Drawing.Size(430, 79);
            this.lstIptaller.TabIndex = 2;
            //
            // lblAra
            //
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(460, 12);
            this.lblAra.Name = "lblAra";
            this.lblAra.Text = "Ara:";
            //
            // txtAra
            //
            this.txtAra.Location = new System.Drawing.Point(495, 9);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(200, 23);
            this.txtAra.TabIndex = 3;
            //
            // cmbTur
            //
            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTur.Location = new System.Drawing.Point(705, 9);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Size = new System.Drawing.Size(120, 23);
            this.cmbTur.TabIndex = 4;
            //
            // btnAra
            //
            this.btnAra.Location = new System.Drawing.Point(835, 8);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(55, 25);
            this.btnAra.TabIndex = 5;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            //
            // lstSonuc
            //
            this.lstSonuc.FormattingEnabled = true;
            this.lstSonuc.HorizontalScrollbar = true;
            this.lstSonuc.ItemHeight = 15;
            this.lstSonuc.Location = new System.Drawing.Point(460, 42);
            this.lstSonuc.Name = "lstSonuc";
            this.lstSonuc.Size = new System.Drawing.Size(430, 454);
            this.lstSonuc.TabIndex = 6;
            //
            // RaporForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(905, 510);
            this.Controls.Add(this.lblRapor);
            this.Controls.Add(this.lstRapor);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.lblIptaller);
            this.Controls.Add(this.lstIptaller);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.cmbTur);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.lstSonuc);
            this.Name = "RaporForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modül 3 - Arama ve Raporlama";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.RaporForm_FormClosed);
            this.Load += new System.EventHandler(this.RaporForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblRapor;
        private System.Windows.Forms.ListBox lstRapor;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Label lblIptaller;
        private System.Windows.Forms.ListBox lstIptaller;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.ListBox lstSonuc;
    }
}
