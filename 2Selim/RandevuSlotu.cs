namespace HastaneRandevu
{
    // MODÜL 2 - Abdullah Selim Yaşar
    // struct: tarih + saatten oluşan küçük bir değer.
    // İki slotun tarihi ve saati aynıysa Equals ile eşit sayılırlar.
    public struct RandevuSlotu
    {
        public DateTime Tarih { get; }
        public int Saat { get; }

        public RandevuSlotu(DateTime tarih, int saat)
        {
            if (saat < 9 || saat > 16)
                throw new ArgumentException("Randevu saati 9 ile 16 arasında olmalı.");

            Tarih = tarih.Date;
            Saat = saat;
        }

        public override string ToString()
        {
            return $"{Tarih:dd.MM.yyyy} {Saat:00}:00";
        }
    }
}
