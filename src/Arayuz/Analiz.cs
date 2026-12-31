using ParkVision;
using static SkiaSharp.SKTextAlign;
namespace ParkVisionUI;
public sealed partial class Sahne
{
    public static readonly string[] Sorular = ["Kaç boş yer var?", "En yoğun saat hangisi?", "Son 7 günün geliri ne kadar?", "Tarife nasıl hesaplanır?"];
    void Asistan()
    {
        float high = b * .465f, rw = a * .267f, l = x + a - rw;
        var d = e.Ozet;
        Card(x, y, a - rw - 16, high);
        Txt("Beklenen araç sayısı", x + 24, y + 31, 18, Ink, true);
        Txt("Önümüzdeki 8 saat", l - 40, y + 31, 13, Muted, false, Right);
        Sutun(x + 15, y + 69, a - rw - 46, high - 87, true);
        Grad(l, y, rw, high, "#193CAC", "#496EFC", 18);
        c.Save();
        using (var rr = new SkiaSharp.SKRoundRect(B(l, y, rw, high), 18)) c.ClipRoundRect(rr);
        for (int i = 0; i < 13; i++) Dot(l + rw + 30, y + high * .95f, 60 + i * 9, "#22FFFFFF", 1);
        c.Restore();
        Icon("clock", l + 31, y + 34, 21, "#BBD9FF");
        Txt("En yoğun saat", l + 51, y + 34, 15, White, true);
        Txt(d.Zirve.Value == 0 ? "—" : d.Zirve.Key, l + 21, y + high * .42f, 42, White, true);
        Txt($"{d.Zirve.Value} araç bekleniyor", l + 23, y + high * .63f, 15, White, true);
        Box(l + 23, y + high * .76f, rw - 46, 6, "#46FFFFFF", 3);
        Box(l + 23, y + high * .76f, (rw - 46) * d.Zirve.Value / 60, 6, "#64EACE", 3);
        Txt($"Yaklaşık {60 - d.Zirve.Value} boş yer", l + 23, y + high * .884f, 13, "#EBF1FF");
        float t = y + high + 18, end = y + b;
        Card(x, t, a, b - high - 18);
        Box(x + 23, t + 21, 34, 34, Pale, 11); Icon("chat", x + 40, t + 38, 18, Blue);
        Txt("Park asistanı", x + 69, t + 38, 17, Ink, true);
        if (e.SonSoru != "") Txt(e.SonSoru, x + a - 24, t + 38, 14, Blue, true, Right, a - 265);
        var answer = e.Bekliyor ? "Yanıt hazırlanıyor…" : e.Yanit == "" ? d.Yogunluk + "\n" + d.Ozet : e.Yanit;
        Lines(answer, x + 25, t + 74, a - 54, end - t - 225, 15, Ink);
        float bw = (a - 74) / 4;
        for (int i = 0; i < 4; i++) Btn("ask" + i, Sorular[i], x + 24 + i * (bw + 9), end - 125, bw, 36, "", false, Blue);
        Alan(x + 24, end - 72, a - 185, "Otopark hakkında bir soru sor", "chat", 50);
        Btn("send", "Gönder", x + a - 148, end - 72, 124, 50, "send", true);
    }
    void Gelir()
    {
        var d = e.Ozet;
        float card = (a - 32) / 3, high = b * .216f;
        int sayi = e.Liste.Count(k => k.Çıkış?.Date >= e.Simdi.Date.AddDays(-6) && k.Çıkış?.Date <= e.Simdi.Date);
        string[] ad = ["Toplam gelir", "Tamamlanan park", "Ortalama tahsilat"];
        string[] say = [$"{d.Gelir.Values.Sum():N0} TL", sayi.ToString("N0"), $"{(sayi == 0 ? 0 : d.Gelir.Values.Sum() / (double)sayi):N2} TL"];
        for (int i = 0; i < 3; i++)
        {
            float l = x + i * (card + 16);
            Card(l, y, card, high); Box(l + 18, y + 16, 32, 32, i == 0 ? "#DFF8F0" : i == 1 ? Pale : "#F1EBFF", 10);
            Icon(i == 0 ? "wallet" : i == 1 ? "check" : "chart", l + 34, y + 32, 17, i == 0 ? Green : i == 1 ? Blue : Violet);
            Txt(ad[i], l + 63, y + 32, 14, Muted, true);
            Txt(say[i], l + 21, y + high * .681f, 28, Ink, true);
        }
        var t = y + high + 18; var h2 = b - high - 83;
        Card(x, t, a, h2);
        Txt("Son 7 gün", x + 23, t + 32, 18, Ink, true);
        Txt($"{e.Simdi.AddDays(-6):dd MMMM} – {e.Simdi:dd MMMM yyyy}", x + 145, t + 32, 13, Muted);
        Btn("sum", "Gelir", x + a - 233, t + 15, 90, 35, "", !e.GrafikAdet);
        Btn("count", "Araç girişi", x + a - 135, t + 15, 114, 35, "", e.GrafikAdet);
        p.Grafik = B(x + 22, t + 71, a - 44, h2 - 88);
        Grafik(e.Haftalik(e.GrafikAdet), x + 24, t + 86, a - 48, h2 - 105);
        Btn("csv", "Tüm kayıtlar · CSV", x + a - 381, y + b - 46, 184, 45, "download");
        Btn("print", "Yazdır / PDF", x + a - 183, y + b - 46, 183, 45, "file", true);
    }
    void Fiyat()
    {
        float kw = (a - 32) / 3, kh = b * .36f;
        string[] labels = ["Standart tarife", "Yarım tarife", "Çift tarife"];
        for (int i = 0; i < 3; i++)
        {
            var l = x + i * (kw + 16);
            Card(l, y, kw, kh);
            Txt(Ekran.Turler[i], l + 20, y + 35, 18, Ink, true);
            MiniArac(l + kw - 59, y + 37, 74, 2 * i, Ekran.Turler[i]);
            var para = Arac.Sec(Ekran.Turler[i], e.Ozet.Saatlik).Ucret(TimeSpan.FromHours(1));
            Txt($"{para} TL", l + 20, y + kh * .54f, 30, Blue, true);
            Txt(labels[i] + "    /    İlk saat", l + 20, y + kh - 36, 13, Muted);
        }
        float t = y + kh + 20, alt = b - kh - 20;
        Card(x, t, a, alt);
        Txt("Süreye göre ücret", x + 22, t + 34, 18, Ink, true);
        Btn("price", "Tarifeyi düzenle", x + a - 206, t + 14, 182, 42, "settings", true);
        string[] tip = ["Araç türü", "1 saat", "2 saat", "3 saat", "6 saat", "12 saat", "24 saat"];
        float row = (alt - 139) / 4;
        for (int i = 0; i < 4; i++)
        {
            float v = t + 79 + row * i;
            if (i == 0) Box(x + 20, v, a - 40, row, Bg, 9); else if (i != 3) L(x + 22, v + row, x + a - 22, v + row, Line);
            for (int j = 0; j < 7; j++)
            {
                string val = i == 0 ? tip[j] : j == 0 ? Ekran.Turler[i - 1] : Arac.Sec(Ekran.Turler[i - 1], e.Ozet.Saatlik).Ucret(TimeSpan.FromHours(new[] { 0, 1, 2, 3, 6, 12, 24 }[j])).ToString("N0") + " TL";
                Txt(val, j == 0 ? x + 35 : x + 35 + (a - 70) * (.24f + .152f * (j - 1)), v + row / 2, 14, i == 0 ? Muted : Ink, i == 0 || j == 0, j == 0 ? Left : Right);
            }
        }
        Txt("Başlanan her saat ücretlendirilir. Aboneler ücretsiz park eder.", x + 26, t + alt - 29, 13, Muted);
    }
}
