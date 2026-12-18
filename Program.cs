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
            case "5":
            case "6":
            case "7":
                Console.WriteLine("Bu özellik sonraki adımda eklenecek.");
                break;
            case "0":
                devam = false;
                Console.WriteLine("Çıkış yapılıyor...");
                break;
            default:
                Console.WriteLine("Geçersiz seçim. Lütfen 0-7 arası bir değer girin.");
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
