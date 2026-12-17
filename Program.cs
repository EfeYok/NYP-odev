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
            case "3":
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
