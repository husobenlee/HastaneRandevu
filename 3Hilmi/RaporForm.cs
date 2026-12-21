namespace HastaneRandevu
{
    // MODÜL 3 - Mehmet Hilmi Akhan
    public partial class RaporForm : Form
    {
        public RaporForm()
        {
            InitializeComponent();
        }

        private void RaporForm_Load(object sender, EventArgs e)
        {
            Veri.Servis.RandevuIptalEdildi += RandevuIptalOldu;     // olaya abone ol

            cmbTur.Items.Add("Tümü");
            cmbTur.Items.Add("SGK");
            cmbTur.Items.Add("Özel Sigortalı");
            cmbTur.SelectedIndex = 0;

            RaporlariGoster();
            Ara();
        }

        private void RaporForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Veri.Servis.RandevuIptalEdildi -= RandevuIptalOldu;     // abonelikten çık
        }

        // Randevu ekranında iptal yapılınca bu metot otomatik çalışır
        private void RandevuIptalOldu(object sender, Randevu randevu)
        {
            lstIptaller.Items.Add($"{DateTime.Now:HH:mm:ss} İptal edildi: {randevu}");
            RaporlariGoster();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            RaporlariGoster();
        }

        // ---------------- LINQ RAPORLARI ----------------
        private void RaporlariGoster()
        {
            lstRapor.Items.Clear();
            var aktifler = Veri.Randevular.Where(r => !r.IptalEdildi);

            lstRapor.Items.Add("--- Branşa göre randevu sayısı ---");
            foreach (var grup in aktifler.GroupBy(r => r.Doktor.Brans))
                lstRapor.Items.Add($"{grup.Key}: {grup.Count()}");

            lstRapor.Items.Add("");
            lstRapor.Items.Add("--- Doktor başına günlük randevu sayısı ---");
            foreach (var grup in aktifler.GroupBy(r => new { r.Doktor.AdSoyad, r.Slot.Tarih }))
                lstRapor.Items.Add($"{grup.Key.Tarih:dd.MM.yyyy} {grup.Key.AdSoyad}: {grup.Count()}");

            lstRapor.Items.Add("");
            lstRapor.Items.Add("--- Bugünkü randevular (saat sırasıyla) ---");
            foreach (var randevu in aktifler.Where(r => r.Slot.Tarih == DateTime.Today).OrderBy(r => r.Slot.Saat))
                lstRapor.Items.Add(randevu.ToString());

            lstRapor.Items.Add("");
            lstRapor.Items.Add("--- İptal edilen randevu oranı ---");
            int toplam = Veri.Randevular.Count();
            int iptal = Veri.Randevular.Count(r => r.IptalEdildi);
            double oran = toplam == 0 ? 0 : iptal * 100.0 / toplam;
            lstRapor.Items.Add($"%{oran:0.0}  ({iptal} / {toplam})");

            // Dictionary: her branşa o branşın doktor listesi
            var sozluk = new Dictionary<Brans, List<Doktor>>();
            foreach (Doktor doktor in Veri.Doktorlar)
            {
                if (!sozluk.ContainsKey(doktor.Brans))
                    sozluk[doktor.Brans] = new List<Doktor>();
                sozluk[doktor.Brans].Add(doktor);
            }

            lstRapor.Items.Add("");
            lstRapor.Items.Add("--- Branş → Doktorlar (Dictionary) ---");
            foreach (var cift in sozluk)
                lstRapor.Items.Add($"{cift.Key}: {string.Join(", ", cift.Value.Select(x => x.AdSoyad))}");
        }

        // ---------------- ARAMA ----------------
        private void btnAra_Click(object sender, EventArgs e)
        {
            Ara();
        }

        private void Ara()
        {
            // 1) OfType ile tür filtresi
            IEnumerable<Hasta> hastalar;
            if (cmbTur.SelectedIndex == 1)
                hastalar = Veri.Hastalar.OfType<SgkHasta>();
            else if (cmbTur.SelectedIndex == 2)
                hastalar = Veri.Hastalar.OfType<OzelSigortaliHasta>();
            else
                hastalar = Veri.Hastalar;

            // 2) Kendi delegate'imiz ile arama filtresi
            string aranan = txtAra.Text.ToLower();
            HastaFiltresi filtre = h => h.AdSoyad.ToLower().Contains(aranan) || h.TcNo.Contains(aranan);

            // 3) Ada göre sıralama
            lstSonuc.Items.Clear();
            foreach (Hasta hasta in Filtrele(hastalar, filtre).OrderBy(x => x.AdSoyad))
                lstSonuc.Items.Add(hasta);
        }

        // Delegate'i parametre olarak alan metot
        private List<Hasta> Filtrele(IEnumerable<Hasta> hastalar, HastaFiltresi filtre)
        {
            List<Hasta> sonuc = new List<Hasta>();
            foreach (Hasta hasta in hastalar)
            {
                if (filtre(hasta))
                    sonuc.Add(hasta);
            }
            return sonuc;
        }
    }

    // Kendi delegate'imiz: Hasta alıp bool döndüren her metot/lambda bu türe atanabilir
    public delegate bool HastaFiltresi(Hasta hasta);
}
