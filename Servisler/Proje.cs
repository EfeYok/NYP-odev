using ProjeTakip.Arayuzler;
using ProjeTakip.Hatalar;
using ProjeTakip.Modeller;

namespace ProjeTakip.Servisler
{
    public class Proje
    {
        private const int MaksimumAktifIsSayisi = 5;

        private string _ad = string.Empty;
        private bool _ornekVerilerYuklendi = false;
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

        public List<IAranabilir> Ara(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new GecersizIslemException("Arama metni boş olamaz.");
            }

            List<IAranabilir> sonuclar = new();

            foreach (Calisan calisan in _calisanlar)
            {
                if (calisan.Eslesir(metin))
                {
                    sonuclar.Add(calisan);
                }
            }

            foreach (IsKalemi isKalemi in _isKalemleri)
            {
                if (isKalemi.Eslesir(metin))
                {
                    sonuclar.Add(isKalemi);
                }
            }

            return sonuclar;
        }

        public void Ata(int isId, int calisanId)
        {
            IsKalemi isKalemi = IsKalemiBul(isId);
            Calisan calisan = CalisanBul(calisanId);

            if (isKalemi.Durum == IsDurumu.Tamamlandi)
            {
                throw new GecersizIslemException("Tamamlanmış bir iş yeniden atanamaz.");
            }

            if (isKalemi.AtananCalisan == calisan)
            {
                throw new GecersizIslemException("Bu iş kalemi zaten seçilen çalışana atanmış.");
            }

            if (calisan.TamamlanmamisIsSayisi() >= MaksimumAktifIsSayisi)
            {
                throw new GecersizIslemException($"Bir çalışanın aynı anda en fazla {MaksimumAktifIsSayisi} tamamlanmamış işi olabilir.");
            }

            if (isKalemi.AtananCalisan != null)
            {
                isKalemi.AtananCalisan.IsCikar(isKalemi);
            }

            isKalemi.AtananCalisan = calisan;
            isKalemi.Durum = IsDurumu.DevamEdiyor;
            calisan.IsEkle(isKalemi);
        }

        public void Tamamla(int isId)
        {
            IsKalemi isKalemi = IsKalemiBul(isId);

            if (isKalemi.AtananCalisan == null)
            {
                throw new GecersizIslemException("Atanmamış bir iş tamamlanamaz.");
            }

            if (isKalemi.Durum == IsDurumu.Tamamlandi)
            {
                throw new GecersizIslemException("Bu iş kalemi zaten tamamlanmış.");
            }

            isKalemi.Durum = IsDurumu.Tamamlandi;
        }

        public List<IsKalemi> GecikenleriGetir()
        {
            List<IsKalemi> gecikenler = new();

            foreach (IsKalemi isKalemi in _isKalemleri)
            {
                if (isKalemi.GeciktiMi())
                {
                    gecikenler.Add(isKalemi);
                }
            }

            return gecikenler;
        }

        public void OrnekVerileriYukle()
        {
            if (_ornekVerilerYuklendi)
            {
                throw new GecersizIslemException("Örnek veriler zaten yüklendi.");
            }

            Calisan c1 = new Calisan("Ahmet Demir", "Backend Geliştirici");
            Calisan c2 = new Calisan("Zeynep Kaya", "Frontend Geliştirici");
            Calisan c3 = new Calisan("Mehmet Öz", "Test Mühendisi");

            CalisanEkle(c1);
            CalisanEkle(c2);
            CalisanEkle(c3);

            IsKalemi is1 = new Gorev("Giriş API'si", "Kullanıcı doğrulama uç noktası", 3, DateTime.Now.AddDays(-10));
            IsKalemi is2 = new HataKaydi("Ödeme Ekranı Çökmesi", "Sepet onayında null hatası", true, DateTime.Now.AddDays(-5));
            IsKalemi is3 = new Arastirma("Önbellek Mimarisi", "Redis ve bellek içi önbellek karşılaştırması", "Performans", DateTime.Now.AddDays(-20));
            IsKalemi is4 = new Gorev("Arayüz Tasarımı", "Ana sayfa bileşenlerinin hazırlanması", 2);
            IsKalemi is5 = new HataKaydi("Logo Hizalama Hatası", "Mobil görünümde logo kayıyor", false);
            IsKalemi is6 = new Gorev("Birim Testleri", "Servis katmanı testlerinin yazılması", 1, DateTime.Now.AddDays(-8));

            IsKalemiEkle(is1);
            IsKalemiEkle(is2);
            IsKalemiEkle(is3);
            IsKalemiEkle(is4);
            IsKalemiEkle(is5);
            IsKalemiEkle(is6);

            Ata(is1.Id, c1.Id);
            Ata(is2.Id, c3.Id);
            Ata(is4.Id, c2.Id);
            Ata(is6.Id, c1.Id);
            Tamamla(is6.Id);
            _ornekVerilerYuklendi = true;
        }

        private Calisan CalisanBul(int calisanId)
        {
            foreach (Calisan calisan in _calisanlar)
            {
                if (calisan.Id == calisanId)
                {
                    return calisan;
                }
            }

            throw new GecersizIslemException($"#{calisanId} ID'li çalışan bulunamadı.");
        }

        private IsKalemi IsKalemiBul(int isId)
        {
            foreach (IsKalemi isKalemi in _isKalemleri)
            {
                if (isKalemi.Id == isId)
                {
                    return isKalemi;
                }
            }

            throw new GecersizIslemException($"#{isId} ID'li iş kalemi bulunamadı.");
        }
    }
}
