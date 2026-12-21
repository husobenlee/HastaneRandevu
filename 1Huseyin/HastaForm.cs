namespace HastaneRandevu
{
    // MODÜL 1 - Hüseyin Benli
    public partial class HastaForm : Form
    {
        public HastaForm()
        {
            InitializeComponent();
        }

        private void HastaForm_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            Veri.Hastalar.Sirala();          // IComparable sayesinde ada göre sıralanır
            lstHastalar.Items.Clear();
            foreach (Hasta hasta in Veri.Hastalar)
                lstHastalar.Items.Add(hasta);  // ListBox, ToString() sonucunu gösterir
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDogumYili.Text, out int yil))
            {
                MessageBox.Show("Doğum yılı sayı olmalı.", "Hata");
                return;
            }

            try
            {
                Hasta hasta;
                if (rbSgk.Checked)
                {
                    hasta = new SgkHasta(txtTc.Text, txtAdSoyad.Text, yil, txtTelefon.Text);
                }
                else
                {
                    if (!int.TryParse(txtKapsam.Text, out int yuzde))
                    {
                        MessageBox.Show("Kapsam oranı sayı olmalı (örn. 80).", "Hata");
                        return;
                    }
                    hasta = new OzelSigortaliHasta(txtTc.Text, txtAdSoyad.Text, yil, txtTelefon.Text, yuzde / 100m);
                }

                Veri.Hastalar.Ekle(hasta);
                Listele();
            }
            catch (ArgumentException ex)     // property'lerdeki doğrulama hataları
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            Hasta secili = lstHastalar.SelectedItem as Hasta;
            if (secili == null)
            {
                MessageBox.Show("Listeden bir hasta seçin.", "Hata");
                return;
            }
            if (!int.TryParse(txtDogumYili.Text, out int yil))
            {
                MessageBox.Show("Doğum yılı sayı olmalı.", "Hata");
                return;
            }

            try
            {
                secili.TcNo = txtTc.Text;
                secili.AdSoyad = txtAdSoyad.Text;
                secili.DogumYili = yil;
                secili.Telefon = txtTelefon.Text;

                if (secili is OzelSigortaliHasta ozel && int.TryParse(txtKapsam.Text, out int yuzde))
                    ozel.KapsamOrani = yuzde / 100m;

                Listele();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            Hasta secili = lstHastalar.SelectedItem as Hasta;
            if (secili == null)
            {
                MessageBox.Show("Listeden bir hasta seçin.", "Hata");
                return;
            }

            Veri.Hastalar.Sil(secili);
            Listele();
        }

        // Listeden seçilen hastanın bilgileri kutulara yazılır
        private void lstHastalar_SelectedIndexChanged(object sender, EventArgs e)
        {
            Hasta secili = lstHastalar.SelectedItem as Hasta;
            if (secili == null) return;

            txtTc.Text = secili.TcNo;
            txtAdSoyad.Text = secili.AdSoyad;
            txtDogumYili.Text = secili.DogumYili.ToString();
            txtTelefon.Text = secili.Telefon;

            if (secili is OzelSigortaliHasta ozel)
            {
                rbOzel.Checked = true;
                txtKapsam.Text = (ozel.KapsamOrani * 100).ToString("0");
            }
            else
            {
                rbSgk.Checked = true;
                txtKapsam.Text = "";
            }
        }
    }
}
