using ParkVision;
int sayi = 0;
void Kontrol(bool ok, [System.Runtime.CompilerServices.CallerArgumentExpression("ok")] string ad = "")
{
    if (!ok) throw new Exception("Test başarısız: " + ad);
    Console.WriteLine($"{++sayi:00}   OK   {ad}");
}
using var db = new Otopark(":memory:", false);
var t = DateTime.Today.AddHours(9);
db.Gir("A01", "23 abc 123", "Otomobil", t);
foreach (var (yer, p) in new[] { ("A01", "23T99"), ("B01", "23ABC123") })
{
    bool engel = false;
    try { db.Gir(yer, p, "Minibüs", t); } catch (InvalidOperationException) { engel = true; }
    Kontrol(engel);
}
db.Fiyat = 70;
db.Cik(db.Oku().Single(), t.AddMinutes(61));
Kontrol(db.Oku().Single().TL == 80);
db.Uye("23ABC123", true);
db.Gir("A01", "23ABC123", "Minibüs", t.AddHours(2));
Kontrol(db.Oku().First().Hesap(t.AddHours(4)) == 0);
Kontrol(new Motosiklet(70).Ucret(TimeSpan.FromMinutes(60)) == 35);
Kontrol(new Minibus(70).Ucret(TimeSpan.FromMinutes(61)) == 280);
using var ornek = new Otopark(":memory:");
var liste = ornek.Oku();
Kontrol(liste.Count(k => k.Çıkış == null) == 23);
var model = new Tahmin(liste, DateTime.Today);
Kontrol(model.Bul(t.AddHours(4)) > model.Bul(t.AddHours(-6)));
Kontrol(Otopark.Plaka("23-abc 123") == "23ABC123");
bool hatali = false;
try { Otopark.Plaka("99AAA23"); } catch (ArgumentException) { hatali = true; }
Kontrol(hatali);
Kontrol(new Tahmin([], DateTime.Today).Bul(t) == null);
Kontrol(liste.GroupBy(x => x.Yer).All(g => g.OrderBy(x => x.Giriş).Zip(g.OrderBy(x => x.Giriş).Skip(1), (a, b) => a.Çıkış <= b.Giriş).All(x => x)));
var k = db.Oku().First();
db.Cik(k, t.AddHours(3));
bool tekrar = false;
try { db.Cik(k, t.AddHours(4)); } catch (InvalidOperationException) { tekrar = true; }
Kontrol(tekrar);
db.Uye("23ABC123", false);
Kontrol(db.Uyeler().Count == 0);
var dosya = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".db");
try
{
    using (var disk = new Otopark(dosya, false)) { disk.Gir("B02", "23KK23", "Otomobil", t); }
    using var yeniden = new Otopark(dosya, false);
    Kontrol(yeniden.Oku().Single().Yer == "B02");
}
finally
{
    Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
    File.Delete(dosya);
}
Durum durum = new(23, 33, new() { { "Pzt", 120 }, { "Sal", 180 } }, new() { { "12:00", 31 }, { "13:00", 40 } }, 40);
Kontrol(durum.YerelYanit("En yoğun saat?").Contains("13:00"));
Kontrol(durum.YerelYanit("Bu hafta gelir ne kadar?").Contains("300 TL"));
Kontrol(durum.YerelYanit("Kaç boş yer var?").Contains("37 yer"));
var mock = new Deneme();
using var http = new HttpClient(mock);
var ai = new GeminiAsistan(http, "test");
Kontrol((await ai.Yorumla(durum, "23 ABC 123")).StartsWith("Soru gönderilmedi") && mock.Istek == 0);
Kontrol((await ai.Yorumla(durum, "Gelir?")).Contains("Örnek yanıt") && mock.Istek == 1);
Kontrol((await ai.Yorumla(durum, "Gelir?")).Contains("Yerel analiz") && mock.Istek == 2);
Console.WriteLine($"{sayi} test geçti.");

sealed class Deneme : HttpMessageHandler
{
    public int Istek { get; private set; }
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken token)
    {
        Istek++;
        if (Istek == 2) return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.TooManyRequests));
        return Task.FromResult(new HttpResponseMessage
        {
            Content = new StringContent("""{"candidates":[{"content":{"parts":[{"text":"Örnek yanıt"}]}}]}""")
        });
    }
}
