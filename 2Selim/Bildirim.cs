namespace HastaneRandevu
{
    // MODÜL 2 - Abdullah Selim Yaşar
    // Arayüz: bildirim gönderen her sınıf bu metodu yazmak zorunda
    public interface IBildirimServisi
    {
        string Gonder(string mesaj);
    }

    public class SmsBildirim : IBildirimServisi
    {
        public string Gonder(string mesaj)
        {
            return "SMS gönderildi: " + mesaj;
        }
    }

    public class EpostaBildirim : IBildirimServisi
    {
        public string Gonder(string mesaj)
        {
            return "E-posta gönderildi: " + mesaj;
        }
    }

    public class BildirimYok : IBildirimServisi
    {
        public string Gonder(string mesaj)
        {
            return "Bildirim gönderilmedi.";
        }
    }
}
