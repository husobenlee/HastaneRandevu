namespace HastaneRandevu
{
    // MODÜL 1 - Hüseyin Benli
    public abstract class Hasta : IComparable<Hasta>
    {
        // static: tüm hastalar aynı sayacı kullanır, her yeni hastaya sıradaki Id verilir
        private static int sayac = 0;

        // private alanlar: dışarıdan sadece property ile erişilir
        private string tcNo;
        private string adSoyad;
        private int dogumYili;
        private string telefon;

        public int Id { get; }

        // Constructor 1
        public Hasta(string tcNo, string adSoyad, int dogumYili, string telefon)
        {
            TcNo = tcNo;
            AdSoyad = adSoyad;
            DogumYili = dogumYili;
            Telefon = telefon;
            sayac++;
            Id = sayac;
        }

        // Constructor 2 (overload): telefonsuz kayıt, Constructor 1'i çağırır
        public Hasta(string tcNo, string adSoyad, int dogumYili)
            : this(tcNo, adSoyad, dogumYili, "")
        {
        }

        public string TcNo
        {
            get { return tcNo; }
            set
            {
                if (value.Length != 11 || !value.All(char.IsDigit))
                    throw new ArgumentException("TC No 11 haneli olmalı ve sadece rakam içermeli.");
                tcNo = value;
            }
        }

        public string AdSoyad
        {
            get { return adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ad Soyad boş olamaz.");
                adSoyad = value;
            }
        }

        public int DogumYili
        {
            get { return dogumYili; }
            set
            {
                if (value < 1900 || value > DateTime.Now.Year)
                    throw new ArgumentException("Doğum yılı 1900 ile bu yıl arasında olmalı.");
                dogumYili = value;
            }
        }

        public string Telefon
        {
            get { return telefon; }
            set
            {
                // boş bırakılabilir; girildiyse 11 haneli rakam olmalı
                if (value != "" && (value.Length != 11 || !value.All(char.IsDigit)))
                    throw new ArgumentException("Telefon 11 haneli olmalı (örn. 05321234567).");
                telefon = value;
            }
        }

        // abstract: gövdesi yok, her alt sınıf kendisi yazmak zorunda
        public abstract decimal HastaPayi(decimal ucret);

        // IComparable: listeyi ada göre sıralamak için
        public int CompareTo(Hasta other)
        {
            return AdSoyad.CompareTo(other.AdSoyad);
        }

        public override string ToString()
        {
            return $"{Id} - {AdSoyad} - TC: {TcNo} - Doğum: {DogumYili}";
        }
    }
}
