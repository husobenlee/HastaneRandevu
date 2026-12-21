namespace HastaneRandevu
{
    // MODÜL 2 - Abdullah Selim Yaşar
    public class Randevu
    {
        public Hasta Hasta { get; }
        public Doktor Doktor { get; }
        public RandevuSlotu Slot { get; }
        public bool IptalEdildi { get; set; }

        public Randevu(Hasta hasta, Doktor doktor, RandevuSlotu slot)
        {
            Hasta = hasta;
            Doktor = doktor;
            Slot = slot;
        }

        public override string ToString()
        {
            string metin = $"{Slot} - {Hasta.AdSoyad} - {Doktor}";
            if (IptalEdildi)
                metin += " - İPTAL";
            return metin;
        }
    }
}
