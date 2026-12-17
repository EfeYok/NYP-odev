using ProjeTakip.Hatalar;
using ProjeTakip.Modeller;

namespace ProjeTakip.Servisler
{
    public class Proje
    {
        private string _ad = string.Empty;
        private readonly List<Calisan> _calisanlar = new();
        private readonly List<IsKalemi> _isKalemleri = new();

        public string Ad
        {
            get { return _ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Proje adı boş olamaz.");
                }
                _ad = value.Trim();
            }
        }

        public IReadOnlyList<Calisan> Calisanlar
        {
            get { return _calisanlar.AsReadOnly(); }
        }

        public IReadOnlyList<IsKalemi> IsKalemleri
        {
            get { return _isKalemleri.AsReadOnly(); }
        }

        public Proje(string ad)
        {
            Ad = ad;
        }

        public void CalisanEkle(Calisan calisan)
        {
            if (calisan == null)
            {
                throw new GecersizIslemException("Geçersiz çalışan.");
            }

            _calisanlar.Add(calisan);
        }

        public void IsKalemiEkle(IsKalemi isKalemi)
        {
            if (isKalemi == null)
            {
                throw new GecersizIslemException("Geçersiz iş kalemi.");
            }

            _isKalemleri.Add(isKalemi);
        }
    }
}
