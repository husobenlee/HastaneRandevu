namespace HastaneRandevu
{
    // MODÜL 2 - Abdullah Selim Yaşar
    public class Doktor
    {
        public string AdSoyad { get; }
        public Brans Brans { get; }

        public Doktor(string adSoyad, Brans brans)
        {
            AdSoyad = adSoyad;
            Brans = brans;
        }

        public override string ToString()
        {
            return $"{AdSoyad} ({Brans})";
        }
    }
}
