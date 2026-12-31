using ParkVision;
using SkiaSharp;
namespace ParkVisionUI;

// Ekranların aynı anı göstermesi için kayıtlar ve özetler birlikte yenilenir.
public sealed class Ekran
{
    public int Sayfa, Filtre, Tur, Kaydir, Secili = -1;
    public string KartPlaka = "", Arama = "", Pencere = "", Alan = "", Hata = "", Soru = "", Yanit = "", Bildirim = "", Taslak = "", SonSoru = "";
    public bool Tam, Bekliyor;
    public DateTime Simdi;
    public List<Kayit> Liste = [];
    public List<string> Uyeler = [];
    public Dictionary<string, Kayit> Dolu = [];
    public Durum Ozet = null!;
    public (DateTime An, Kayit Kayit, bool Giris)[] Hareket = [];
    public static readonly string[] Turler = ["Otomobil", "Motosiklet", "Minibüs"];
    public DateTime CikisAni;
    public bool GrafikAdet;
    public void Yenile(Otopark db, DateTime an)
    {
        Simdi = an;
        Liste = db.Oku();
        Uyeler = db.Uyeler();
        Dolu = Liste.Where(k => k.Çıkış == null).ToDictionary(k => k.Yer);
        var model = new Tahmin(Liste, an.Date);
        var gelecek = Enumerable.Range(1, 8).Select(i => an.Date.AddHours(an.Hour + i))
            .ToDictionary(t => t.ToString("HH:mm"), t => model.Bul(t) ?? 0);
        Ozet = new Durum(Dolu.Count, Liste.Count(k => k.Giriş.Date == an.Date), Haftalik(false), gelecek, db.Fiyat);
        Hareket = Liste.Select(k => (An: k.Giriş, Kayit: k, Giris: true))
            .Concat(Liste.Where(k => k.Çıkış != null).Select(k => (k.Çıkış!.Value, k, false)))
            .OrderByDescending(z => z.Item1).Take(15).ToArray();
    }
    public Dictionary<string, int> Haftalik(bool adet) => Enumerable.Range(-6, 7).Select(i => Simdi.Date.AddDays(i))
        .ToDictionary(g => g.ToString("dd MMM"), g => adet ? Liste.Count(k => k.Giriş.Date == g) : Liste.Where(k => k.Çıkış?.Date == g).Sum(k => k.TL));
    public static string Normal(string t) => t.Replace(" ", "").Replace("-", "").ToUpperInvariant();
    public bool Uyuyor(string yer, string plaka) => (yer + ":" + plaka).Contains(Normal(Arama), StringComparison.OrdinalIgnoreCase);
    public List<Kayit> Sonuc() => Liste.Where(k => Uyuyor(k.Yer, k.Plaka) && (Filtre == 0 || (Filtre == 1) == (k.Çıkış == null))).ToList();
}
public record Bolge(string Id, SKRect Yer);
public class Plan
{
    public List<Bolge> Hedefler = [];
    public SKRect? Giris, Tablo, Grafik;
    public string Ipucu = "";
    public float Olcek;
    public string Bul(float x, float y) => Hedefler.LastOrDefault(k => k.Yer.Contains(x / Olcek, y / Olcek))?.Id ?? "";
}
