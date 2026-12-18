namespace ProjeTakip.Modeller
{
    public class HataKaydi : IsKalemi
    {
        private bool _kritikMi;

        public bool KritikMi
        {
            get { return _kritikMi; }
            set { _kritikMi = value; }
        }

        public HataKaydi(string baslik, string aciklama, bool kritikMi, DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            KritikMi = kritikMi;
        }

        public override int TeslimSuresiGun()
        {
            if (KritikMi)
            {
                return 1;
            }
            else
            {
                return 3;
            }
        }

        public override string ToString()
        {
            string kritikMetni = KritikMi ? "Evet" : "Hayır";
            return $"[Hata] {base.ToString()} | Kritik: {kritikMetni}";
        }
    }
}
