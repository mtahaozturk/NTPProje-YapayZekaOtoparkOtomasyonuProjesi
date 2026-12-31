using SkiaSharp;
using System.Reflection;
using System.Globalization;
using ParkVision;
using static SkiaSharp.SKTextAlign;
namespace ParkVisionUI;
public sealed partial class Sahne
{
    readonly Ekran e;
    readonly SKCanvas c;
    readonly Plan p = new();
    readonly string hot;
    readonly bool ornek;
    readonly float w, h, x, y, a, b, nav;
    const string Ink = "#101D38", Muted = "#61708C", Line = "#E1E7F1", Bg = "#F3F6FB", White = "#FFFFFF", Blue = "#335BF6", Green = "#008762", Red = "#CE495B", Violet = "#714BE2", Pale = "#EDF2FF";
    static readonly SKTypeface regular = Face("Inter_400Regular"), bold = Face("Inter_700Bold");
    static SKTypeface Face(string name)
    {
        using var s = typeof(Sahne).Assembly.GetManifestResourceStream("Arayuz.Fonts." + name + ".ttf")!;
        return SKTypeface.FromStream(s);
    }
    static SKColor R(string t) => SKColor.Parse(t);
    static SKRect B(float x, float y, float w, float h) => SKRect.Create(x, y, w, h);
    static SKPaint Boya(string t, float lw = 0) => new() { IsAntialias = true, Color = R(t), Style = lw > 0 ? SKPaintStyle.Stroke : SKPaintStyle.Fill, StrokeWidth = lw, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round };
    void Box(float l, float t, float width, float height, string renk, float r = 0, float lw = 0)
    {
        if (width <= 0 || height <= 0) return;
        using var pen = Boya(renk, lw);
        c.DrawRoundRect(B(l, t, width, height), r, r, pen);
    }
    void Grad(float l, float t, float width, float height, string bas, string son, float r = 0, bool dik = false)
    {
        using var pen = Boya(bas);
        using var grad = SKShader.CreateLinearGradient(new(l, t), new(dik ? l : l + width, t + height), new SKColor[] { R(bas), R(son) }, null, SKShaderTileMode.Clamp);
        pen.Shader = grad; c.DrawRoundRect(B(l, t, width, height), r, r, pen);
    }
    void Dot(float l, float t, float radius, string renk, float lw = 0)
    { using var pen = Boya(renk, lw); c.DrawCircle(l, t, radius, pen); }
    void L(float l, float t, float u, float v, string renk, float lw = 1)
    { using var pen = Boya(renk, lw); c.DrawLine(l, t, u, v, pen); }
    void Path(string svg, string renk, float lw = 0)
    {
        using var path = SKPath.ParseSvgPathData(svg); using var pen = Boya(renk, lw); c.DrawPath(path, pen);
    }
    void Poly(string fill, params float[] xy)
    {
        using var path = new SKPath(); path.MoveTo(xy[0], xy[1]);
        for (int i = 2; i < xy.Length; i += 2) path.LineTo(xy[i], xy[i + 1]);
        path.Close(); using var pen = Boya(fill); c.DrawPath(path, pen);
    }
    void Txt(string t, float l, float mid, float fs = 14, string renk = Ink, bool strong = false, SKTextAlign align = Left, float max = 2000)
    {
        if (string.IsNullOrEmpty(t)) return;
        using var font = new SKFont(strong ? bold : regular, fs) { Subpixel = true, Edging = SKFontEdging.Antialias, Hinting = SKFontHinting.Slight };
        float size = font.MeasureText(t);
        if (size > max) font.Size *= max / size;
        using var brush = Boya(renk);
        c.DrawText(t, l, mid + font.Size * .36f, align, font, brush);
    }
    void Lines(string txt, float l, float t, float width, float high, float fs = 15, string color = Ink)
    {
        using var font = new SKFont(regular, fs);
        var lines = new List<string>();
        foreach (var s in txt.Replace("\r", "").Split('\n'))
        {
            var line = "";
            foreach (var key in s.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var next = line.Length == 0 ? key : line + " " + key;
                if (line.Length > 0 && font.MeasureText(next) > width) { lines.Add(line); line = key; } else line = next;
            }
            lines.Add(line);
        }
        var step = Math.Min(fs * 1.53f, high / lines.Count);
        for (int i = 0; i < lines.Count; i++) Txt(lines[i], l, t + (i + .5f) * step, Math.Min(fs, step * .81f), color, false, Left, width);
    }
    void Card(float l, float t, float width, float height)
    {
        Box(l, t + 3, width, height, "#080F2555", 18);
        Box(l, t, width, height, White, 18); Box(l + .5f, t + .5f, width - 1, height - 1, Line, 18, 1);
    }
    void Hit(string id, float l, float t, float width, float height)
    {
        var rect = B(l, t, width, height);
        p.Hedefler.Add(new(id, rect));
        if (e.Secili == p.Hedefler.Count - 1) Box(l + 2, t + 2, width - 4, height - 4, "#569AFF", 9, 2);
    }
    void Btn(string id, string title, float l, float t, float width, float height, string icon = "", bool solid = false, string fg = Blue)
    {
        bool hov = hot == id; string col = solid ? White : fg;
        Box(l, t, width, height, solid ? (hov ? "#2445D4" : fg) : hov ? Pale : White, 11);
        if (!solid) Box(l + .5f, t + .5f, width - 1, height - 1, hov ? "#B5C9FF" : "#D8E0EE", 11, 1);
        if (icon != "") Icon(icon, title == "" ? l + width / 2 : l + 20, t + height / 2, 18, col);
        Txt(title, l + width / 2 + (icon != "" ? 10 : 0), t + height / 2, 13, col, true, Center, width - (icon != "" ? 40 : 14));
        Hit(id, l, t, width, height);
    }
    void Link(string id, string text, float right, float cy, float width = 114)
    {
        Txt(text, right - 20, cy, 13, hot == id ? Ink : Blue, true, Right, width - 22);
        Icon("right", right - 6, cy, 14, Blue); Hit(id, right - width, cy - 15, width + 4, 30);
    }
    void Alan(float left, float top, float width, string placeholder, string icon = "", float high = 44)
    {
        Box(left, top, width, high, White, 10); Box(left, top, width, high, Line, 10, 1.4f);
        var pad = icon == "" ? 14 : 42;
        if (icon != "") Icon(icon, left + 21, top + high / 2, 18, Muted);
        p.Giris = B(left + pad, top + high / 2 - 12, width - pad - 10, 24); p.Ipucu = placeholder;
        Hit("focus", left, top, width, high);
        if (ornek) Txt(placeholder, left + pad, top + high / 2, 14, Muted, false, Left, width - pad - 12);
    }

    Sahne(SKCanvas canvas, Ekran model, int px, int py, string hover, bool proof, float dpi)
    {
        c = canvas; e = model; hot = hover; ornek = proof;
        float scale = Math.Min(px / 1120f, py / 680f);
        p.Olcek = Math.Min(scale, Math.Max(dpi, Math.Min(px / 1440f, py / 834f)));
        w = px / p.Olcek; h = py / p.Olcek;
        nav = w < 1230 ? 192 : Math.Clamp(w * .162f, 208, 264);
        float pad = Math.Clamp(w * .022f, 22, 44);
        x = nav + pad; y = Math.Clamp(h * .118f, 85, 114); a = w - x - pad; b = h - y - 24;
    }
    public static Plan Ciz(SKCanvas canvas, Ekran model, int width, int height, string hover = "", bool proof = false, float dpi = 1)
    {
        var s = new Sahne(canvas, model, width, height, hover, proof, dpi);
        canvas.Clear(R(Bg)); canvas.Save(); canvas.Scale(s.p.Olcek);
        s.Kabuk();
        switch (model.Sayfa)
        {
            case 0: s.Ozet(); break;
            case 1: s.Harita(); break;
            case 2: s.Kayitlar(); break;
            case 3: s.Abone(); break;
            case 4: s.Gelir(); break;
            case 5: s.Asistan(); break;
            case 6: s.Fiyat(); break;
        }
        if (model.Pencere != "") s.Dialog();
        else if (model.Bildirim != "")
        {
            float l = s.w / 2 - 194, t = s.h - 74;
            s.Box(l, t, 388, 50, Ink, 14); s.Icon("check", l + 26, t + 25, 20, "#63E6C0");
            s.Txt(model.Bildirim, l + 48, t + 25, 14, White, true, Left, 318);
        }
        canvas.Restore(); return s.p;
    }
}
