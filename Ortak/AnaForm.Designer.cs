namespace HastaneRandevu
{
    partial class AnaForm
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
            btnHastaKayit = new Button();
            btnRandevu = new Button();
            btnRapor = new Button();
            SuspendLayout();
            // 
            // btnHastaKayit
            // 
            btnHastaKayit.Location = new Point(12, 12);
            btnHastaKayit.Name = "btnHastaKayit";
            btnHastaKayit.Size = new Size(300, 50);
            btnHastaKayit.TabIndex = 0;
            btnHastaKayit.Text = "Hasta Kayıt";
            btnHastaKayit.UseVisualStyleBackColor = true;
            btnHastaKayit.Click += btnHastaKayit_Click;
            // 
            // btnRandevu
            // 
            btnRandevu.Location = new Point(12, 72);
            btnRandevu.Name = "btnRandevu";
            btnRandevu.Size = new Size(300, 50);
            btnRandevu.TabIndex = 1;
            btnRandevu.Text = "Randevu İşlemleri";
            btnRandevu.UseVisualStyleBackColor = true;
            btnRandevu.Click += btnRandevu_Click;
            // 
            // btnRapor
            // 
            btnRapor.Location = new Point(12, 132);
            btnRapor.Name = "btnRapor";
            btnRapor.Size = new Size(300, 50);
            btnRapor.TabIndex = 2;
            btnRapor.Text = "Arama ve Raporlama";
            btnRapor.UseVisualStyleBackColor = true;
            btnRapor.Click += btnRapor_Click;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(325, 195);
            Controls.Add(btnHastaKayit);
            Controls.Add(btnRandevu);
            Controls.Add(btnRapor);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hastane Randevu Sistemi";
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnHastaKayit;
        private System.Windows.Forms.Button btnRandevu;
        private System.Windows.Forms.Button btnRapor;
    }
}
