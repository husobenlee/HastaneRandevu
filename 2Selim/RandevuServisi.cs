namespace HastaneRandevu
{
    // MODÜL 2 - Abdullah Selim Yaşar
    // Bütün randevu kuralları burada. Form sadece bu sınıfı çağırır (SOLID - tek sorumluluk).
    public class RandevuServisi
    {
        // Strategy: bildirim yöntemi dışarıdan değiştirilebilir (SMS / E-posta / Yok)
        public IBildirimServisi Bildirim { get; set; } = new SmsBildirim();

        // Event: randevu iptal edilince abone olan herkese haber verilir
        public event EventHandler<Randevu> RandevuIptalEdildi;

        public string RandevuAl(Hasta hasta, Doktor doktor, RandevuSlotu slot)
        {
            if (hasta == null || doktor == null)
                throw new ArgumentException("Hasta ve doktor seçilmeli.");

            if (slot.Tarih < DateTime.Today)
                throw new ArgumentException("Geçmiş bir tarihe randevu verilemez.");

            bool doktorDolu = Veri.Randevular.Any(r => !r.IptalEdildi && r.Doktor == doktor && r.Slot.Equals(slot));
            if (doktorDolu)
                throw new DoktorMesgulException($"{doktor.AdSoyad} {slot} saatinde dolu. Başka bir saat seçin.");

            Veri.Randevular.Ekle(new Randevu(hasta, doktor, slot));

            return Bildirim.Gonder($"{hasta.AdSoyad}, {slot} tarihli randevunuz alındı.");
        }

        public void IptalEt(Randevu randevu)
        {
            if (randevu.IptalEdildi)
                throw new InvalidOperationException("Bu randevu zaten iptal edilmiş.");

            randevu.IptalEdildi = true;

            // Olayı tetikle (abone yoksa ?. sayesinde hata vermez)
            RandevuIptalEdildi?.Invoke(this, randevu);
        }
    }
}
