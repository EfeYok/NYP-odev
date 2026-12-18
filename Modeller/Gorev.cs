using ProjeTakip.Hatalar;

namespace ProjeTakip.Modeller
{
    public class Gorev : IsKalemi
    {
        private int _oncelik;

        public int Oncelik
        {
            get { return _oncelik; }
            set
            {
                if (value < 1 || value > 3)
                {
                    throw new GecersizIslemException("Öncelik 1 (Düşük), 2 (Orta) veya 3 (Yüksek) olmalıdır.");
                }
                _oncelik = value;
            }
        }

        public Gorev(string baslik, string aciklama, int oncelik, DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            Oncelik = oncelik;
        }

        public override int TeslimSuresiGun()
        {
            if (Oncelik == 3)
            {
                return 3;
            }
            else if (Oncelik == 2)
            {
                return 7;
            }
            else
            {
                return 14;
            }
        }

        public override string ToString()
        {
            string oncelikAdi = Oncelik == 3 ? "Yüksek" : (Oncelik == 2 ? "Orta" : "Düşük");
            return $"[Görev] {base.ToString()} | Öncelik: {oncelikAdi}";
        }
    }
}
