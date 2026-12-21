using ProjeTakip.Arayuzler;
using ProjeTakip.Hatalar;

namespace ProjeTakip.Modeller
{
    public class Calisan : IAranabilir
    {
        private static int _sayac = 1;

        private readonly int _id;
        private string _adSoyad = string.Empty;
        private string _unvan = string.Empty;
        private readonly List<IsKalemi> _atananIsler = new();

        public int Id
        {
            get { return _id; }
        }

        public string AdSoyad
        {
            get { return _adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Çalışan adı boş olamaz.");
                }
                _adSoyad = value.Trim();
            }
        }

        public string Unvan
        {
            get { return _unvan; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Çalışan unvanı boş olamaz.");
                }
                _unvan = value.Trim();
            }
        }

        public IReadOnlyList<IsKalemi> AtananIsler
        {
            get { return _atananIsler.AsReadOnly(); }
        }

        public Calisan(string adSoyad, string unvan)
        {
            _id = _sayac++;
            AdSoyad = adSoyad;
            Unvan = unvan;
        }

        internal void IsEkle(IsKalemi isKalemi)
        {
            if (!_atananIsler.Contains(isKalemi))
            {
                _atananIsler.Add(isKalemi);
            }
        }

        internal void IsCikar(IsKalemi isKalemi)
        {
            _atananIsler.Remove(isKalemi);
        }

        public int TamamlanmamisIsSayisi()
        {
            int sayac = 0;
            foreach (IsKalemi isKalemi in _atananIsler)
            {
                if (isKalemi.Durum != IsDurumu.Tamamlandi)
                {
                    sayac++;
                }
            }
            return sayac;
        }

        public bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            return AdSoyad.Contains(metin.Trim(), StringComparison.OrdinalIgnoreCase)
                || Unvan.Contains(metin.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"[#{Id}] {AdSoyad} ({Unvan}) - Atanan İş: {_atananIsler.Count}";
        }
    }
}
