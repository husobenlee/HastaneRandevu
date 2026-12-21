namespace HastaneRandevu
{
    // MODÜL 2 - Abdullah Selim Yaşar
    public partial class RandevuForm : Form
    {
        public RandevuForm()
        {
            InitializeComponent();
        }

        private void RandevuForm_Load(object sender, EventArgs e)
        {
            HastalariDoldur();

            foreach (Doktor doktor in Veri.Doktorlar)
                cmbDoktor.Items.Add(doktor);

            for (int saat = 9; saat <= 16; saat++)
                cmbSaat.Items.Add(saat);

            cmbBildirim.Items.Add("SMS");
            cmbBildirim.Items.Add("E-posta");
            cmbBildirim.Items.Add("Bildirim yok");

            cmbDoktor.SelectedIndex = 0;
            cmbSaat.SelectedIndex = 0;
            cmbBildirim.SelectedIndex = 0;
            dtpTarih.MinDate = DateTime.Today;

            Listele();
        }

        private void HastalariDoldur()
        {
            cmbHasta.Items.Clear();
            foreach (Hasta hasta in Veri.Hastalar)
                cmbHasta.Items.Add(hasta);
            if (cmbHasta.Items.Count > 0)
                cmbHasta.SelectedIndex = 0;
        }

        private void Listele()
        {
            lstRandevular.Items.Clear();
            foreach (Randevu randevu in Veri.Randevular)
                lstRandevular.Items.Add(randevu);
        }

        // Strategy: seçime göre servise farklı bildirim nesnesi verilir
        private void cmbBildirim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBildirim.SelectedIndex == 0)
                Veri.Servis.Bildirim = new SmsBildirim();
            else if (cmbBildirim.SelectedIndex == 1)
                Veri.Servis.Bildirim = new EpostaBildirim();
            else
                Veri.Servis.Bildirim = new BildirimYok();
        }

        private void btnRandevuAl_Click(object sender, EventArgs e)
        {
            btnRandevuAl.Enabled = false;
            try
            {
                RandevuSlotu slot = new RandevuSlotu(dtpTarih.Value, (int)cmbSaat.SelectedItem);
                Hasta hasta = cmbHasta.SelectedItem as Hasta;
                Doktor doktor = cmbDoktor.SelectedItem as Doktor;

                string bildirim = Veri.Servis.RandevuAl(hasta, doktor, slot);
                MessageBox.Show("Randevu alındı.\n\n" + bildirim, "Başarılı");
            }
            catch (DoktorMesgulException ex)       // önce kendi exception'ımız
            {
                MessageBox.Show(ex.Message, "Doktor Meşgul");
            }
            catch (Exception ex)                   // diğer tüm hatalar
            {
                MessageBox.Show(ex.Message, "Hata");
            }
            finally                                // hata olsa da olmasa da çalışır
            {
                btnRandevuAl.Enabled = true;
                Listele();
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            Randevu secili = lstRandevular.SelectedItem as Randevu;
            if (secili == null)
            {
                MessageBox.Show("Listeden bir randevu seçin.", "Hata");
                return;
            }

            try
            {
                Veri.Servis.IptalEt(secili);
                Listele();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
        }

        // Hasta Kayıt ekranında yeni hasta eklenmişse liste açılırken güncellenir
        private void cmbHasta_DropDown(object sender, EventArgs e)
        {
            object secili = cmbHasta.SelectedItem;
            HastalariDoldur();
            if (secili != null && cmbHasta.Items.Contains(secili))
                cmbHasta.SelectedItem = secili;
        }
    }
}
