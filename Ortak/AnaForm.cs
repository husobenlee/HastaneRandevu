namespace HastaneRandevu
{
    // ORTAK: üç modülü açan ana menü
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void btnHastaKayit_Click(object sender, EventArgs e)
        {
            new HastaForm().Show();
        }

        private void btnRandevu_Click(object sender, EventArgs e)
        {
            new RandevuForm().Show();
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            new RaporForm().Show();
        }
    }
}
