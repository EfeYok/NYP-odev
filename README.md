# Görev ve Proje Takip Uygulaması

C# Nesne Yönelimli Programlama dönem ödevi kapsamında geliştirilmiş konsol uygulamasıdır.

## Seçilen Konu
**Ödev 1: Görev ve Proje Takip Uygulaması** — Bir yazılım ekibinin tek bir projedeki işlerini takip eden, çalışan ve farklı türlerde iş kalemi ekleme, iş atama, tamamlama, arama ve geciken işleri raporlama işlemlerini gerçekleştiren uygulama.

## Grup Üyeleri
| Ad Soyad | Öğrenci Numarası | GitHub Kullanıcı Adı | Sorumluluk |
| --- | --- | --- | --- |
| Efe | 251109030 | EfeYok | Proje mimarisi, modeller, servis katmanı, konsol arayüzü ve testler |

## Çalıştırma Adımları
Gereksinim: .NET 8 veya üstü SDK (proje mevcut ortamda .NET 11 hedeflenerek Arch Linux tabanlı bir cihazda derlenmiştir).

```bash
dotnet build
dotnet run
```

## Klasör ve Sınıf Yapısı
- `Arayuzler/IAranabilir.cs`: Metin eşleştirme (`Eslesir`) arayüzü. `IsKalemi` ve `Calisan` sınıfları tarafından uygulanır.
- `Hatalar/GecersizIslemException.cs`: İş kuralları ihlallerinde fırlatılan özel istisna sınıfı.
- `Modeller/IsDurumu.cs`: İş kalemlerinin durumlarını tutan enum (`Yapilacak`, `DevamEdiyor`, `Tamamlandi`).
- `Modeller/IsKalemi.cs`: Soyut (`abstract`) temel sınıf. Otomatik `Id`, teslim süresi hesabı (`abstract TeslimSuresiGun()`), `SonTarih`, `GeciktiMi()`, `IAranabilir` ve `ToString()` içerir.
- `Modeller/Gorev.cs`: `IsKalemi` alt sınıfı. Önceliğe (1-3) göre teslim süresini (14/7/3 gün) belirler.
- `Modeller/HataKaydi.cs`: `IsKalemi` alt sınıfı. Kritik olma durumuna göre teslim süresini (1 veya 3 gün) belirler.
- `Modeller/Arastirma.cs`: `IsKalemi` alt sınıfı. Konu bilgisini tutar ve 14 gün teslim süresi uygular.
- `Modeller/Calisan.cs`: Otomatik `Id`, ad soyad, unvan ve salt okunur atanan işler listesini yönetir; `IAranabilir` arayüzünü uygular.
- `Servisler/Proje.cs`: Yönetici sınıf. Çalışan/iş ekleme, arama, iş kurallarına göre atama (en fazla 5 tamamlanmamış iş), tamamlama, geciken işleri listeleme ve açılış örnek verilerini yükleme işlemlerini yürütür.
- `Program.cs`: Yalnızca konsol menüsünü, kullanıcı girişlerini ve `try-catch` hata yönetimini içerir.
