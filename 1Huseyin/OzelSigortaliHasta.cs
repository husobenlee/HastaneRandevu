namespace HastaneRandevu
{
    // MODÜL 1 - Hüseyin Benli
    public class OzelSigortaliHasta : Hasta
    {
        private decimal kapsamOrani;

        public OzelSigortaliHasta(string tcNo, string adSoyad, int dogumYili, string telefon, decimal kapsamOrani)
            : base(tcNo, adSoyad, dogumYili, telefon)
        {
            KapsamOrani = kapsamOrani;
        }

        // 0 ile 1 arası: 0,80 = sigorta ücretin %80'ini karşılar
        public decimal KapsamOrani
        {
            get { return kapsamOrani; }
            set
            {
                if (value < 0 || value > 1)
                    throw new ArgumentException("Kapsam oranı %0 ile %100 arasında olmalı.");
                kapsamOrani = value;
            }
        }

        // Hasta, sigortanın karşılamadığı kısmı öder
        public override decimal HastaPayi(decimal ucret)
        {
            return ucret * (1 - KapsamOrani);
        }

        public override string ToString()
        {
            return base.ToString() + $" - Özel (%{KapsamOrani * 100:0}) - 1000 TL muayenede payı: {HastaPayi(1000):N2} TL";
        }
    }
}
