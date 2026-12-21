using System.Collections;

namespace HastaneRandevu
{
    // MODÜL 3 - Mehmet Hilmi Akhan
    // Generic depo: aynı kod Depo<Hasta>, Depo<Doktor>, Depo<Randevu> için çalışır.
    // IEnumerable<T> sayesinde foreach ve LINQ (Where, GroupBy, OfType...) kullanılabilir.
    public class Depo<T> : IEnumerable<T>
    {
        private List<T> liste = new List<T>();

        public void Ekle(T oge)
        {
            liste.Add(oge);
        }

        public void Sil(T oge)
        {
            liste.Remove(oge);
        }

        public void Sirala()
        {
            liste.Sort();
        }

        public IEnumerator<T> GetEnumerator()
        {
            return liste.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return liste.GetEnumerator();
        }
    }
}
