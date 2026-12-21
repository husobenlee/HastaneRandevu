namespace HastaneRandevu
{
    // MODÜL 2 - Abdullah Selim Yaşar
    // Kendi exception sınıfımız: doktorun o saatte başka randevusu varsa fırlatılır
    public class DoktorMesgulException : Exception
    {
        public DoktorMesgulException(string mesaj) : base(mesaj)
        {
        }
    }
}
