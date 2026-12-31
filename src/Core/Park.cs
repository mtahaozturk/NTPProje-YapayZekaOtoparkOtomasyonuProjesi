using Microsoft.Data.Sqlite;
using System.Text.RegularExpressions;
namespace ParkVision;

public interface ITarife { int Ucret(TimeSpan sure); }
public abstract class Arac(int saatlik) : ITarife
{
    protected int Saatlik { get; } = saatlik;
    public virtual int Ucret(TimeSpan sure) => Math.Max(1, (int)Math.Ceiling(sure.TotalHours)) * Saatlik;
    public static Arac Sec(string tip, int fiyat) => tip switch
    {
        "Otomobil" => new Otomobil(fiyat),
        "Motosiklet" => new Motosiklet(fiyat),
        "Minibüs" => new Minibus(fiyat),
        _ => throw new ArgumentException("Araç türünü seçin.")
    };
}
public class Otomobil(int fiyat) : Arac(fiyat);
public class Motosiklet(int fiyat) : Arac(fiyat)
{
    public override int Ucret(TimeSpan sure) => (base.Ucret(sure) + 1) / 2;
}
public class Minibus(int fiyat) : Arac(fiyat)
{
    public override int Ucret(TimeSpan sure) => base.Ucret(sure) * 2;
}
public record Kayit(long No, string Yer, string Plaka, string Tür, DateTime Giriş, DateTime? Çıkış, int TL, int Tarife, bool Abone)
{
    public int Hesap(DateTime an) => Abone ? 0 : Arac.Sec(Tür, Tarife).Ucret(an - Giriş);
}
public sealed class Otopark : IDisposable
{
    private readonly SqliteConnection db;
    public static readonly string[] Yerler = Enumerable.Range(0, 60).Select(i => $"{(char)('A' + i / 10)}{i % 10 + 1:00}").ToArray();
    public Otopark(string dosya, bool demo = true)
    {
        db = new(new SqliteConnectionStringBuilder { DataSource = dosya }.ToString());
        db.Open();
        Yaz("""
        CREATE TABLE IF NOT EXISTS park(id INTEGER PRIMARY KEY,yer TEXT,plaka TEXT,tip TEXT,giris INTEGER,cikis INTEGER,tl INTEGER,fiyat INTEGER,abone INTEGER);
        CREATE UNIQUE INDEX IF NOT EXISTS aktif ON park(plaka) WHERE cikis IS NULL;
        CREATE UNIQUE INDEX IF NOT EXISTS dolu ON park(yer) WHERE cikis IS NULL;
        CREATE TABLE IF NOT EXISTS uyeler(plaka TEXT PRIMARY KEY);
        CREATE TABLE IF NOT EXISTS ayar(id INTEGER PRIMARY KEY,fiyat INTEGER);
        INSERT OR IGNORE INTO ayar VALUES(1,40);
        """);
        if (demo && Oku().Count == 0) Ornek();
    }
    public void Dispose() => db.Dispose();
    private int Yaz(string sql, params object[] args)
    {
        using var c = db.CreateCommand(); c.CommandText = sql;
        for (int i = 0; i < args.Length; i++) c.Parameters.AddWithValue("@p" + i, args[i]);
        return c.ExecuteNonQuery();
    }
    public int Fiyat
    {
        get { using var c = db.CreateCommand(); c.CommandText = "SELECT fiyat FROM ayar"; return Convert.ToInt32(c.ExecuteScalar()); }
        set { if (value is < 1 or > 1000) throw new ArgumentException("1–1000 TL aralığını kullanın."); Yaz("UPDATE ayar SET fiyat=@p0", value); }
    }
    public List<Kayit> Oku()
    {
        using var c = db.CreateCommand(); c.CommandText = "SELECT * FROM park ORDER BY giris DESC";
        using var r = c.ExecuteReader(); List<Kayit> liste = [];
        while (r.Read()) liste.Add(new(r.GetInt64(0), r.GetString(1), r.GetString(2), r.GetString(3), new(r.GetInt64(4)), r.IsDBNull(5) ? null : new DateTime(r.GetInt64(5)), r.GetInt32(6), r.GetInt32(7), r.GetBoolean(8)));
        return liste;
    }
    public List<string> Uyeler()
    {
        using var c = db.CreateCommand(); c.CommandText = "SELECT plaka FROM uyeler ORDER BY plaka";
        using var r = c.ExecuteReader(); List<string> a = []; while (r.Read()) a.Add(r.GetString(0)); return a;
    }
    public static string Plaka(string p)
    {
        p = p.ToUpperInvariant().Replace(" ", "").Replace("-", "");
        if (!Regex.IsMatch(p, @"\A(0[1-9]|[1-7][0-9]|8[01])[A-Z]{1,3}[0-9]{2,5}\z") || p.Length > 9)
            throw new ArgumentException("Örnek plaka biçimi: 23 ABC 123");
        return p;
    }
    public void Uye(string p, bool ekle) => Yaz(ekle ? "INSERT OR IGNORE INTO uyeler VALUES(@p0)" : "DELETE FROM uyeler WHERE plaka=@p0", Plaka(p));
    public void Gir(string yer, string p, string tip, DateTime an)
    {
        p = Plaka(p); if (!Yerler.Contains(yer)) throw new ArgumentException("Geçersiz yer.");
        int f = Fiyat; Arac.Sec(tip, f);
        try { Yaz("INSERT INTO park VALUES(NULL,@p0,@p1,@p2,@p3,NULL,0,@p4,@p5)", yer, p, tip, an.Ticks, f, Uyeler().Contains(p)); }
        catch (SqliteException e) when (e.SqliteErrorCode == 19) { throw new InvalidOperationException("Plaka zaten içeride veya park yeri dolu."); }
    }
    public void Cik(Kayit k, DateTime an)
    {
        if (an < k.Giriş) throw new ArgumentException("Çıkış girişten önce olamaz.");
        if (Yaz("UPDATE park SET cikis=@p0, tl=@p1 WHERE id=@p2 AND cikis IS NULL", an.Ticks, k.Hesap(an), k.No) == 0)
            throw new InvalidOperationException("Bu kaydın çıkışı daha önce yapılmış. Listeyi yenile.");
    }
    private void Ornek()
    {
        var rng = new Random(23); var simdi = DateTime.Now;
        // Örnek aktif girişler bir önceki park işlemiyle çakışmamalı.
        var sonCikis = new DateTime[60];
        Yaz("BEGIN");
        Uye("23 PV 101", true);
        for (int d = 63; d >= 0; d--)
            for (int i = 0; i < 60; i++)
            {
                var gun = simdi.Date.AddDays(-d);
                if (rng.NextDouble() > (gun.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? .52 : .88)) continue;
                var g = gun.AddMinutes(rng.Next(390, 780)); var son = g.AddMinutes(rng.Next(80, 550));
                if (son >= simdi.AddMinutes(-2)) continue;
                sonCikis[i] = son;
                var tip = new[] { "Otomobil", "Otomobil", "Motosiklet", "Minibüs" }[rng.Next(4)];
                Yaz("INSERT INTO park VALUES(NULL,@p0,@p1,@p2,@p3,@p4,@p5,40,0)", Yerler[i], $"23PV{i + 200}", tip, g.Ticks, son.Ticks, Arac.Sec(tip, 40).Ucret(son - g));
            }
        foreach (int i in Enumerable.Range(0, 60).OrderBy(_ => rng.Next()).Take(23))
        {
            var giris = simdi.AddMinutes(-rng.Next(1, 180));
            if (giris < sonCikis[i]) giris = sonCikis[i].AddMinutes(1);
            Gir(Yerler[i], $"23PV{i + 100}", new[] { "Otomobil", "Otomobil", "Motosiklet", "Minibüs" }[i % 4], giris);
        }
        Yaz("COMMIT");
    }
}
// Aynı haftalık zaman dilimine en yakın sekiz geçmiş saatten regresyon.
public class Tahmin
{
    readonly List<(int Saat, int Sayı)> veri = [];
    static int Saat(DateTime t) => (int)t.DayOfWeek * 24 + t.Hour;
    public Tahmin(List<Kayit> liste, DateTime bugun)
    {
        if (liste.Count == 0) return;
        var bas = liste.Min(k => k.Giriş).Date;
        if (bas < bugun.Date.AddDays(-56)) bas = bugun.Date.AddDays(-56);
        // Saatleri sırayla gez. Her giriş ve çıkışı yalnızca bir kez say.
        var girisler = liste.Select(k => k.Giriş).Order().ToArray();
        var cikislar = liste.Where(k => k.Çıkış.HasValue).Select(k => k.Çıkış!.Value).Order().ToArray();
        int g = 0, c = 0;
        for (var t = bas; t < bugun.Date; t = t.AddHours(1))
        {
            while (g < girisler.Length && girisler[g] <= t) g++;
            while (c < cikislar.Length && cikislar[c] <= t) c++;
            veri.Add((Saat(t), g - c));
        }
    }
    public int? Bul(DateTime an) => veri.Count == 0 ? null : (int)Math.Round(veri.OrderBy(v =>
    {
        int fark = Math.Abs(v.Saat - Saat(an)); return Math.Min(fark, 168 - fark);
    }).Take(8).Average(x => x.Sayı));
}
