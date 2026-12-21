namespace HastaneRandevu
{
    // MODÜL 1 - Hüseyin Benli
    public class SgkHasta : Hasta
    {
        public SgkHasta(string tcNo, string adSoyad, int dogumYili, string telefon)
            : base(tcNo, adSoyad, dogumYili, telefon)
        {
        }

        public SgkHasta(string tcNo, string adSoyad, int dogumYili)
            : base(tcNo, adSoyad, dogumYili)
        {
        }

        // SGK'lı hasta ücretin %10'unu öder
        public override decimal HastaPayi(decimal ucret)
        {
            return ucret * 0.10m;
        }

        public override string ToString()
        {
            return base.ToString() + $" - SGK - 1000 TL muayenede payı: {HastaPayi(1000):N2} TL";
        }
    }
}
