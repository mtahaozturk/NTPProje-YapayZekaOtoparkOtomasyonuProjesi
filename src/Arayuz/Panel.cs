using SkiaSharp;
using ParkVision;
using static SkiaSharp.SKTextAlign;
namespace ParkVisionUI;
public sealed partial class Sahne
{
    void Ozet()
    {
        var d = e.Ozet;
        float gap = 18, top = b * .274f, hero = a * .485f, small = (a - hero - 2 * gap) / 2;
        Garaj(x, y, hero, top);
        Txt("Anlık doluluk", x + 24, y + top * .19f, 15, "#E2EBFF", true);
        Txt($"%{d.Dolu / 0.6:F1}", x + 21, y + top * .452f, Math.Clamp(top * .27f, 40, 57), White, true);
        Box(x + 24, y + top * .679f, hero * .35f, 7, "#50FFFFFF", 4);
        Box(x + 24, y + top * .679f, hero * .35f * d.Dolu / 60, 7, "#6EF0CC", 4);
        Txt($"{d.Dolu} dolu    /    {d.Bos} boş", x + 24, y + top * .84f, 14, White, true);
        Hit("map", x, y, hero, top);
        for (int i = 0; i < 2; i++)
        {
            var l = x + hero + gap + i * (small + gap); Card(l, y, small, top);
            string fg = i == 0 ? Green : Violet;
            Box(l + 18, y + 16, 36, 36, i == 0 ? "#DDF8EE" : "#EFEAFF", 11);
            Icon(i == 0 ? "wallet" : "enter", l + 36, y + 34, 20, fg);
            Txt(i == 0 ? "Bugünkü gelir" : "Bugünkü giriş", l + 65, y + 34, 14, Muted, true, Left, small - 73);
            Txt(i == 0 ? $"{d.Gelir.Last().Value:N0} TL" : $"{d.Giris} araç", l + 19, y + top * .535f, Math.Min(32, top * .19f), Ink, true, Left, small - 32);
            var count = e.Liste.Count(k => k.Çıkış?.Date == e.Simdi.Date);
            Txt(i == 0 ? $"Dün   {d.Gelir.SkipLast(1).Last().Value:N0} TL" : $"{count} araç çıkış yaptı", l + 19, y + top * .817f, 13, Muted, false, Left, small - 55);
            Icon("right", l + small - 25, y + top * .817f, 16, fg);
            Hit(i == 0 ? "incomes" : "logs", l, y, small, top);
        }
        float left = a * .61f, rl = x + left + gap, rw = a - left - gap, mid = y + top + gap, bot = b * .211f, ch = b - top - bot - 2 * gap;
        Card(x, mid, left, ch);
        Txt("Gelir akışı", x + 22, mid + 31, 17, Ink, true);
        Txt($"Son 7 gün   ·   {d.Gelir.Values.Sum():N0} TL", x + 22, mid + 56, 13, Muted);
        Link("revenue", "Raporu aç", x + left - 20, mid + 34);
        Grafik(d.Gelir, x + 24, mid + 81, left - 46, ch - 96);
        Card(rl, mid, rw, ch);
        Txt("Son hareketler", rl + 19, mid + 30, 17, Ink, true);
        Link("history", "Tümü", rl + rw - 18, mid + 30, 75);
        int n = Math.Clamp((int)((ch - 56) / 48), 3, 7); float rh = (ch - 64) / n;
        for (int i = 0; i < Math.Min(n, e.Hareket.Length); i++)
        {
            var k = e.Hareket[i]; var center = mid + 51 + rh * (i + .5f);
            if (i > 0) L(rl + 19, center - rh / 2, rl + rw - 19, center - rh / 2, Line);
            Box(rl + 18, center - 15, 30, 30, k.Giris ? "#E3F8F0" : Pale, 9);
            Icon(k.Giris ? "enter" : "out", rl + 33, center, 16, k.Giris ? Green : Blue);
            Txt(k.Kayit.Plaka, rl + 59, center, 13, Ink, true);
            Txt(k.Kayit.Yer, rl + rw * .48f, center, 12, Muted);
            Txt(k.Giris ? "Giriş" : "Çıkış", rl + rw * .64f, center, 12, k.Giris ? Green : Blue, true);
            Txt(k.An.ToString("HH:mm"), rl + rw - 19, center, 12, Muted, false, Right);
        }
        var low = y + b - bot; Card(x, low, a, bot);
        Box(x + 20, low + 19, 29, 29, Pale, 8); Icon("pulse", x + 34.5f, low + 33.5f, 18, Blue);
        Txt("Yoğunluk tahmini", x + 60, low + 34, 16, Ink, true);
        Txt(d.Zirve.Value == 0 ? "Yoğunluk beklenmiyor" : $"En yoğun saat   {d.Zirve.Key}", x + 22, low + bot * .54f, 14, Muted);
        Link("forecast", "Tahminleri incele", x + 164, low + bot - 25, 143);
        L(x + a * .285f, low + 20, x + a * .285f, low + bot - 20, Line);
        Sutun(x + a * .307f, low + 12, a * .67f, bot - 22, false);
    }
    void Grafik(Dictionary<string, int> data, float l, float t, float width, float high)
    {
        float max = data.Values.Max();
        var div = max > 8000 ? 2000 : max > 3000 ? 1000 : max > 1000 ? 500 : max > 300 ? 100 : max > 100 ? 50 : 10;
        max = Math.Max(1, MathF.Ceiling(max / 4 / div)) * div * 4;
        float margin = 49, step = (width - margin - 22) / 6, hh = high - 34;
        for (int i = 0; i <= 4; i++)
        {
            float yy = t + hh * i / 4;
            Txt((max * (4 - i) / 4).ToString("N0"), l + margin - 11, yy, 11, Muted, false, Right, margin - 8);
            L(l + margin, yy, l + width - 12, yy, "#E7ECF4");
        }
        using var path = new SKPath(); float old = 0;
        for (int j = 0; j < 7; j++)
        {
            float px = l + margin + j * step, py = t + hh * (1 - data.Values.ElementAt(j) / max);
            if (j == 0) path.MoveTo(px, py); else path.CubicTo(px - step * .55f, old, px - step * .45f, py, px, py); old = py;
        }
        using var pen = Boya(Blue, 3); c.DrawPath(path, pen);
        path.LineTo(l + margin + step * 6, t + hh); path.LineTo(l + margin, t + hh); path.Close();
        using var shade = SKShader.CreateLinearGradient(new(l, t), new(l, t + hh), new SKColor[] { R("#4B4974FF"), R("#034974FF") }, null, SKShaderTileMode.Clamp);
        using var wash = Boya(Blue); wash.Shader = shade; c.DrawPath(path, wash);
        int shown = data.Values.ToList().IndexOf(data.Values.Max());
        for (int j = 0; j < 7; j++) if (hot == "day" + j) shown = j;
        for (int j = 0; j < 7; j++)
        {
            float px = l + margin + j * step, py = t + hh * (1 - data.Values.ElementAt(j) / max);
            Dot(px, py, j == shown ? 6 : 4, Blue); Dot(px, py, j == shown ? 3 : 2, White);
            Txt(data.Keys.ElementAt(j), px, t + hh + 22, 11.5f, j == shown ? Blue : Muted, j == shown, Center, step - 4);
            Hit("day" + j, px - 16, t - 6, 32, hh + 32);
            if (j == shown)
            {
                float anchor = Math.Clamp(px, l + 54, l + width - 43), ty = py - 31;
                Box(anchor - 40, ty, 80, 23, Ink, 7);
                Txt(data.Values.ElementAt(j).ToString("N0") + (e.GrafikAdet && e.Sayfa == 4 ? "" : " TL"), anchor, ty + 11.5f, 11, White, true, Center, 72);
            }
        }
    }
    void Sutun(float l, float t, float width, float high, bool buyuk)
    {
        float step = width / 8, cap = Math.Max(1, e.Ozet.Zirve.Value);
        int j = 0;
        foreach (var (time, value) in e.Ozet.Beklenti)
        {
            bool sec = time == e.Ozet.Zirve.Key && value > 0;
            float cx = l + (j++ + .5f) * step, bottom = t + high - 26, bar = Math.Max(3, (high - 52) * value / cap), bw = Math.Min(step * .55f, buyuk ? 62 : 42);
            Box(cx - bw / 2, bottom - bar, bw, bar, sec ? Blue : "#B8CBFF", Math.Min(bar / 2, 6));
            Txt(value.ToString(), cx, bottom - bar - 12, buyuk ? 14 : 12, sec ? Blue : Ink, true, Center);
            Txt(time, cx, bottom + 18, buyuk ? 13 : 11, sec ? Blue : Muted, sec, Center);
        }
    }
}
