# Yapay Zeka Destekli Otopark Yönetim Otomasyonu

**[Proje raporunu aç (PDF)](rapor/230541056_NTP_Rapor.pdf)** · [Windows x64 sürümünü indir](https://github.com/mtahaozturk/NTPProje-ParkVision/releases/download/v2.0.0/ParkVision-2.0.0-win-x64.zip) · [Çalıştırma kılavuzu](kurulum/README.md) · [Ekran görüntüleri](docs/ekranlar)

ParkVision, 60 araçlık bir otoparkta görevlinin boş yer bulmasını, plaka ile giriş kaydetmesini ve çıkışta ücreti hesaplamasını sağlayan bir Windows uygulamasıdır. Görevli, park haritasında o anki doluluğu görür. Park asistanı da geçmiş kayıtlardan yararlanarak önümüzdeki sekiz saatin doluluk tahminini gösterir.

![ParkVision genel bakış ekranında boş yerler, haftalık gelir ve güncel araç hareketleri](docs/ekranlar/Genel_Bakis.png)

## Bir aracın girişinden çıkışına

1. **Park haritasında** boş bir yer seçin. Örnek olarak `23 ABC 123` plakasını girip araç türünü seçin. Aynı plakayla ikinci bir giriş yapmayı denerseniz uygulama işlemi engeller.
2. **Park kayıtlarında** plakayı aratın. Giriş anındaki tarife ve abonelik durumu o ziyaret için korunur.
3. **Çıkışta** dolu yere tıklayıp hesaplanan tutarı onaylayın. Yer yeniden boş görünür ve tutar çıkış gününün gelirine eklenir.

| Park haritası | Park asistanı |
| --- | --- |
| [![Park yerleri ve araçlar](docs/ekranlar/Park_Haritasi.png)](docs/ekranlar/Park_Haritasi.png) | [![Saatlik tahmin ve asistan yanıtı](docs/ekranlar/Park_Asistani.png)](docs/ekranlar/Park_Asistani.png) |

[Park kayıtları](docs/ekranlar/Park_Kayitlari.png) · [Abonelikler](docs/ekranlar/Abonelikler.png) · [Gelir raporu](docs/ekranlar/Gelir_Raporu.png) · [Tarifeler](docs/ekranlar/Tarifeler.png)

## Ücret nasıl hesaplanır?

Her başlayan saat ücretlendirilir. Örneğin otomobil tarifesi saatte 40 TL iken 61 dakika park eden bir otomobil için 80 TL, motosiklet için 40 TL, minibüs için 160 TL hesaplanır. Girişte abone olan araçtan ücret alınmaz. Haftalık gelir raporu PDF olarak yazdırılabilir ve kayıtlar CSV dosyasına aktarılabilir.

## Doluluk tahmini

[Tahmin sınıfı](src/Core/Park.cs) son 56 tamamlanmış günün saat başı doluluklarını hesaplar. Haftanın günü ve saatine göre hedef zamana en yakın sekiz gözlemin ortalaması, o saat için beklenen araç sayısını verir. Bu k-en yakın komşu (k-NN) hesabı bilgisayarda çalışır.

[Park asistanı](src/Core/Asistan.cs) doluluk, gelir ve tarife sorularını çevrimdışı yanıtlar. İsteğe bağlı Gemini bağlantısı etkinleştirilirse soru ve toplu istatistikler Google'a iletilir. Anahtar yalnızca uygulama açıkken bellekte tutulur. Deneme için üretilen örnek kayıtları kullanın ve sorulara kişisel bilgi yazmayın.

## Çalıştırma

- **Hazır uygulama** için [Windows paketini](https://github.com/mtahaozturk/NTPProje-ParkVision/releases/download/v2.0.0/ParkVision-2.0.0-win-x64.zip) çıkarıp `Sunum/ParkVision.exe` dosyasını açın. Bu paket standart WinForms sürümünü içerir.
- **Kaynak koddan çalıştırmak** için Visual Studio 2022'de .NET masaüstü geliştirme iş yükü ve .NET 8 SDK ile [ParkVision.sln](ParkVision.sln) dosyasını açın. Başlangıç projesi olarak `App` seçip F5'e basın.
- **DevExpress sürümü** için [ParkVisionDX.sln](ParkVisionDX.sln) dosyasını açın. Bu çözüm, DevExpress WinForms 24.1.5 paketlerine erişim gerektirir. Park kayıtlarında GridControl, gelir raporunda ChartControl kullanılır.

## Proje yapısı

| Klasör | İçerik |
| --- | --- |
| [src/Core](src/Core) | Araç sınıfları, ücret hesapları, SQLite işlemleri ve tahmin modeli |
| [src/Arayuz](src/Arayuz) | SkiaSharp ile çizilen park haritası, grafikler ve işlem pencereleri |
| [src/App](src/App) | WinForms olayları, kullanıcı işlemleri ve yazdırma |
| [src/DevExpress](src/DevExpress) | Ortak uygulama kodunu kullanan DevExpress projesi |
| [tests/Test](tests/Test) | Otomatik kontroller ve test sonuçları |
| [docs/diyagramlar](docs/diyagramlar) | [Sınıf diyagramı](docs/diyagramlar/Siniflar.png) ve [veritabanı şeması](docs/diyagramlar/Veritabani.png) |

`ITarife` arayüzü ücret hesaplama sözleşmesini tanımlar. `Arac` soyut sınıfı süreyi ücrete dönüştürür. `Motosiklet` ve `Minibus` sınıfları aynı `Ucret` metodunu kendi tarifelerine göre uygular. `IYorumlayici` arayüzü de yerel asistan ile Gemini arasında geçiş yapılmasını sağlar.

## Testler

Proje klasöründe .NET 8 SDK ile aşağıdaki komutu çalıştırın.

```sh
dotnet run --project tests/Test/Test.csproj -c Release
```

[21 kontrol](tests/Test/Sonuclar.txt) arasında çift giriş, ücretlendirme, abonelik, kayıtların yeniden açılması, doluluk tahmini ve servis hatasında yerel yanıta dönüş yer alır. Testler geçici veritabanlarını ve örnek HTTP yanıtlarını kullanır. Gemini anahtarı gerekmez.

---

**Muhammed Taha Öztürk**  
Fırat Üniversitesi · Teknoloji Fakültesi · Yazılım Mühendisliği  
YMH219 · Nesne Tabanlı Programlama · 2026
