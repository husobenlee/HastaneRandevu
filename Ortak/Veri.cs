namespace HastaneRandevu
{
    // ORTAK: üç modülün birlikte kullandığı veriler ve örnek kayıtlar
    public static class Veri
    {
        public static Depo<Hasta> Hastalar = new Depo<Hasta>();
        public static Depo<Doktor> Doktorlar = new Depo<Doktor>();
        public static Depo<Randevu> Randevular = new Depo<Randevu>();
        public static RandevuServisi Servis = new RandevuServisi();

        public static void OrnekVerileriYukle()
        {
            // ---- Modül 1: 8 örnek hasta ----
            Hasta ayse = new SgkHasta("62601815964", "Ayşe Yılmaz", 1985, "05321112233");
            Hasta mehmet = new SgkHasta("18301661332", "Mehmet Kaya", 1972, "05412223344");
            Hasta zeynep = new SgkHasta("28609139020", "Zeynep Demir", 1999);          // telefonsuz constructor
            Hasta can = new OzelSigortaliHasta("70308246202", "Can Öztürk", 1990, "05053334455", 0.80m);
            Hasta elif = new OzelSigortaliHasta("91948219968", "Elif Şahin", 2001, "05334445566", 0.70m);
            Hasta omer = new SgkHasta("45181909322", "Ömer Çelik", 1960, "05425556677");
            Hasta irem = new OzelSigortaliHasta("88657975476", "İrem Aydın", 1995, "", 0.90m);
            Hasta selin = new SgkHasta("42319487592", "Selin Arslan", 1988);           // telefonsuz constructor

            Hastalar.Ekle(ayse);
            Hastalar.Ekle(mehmet);
            Hastalar.Ekle(zeynep);
            Hastalar.Ekle(can);
            Hastalar.Ekle(elif);
            Hastalar.Ekle(omer);
            Hastalar.Ekle(irem);
            Hastalar.Ekle(selin);

            // ---- Modül 2: 5 doktor, 8 randevu (1'i iptal) ----
            Doktor ahmet = new Doktor("Dr. Ahmet Yıldız", Brans.Dahiliye);
            Doktor fatma = new Doktor("Dr. Fatma Koç", Brans.Dahiliye);
            Doktor hakan = new Doktor("Dr. Hakan Erdem", Brans.Kardiyoloji);
            Doktor murat = new Doktor("Dr. Murat Kılıç", Brans.Ortopedi);
            Doktor deniz = new Doktor("Dr. Deniz Polat", Brans.Goz);

            Doktorlar.Ekle(ahmet);
            Doktorlar.Ekle(fatma);
            Doktorlar.Ekle(hakan);
            Doktorlar.Ekle(murat);
            Doktorlar.Ekle(deniz);

            DateTime bugun = DateTime.Today;
            DateTime yarin = bugun.AddDays(1);

            Servis.RandevuAl(ayse, ahmet, new RandevuSlotu(bugun, 9));
            Servis.RandevuAl(mehmet, hakan, new RandevuSlotu(bugun, 10));
            Servis.RandevuAl(can, murat, new RandevuSlotu(bugun, 11));
            Servis.RandevuAl(elif, ahmet, new RandevuSlotu(bugun, 14));
            Servis.RandevuAl(omer, hakan, new RandevuSlotu(bugun, 15));
            Servis.RandevuAl(irem, deniz, new RandevuSlotu(yarin, 9));
            Servis.RandevuAl(zeynep, fatma, new RandevuSlotu(yarin, 10));
            Servis.RandevuAl(selin, murat, new RandevuSlotu(yarin, 13));

            // Raporlarda iptal oranı görünsün diye bir randevu iptal edilir
            Servis.IptalEt(Randevular.Last());
        }
    }
}
