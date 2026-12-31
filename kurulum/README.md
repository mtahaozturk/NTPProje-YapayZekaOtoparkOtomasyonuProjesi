# ParkVision 2.0 · Windows'ta çalıştırma

## Hazır uygulama

1. [Windows 10 ve 11 için 64 bit ZIP paketini indirin](https://github.com/mtahaozturk/NTPProje-ParkVision/releases/download/v2.0.0/ParkVision-2.0.0-win-x64.zip).
2. ZIP dosyasına sağ tıklayıp **Tümünü ayıkla** seçeneğini kullanın.
3. Çıkardığınız klasörde `Sunum` dizinini açın ve `ParkVision.exe` dosyasını çalıştırın.
4. İlk açılışta uygulama örnek verileri oluşturur. Park haritasında A01 ile F10 arasında 60 park yeri bulunur.

Paket .NET 8 çalışma zamanını ve bağımlılıkların lisans metinlerini içerir. Kurulum sihirbazı veya ayrı bir veritabanı sunucusu gerekmez. F11 tam ekranı açıp kapatır, F5 verileri yeniler.

Kayıtlar `%LOCALAPPDATA%\ParkVisionAI\sunum.db` içinde saklanır. Daha önceki bir çalıştırmadan kalan kayıtlar varsa uygulama onları açar. Yedek almak için uygulamayı kapatıp bu dosyayı kopyalayın.

## Visual Studio 2022

[Kaynak kodu](../) indirin. Visual Studio Installer'da **.NET masaüstü geliştirme** iş yükünü ve .NET 8 SDK'yı seçin. Çözümü açıp NuGet paketlerini geri yükleyin. Ardından başlangıç projesini seçip F5'e basın.

| Çözüm | Başlangıç projesi | Gereklilik |
| --- | --- | --- |
| [ParkVision.sln](../ParkVision.sln) | App | Standart WinForms ve NuGet bağımlılıkları |
| [ParkVisionDX.sln](../ParkVisionDX.sln) | ParkVisionDX | DevExpress.Win.Grid ve DevExpress.Win.Charts 24.1.5 |

DevExpress çözümünde ilgili paketleri kendi lisanslı paket kaynağınızdan geri yükleyin. İki çözüm aynı SQLite dosyasını kullanır. Birini açmadan önce diğerini kapatın.

## İsteğe bağlı asistan bağlantısı

Doluluk tahmini ve yerel asistan internet olmadan çalışır. Gemini kullanmak için Ayarlar bölümünde kendi API anahtarınızı girin. Anahtarları proje dosyalarına eklemeyin. Uygulama yeniden açıldığında yerel asistanla başlar.

[Proje sayfası](../README.md) · [Proje raporu](../rapor/230541056_NTP_Rapor.pdf)
