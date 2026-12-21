using ProjeTakip.Arayuzler;
using ProjeTakip.Hatalar;
using ProjeTakip.Modeller;
using ProjeTakip.Servisler;

Proje proje = new Proje("Görev ve Proje Takip Uygulaması");

bool devam = true;
while (devam)
{
    Console.WriteLine();
    Console.WriteLine($"=== {proje.Ad} ===");
    Console.WriteLine("1. Çalışan ekle");
    Console.WriteLine("2. İş kalemi ekle");
    Console.WriteLine("3. Tümünü listele");
    Console.WriteLine("4. Ara");
    Console.WriteLine("5. İş ata");
    Console.WriteLine("6. İş tamamla");
    Console.WriteLine("7. Geciken işler raporu");
    Console.WriteLine("Ö. Örnek verileri yükle");
    Console.WriteLine("0. Çıkış");
    Console.Write("Seçiminiz: ");

    string? secim = Console.ReadLine()?.Trim();

    try
    {
        switch (secim)
        {
            case "1":
                CalisanEkleEkrani(proje);
                break;
            case "2":
                IsKalemiEkleEkrani(proje);
                break;
            case "3":
                TumunuListeleEkrani(proje);
                break;
            case "4":
                AraEkrani(proje);
                break;
            case "5":
                IsAtaEkrani(proje);
                break;
            case "6":
                IsTamamlaEkrani(proje);
                break;
            case "7":
                GecikenlerRaporEkrani(proje);
                break;
            case "ö":
            case "Ö":
                proje.OrnekVerileriYukle();
                Console.WriteLine("Örnek veriler başarıyla yüklendi.");
                break;
            case "0":
                devam = false;
                Console.WriteLine("Çıkış yapılıyor...");
                break;
            default:
                Console.WriteLine("Geçersiz seçim. Lütfen 0-7 arası bir değer veya Ö girin.");
                break;
        }
    }
    catch (GecersizIslemException ex)
    {
        Console.WriteLine($"Hata: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Beklenmeyen bir hata oluştu: {ex.Message}");
    }
}

static void CalisanEkleEkrani(Proje proje)
{
    Console.Write("Ad Soyad: ");
    string adSoyad = Console.ReadLine() ?? string.Empty;

    Console.Write("Unvan: ");
    string unvan = Console.ReadLine() ?? string.Empty;

    Calisan yeniCalisan = new Calisan(adSoyad, unvan);
    proje.CalisanEkle(yeniCalisan);

    Console.WriteLine($"Çalışan eklendi: {yeniCalisan}");
}

static void IsKalemiEkleEkrani(Proje proje)
{
    Console.WriteLine("İş Kalemi Türü Seçin:");
    Console.WriteLine("1. Görev");
    Console.WriteLine("2. Hata Kaydı");
    Console.WriteLine("3. Araştırma");
    Console.Write("Tür seçiminiz: ");
    string? turSecim = Console.ReadLine()?.Trim();

    if (turSecim != "1" && turSecim != "2" && turSecim != "3")
    {
        throw new GecersizIslemException("Geçersiz iş kalemi türü seçildi.");
    }

    Console.Write("Başlık: ");
    string baslik = Console.ReadLine() ?? string.Empty;

    Console.Write("Açıklama: ");
    string aciklama = Console.ReadLine() ?? string.Empty;

    IsKalemi yeniIs;

    if (turSecim == "1")
    {
        Console.Write("Öncelik (1: Düşük, 2: Orta, 3: Yüksek): ");
        if (!int.TryParse(Console.ReadLine(), out int oncelik))
        {
            throw new GecersizIslemException("Öncelik sayısal bir değer olmalıdır (1, 2 veya 3).");
        }
        yeniIs = new Gorev(baslik, aciklama, oncelik);
    }
    else if (turSecim == "2")
    {
        Console.Write("Kritik mi? (E/H): ");
        string cevap = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
        if (cevap != "E" && cevap != "H")
        {
            throw new GecersizIslemException("Kritik bilgisi için E veya H girilmelidir.");
        }
        bool kritikMi = cevap == "E";
        yeniIs = new HataKaydi(baslik, aciklama, kritikMi);
    }
    else
    {
        Console.Write("Araştırma Konusu: ");
        string konu = Console.ReadLine() ?? string.Empty;
        yeniIs = new Arastirma(baslik, aciklama, konu);
    }

    proje.IsKalemiEkle(yeniIs);
    Console.WriteLine($"İş kalemi eklendi: {yeniIs}");
}

static void TumunuListeleEkrani(Proje proje)
{
    Console.WriteLine();
    Console.WriteLine("--- Çalışanlar ---");
    if (proje.Calisanlar.Count == 0)
    {
        Console.WriteLine("Kayıtlı çalışan yok.");
    }
    else
    {
        foreach (Calisan calisan in proje.Calisanlar)
        {
            Console.WriteLine(calisan);
        }
    }

    Console.WriteLine();
    Console.WriteLine("--- İş Kalemleri ---");
    if (proje.IsKalemleri.Count == 0)
    {
        Console.WriteLine("Kayıtlı iş kalemi yok.");
    }
    else
    {
        foreach (IsKalemi isKalemi in proje.IsKalemleri)
        {
            Console.WriteLine(isKalemi);
        }
    }
}

static void AraEkrani(Proje proje)
{
    Console.Write("Aranacak metin (ad, başlık veya açıklama): ");
    string metin = Console.ReadLine() ?? string.Empty;

    List<IAranabilir> sonuclar = proje.Ara(metin);

    Console.WriteLine();
    Console.WriteLine($"--- Arama Sonuçları ({sonuclar.Count}) ---");
    if (sonuclar.Count == 0)
    {
        Console.WriteLine("Eşleşen kayıt bulunamadı.");
    }
    else
    {
        foreach (IAranabilir kayit in sonuclar)
        {
            Console.WriteLine(kayit);
        }
    }
}

static void IsAtaEkrani(Proje proje)
{
    Console.WriteLine();
    Console.WriteLine("--- Mevcut İş Kalemleri ---");
    foreach (IsKalemi isKalemi in proje.IsKalemleri)
    {
        Console.WriteLine(isKalemi);
    }

    Console.WriteLine();
    Console.WriteLine("--- Mevcut Çalışanlar ---");
    foreach (Calisan calisan in proje.Calisanlar)
    {
        Console.WriteLine(calisan);
    }

    Console.WriteLine();
    Console.Write("İş Kalemi ID: ");
    if (!int.TryParse(Console.ReadLine(), out int isId))
    {
        throw new GecersizIslemException("Geçerli bir iş kalemi ID'si girin.");
    }

    Console.Write("Çalışan ID: ");
    if (!int.TryParse(Console.ReadLine(), out int calisanId))
    {
        throw new GecersizIslemException("Geçerli bir çalışan ID'si girin.");
    }

    proje.Ata(isId, calisanId);
    Console.WriteLine($"#{isId} numaralı iş kalemi #{calisanId} numaralı çalışana atandı.");
}

static void IsTamamlaEkrani(Proje proje)
{
    Console.WriteLine();
    Console.WriteLine("--- Mevcut İş Kalemleri ---");
    foreach (IsKalemi isKalemi in proje.IsKalemleri)
    {
        Console.WriteLine(isKalemi);
    }

    Console.WriteLine();
    Console.Write("Tamamlanacak İş Kalemi ID: ");
    if (!int.TryParse(Console.ReadLine(), out int isId))
    {
        throw new GecersizIslemException("Geçerli bir iş kalemi ID'si girin.");
    }

    proje.Tamamla(isId);
    Console.WriteLine($"#{isId} numaralı iş kalemi tamamlandı olarak işaretlendi.");
}

static void GecikenlerRaporEkrani(Proje proje)
{
    List<IsKalemi> gecikenler = proje.GecikenleriGetir();

    Console.WriteLine();
    Console.WriteLine($"--- Geciken İşler Raporu ({gecikenler.Count} kayıt) ---");
    if (gecikenler.Count == 0)
    {
        Console.WriteLine("Geciken iş kalemi bulunmamaktadır.");
        return;
    }

    foreach (IsKalemi isKalemi in gecikenler)
    {
        string tur = isKalemi.GetType().Name;
        string atanan = isKalemi.AtananCalisan != null ? isKalemi.AtananCalisan.AdSoyad : "Atanmadı";
        int gecikenGun = (DateTime.Now.Date - isKalemi.SonTarih.Date).Days;
        Console.WriteLine($"[{tur}] #{isKalemi.Id} {isKalemi.Baslik} | Son Tarih: {isKalemi.SonTarih:dd.MM.yyyy} ({gecikenGun} gün gecikti) | Atanan: {atanan}");
    }
}
