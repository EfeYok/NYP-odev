using ProjeTakip.Arayuzler;
using ProjeTakip.Hatalar;

namespace ProjeTakip.Modeller
{
    public abstract class IsKalemi : IAranabilir
    {
        private static int _sayac = 1;

        private readonly int _id;
        private string _baslik = string.Empty;
        private string _aciklama = string.Empty;
        private readonly DateTime _olusturmaTarihi;
        private IsDurumu _durum;
        private Calisan? _atananCalisan;

        public int Id
        {
            get { return _id; }
        }

        public string Baslik
        {
            get { return _baslik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("İş kalemi başlığı boş olamaz.");
                }
                _baslik = value.Trim();
            }
        }

        public string Aciklama
        {
            get { return _aciklama; }
            set
            {
                _aciklama = value?.Trim() ?? string.Empty;
            }
        }

        public DateTime OlusturmaTarihi
        {
            get { return _olusturmaTarihi; }
        }

        public IsDurumu Durum
        {
            get { return _durum; }
            internal set { _durum = value; }
        }

        public Calisan? AtananCalisan
        {
            get { return _atananCalisan; }
            internal set { _atananCalisan = value; }
        }

        public DateTime SonTarih
        {
            get { return OlusturmaTarihi.AddDays(TeslimSuresiGun()); }
        }

        protected IsKalemi(string baslik, string aciklama, DateTime? olusturmaTarihi = null)
        {
            _id = _sayac++;
            Baslik = baslik;
            Aciklama = aciklama;
            _olusturmaTarihi = olusturmaTarihi ?? DateTime.Now;
            _durum = IsDurumu.Yapilacak;
        }

        public abstract int TeslimSuresiGun();

        public bool GeciktiMi()
        {
            return Durum != IsDurumu.Tamamlandi && DateTime.Now > SonTarih;
        }

        public bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            return Baslik.Contains(metin.Trim(), StringComparison.OrdinalIgnoreCase)
                || Aciklama.Contains(metin.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            string atanan = AtananCalisan != null ? AtananCalisan.AdSoyad : "Atanmadı";
            return $"[#{Id}] {Baslik} | Durum: {Durum} | Son Tarih: {SonTarih:dd.MM.yyyy} | Atanan: {atanan}";
        }
    }
}
