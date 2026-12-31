using ParkVision;
using static SkiaSharp.SKTextAlign;
namespace ParkVisionUI;
public sealed partial class Sahne
{
    void Filtreler(bool harita)
    {
        Card(x, y, a, 74);
        Alan(x + 16, y + 15, Math.Min(345, a * .31f), "Plaka veya park yeri ara", "search");
        var items = harita ? new[] { "Tümü", "Boş", "Dolu" } : new[] { "Tümü", "İçeride", "Çıkış yaptı" };
        float l = x + a - 305;
        Box(l - 4, y + 14, 292, 46, Bg, 11);
        for (int i = 0; i < 3; i++)
        {
            bool sec = e.Filtre == i;
            if (sec || hot == "filter" + i) Box(l + 95 * i, y + 18, 94, 38, sec ? White : Pale, 8);
            Txt(items[i], l + 95 * i + 47, y + 37, 13, sec ? Blue : Muted, sec, Center);
            Hit("filter" + i, l + i * 95, y + 18, 94, 38);
        }
        if (harita)
        {
            Dot(l - 205, y + 37, 5, "#15B58D"); Txt($"{e.Ozet.Bos} boş", l - 192, y + 37, 14, Green, true);
            Dot(l - 108, y + 37, 5, Blue); Txt($"{e.Ozet.Dolu} dolu", l - 95, y + 37, 14, Blue, true);
        }
        else Txt(e.Sonuc().Count.ToString("N0") + " kayıt", l - 30, y + 37, 13, Muted, true, Right);
    }
    void Harita()
    {
        Filtreler(true);
        float t = y + 90, high = b - 90, road = Math.Clamp(high * .052f, 23, 40), cw = (a - 32) / 10, rh = (high - 24 - road * 2) / 6;
        Card(x, t, a, high);
        for (int i = 0; i < 2; i++)
        {
            float j = t + 12 + rh * (2 * i + 2) + road * i;
            for (float u = x + 28; u < x + a - 30; u += 22) L(u, j + road / 2, u + 9, j + road / 2, "#CDD6E6", 1.6f);
            foreach (float f in new[] { .21f, .5f, .79f })
            {
                float cx = x + f * a, cy = j + road / 2;
                Box(cx - 20, j, 40, road, White);
                c.Save(); c.Translate(cx, cy); if (i == 1) c.RotateDegrees(180);
                Icon("right", 0, 0, 19, "#8797B9"); c.Restore();
            }
        }
        for (int i = 0; i < 60; i++)
        {
            string id = Otopark.Yerler[i];
            bool dolu = e.Dolu.TryGetValue(id, out var k);
            float l = x + 16 + i % 10 * cw + 4, top = t + 12 + i / 10 * rh + (i / 20) * road + 4, u = cw - 8, v = rh - 8, cx = l + u / 2;
            if ((e.Filtre == 1 && dolu) || (e.Filtre == 2 && !dolu) || !e.Uyuyor(id, k?.Plaka ?? ""))
            {
                Box(l, top, u, v, "#F6F8FC", 10); Txt(id, cx, top + v * .5f, 12, "#A1AEC3", false, Center); continue;
            }
            bool hv = hot == id;
            Box(l, top, u, v, dolu ? hv ? "#DAE5FF" : "#EDF2FF" : hv ? "#D1F9E8" : "#F0FBF7", 11);
            Box(l, top, u, v, hv ? (dolu ? Blue : Green) : dolu ? "#D6E2FE" : "#C8EBDF", 11, hv ? 2 : 1);
            Txt(id, cx, top + v * .19f, 12, dolu ? "#3354B5" : Green, true, Center);
            if (dolu)
            {
                MiniArac(cx, top + v * .515f, Math.Min(u * .72f, v * .74f), i, k!.Tür);
                Txt(hv ? "Çıkış yap" : k.Plaka, cx, top + v * .83f, Math.Min(v * .18f, 12), Ink, true, Center, u - 5);
            }
            else
            {
                Icon("plus", cx, top + v * .51f, Math.Min(18, v * .28f), "#39A480");
                Txt(hv ? "Giriş yap" : "Boş", cx, top + v * .81f, 11, Green, false, Center);
            }
            Hit(id, l, top, u, v);
        }
    }
    void Kayitlar()
    {
        Filtreler(false);
        var t = y + 91;
        Card(x, t, a, b - 91);
        p.Tablo = B(x + 12, t + 12, a - 24, b - 115);
        if (ornek)
        {
            string[] columns = ["Plaka", "Yer", "Araç", "Giriş", "Çıkış", "Tutar"];
            float[] pos = [.035f, .21f, .32f, .48f, .7f, .88f];
            Box(x + 14, t + 14, a - 28, 42, Bg, 8);
            for (int z = 0; z < 6; z++) Txt(columns[z], x + a * pos[z], t + 35, 13, Muted, true);
            int i = 0;
            foreach (var k in e.Sonuc().Take((int)((b - 158) / 45)))
            {
                float yy = t + 79 + 45 * i++;
                string[] row = [k.Plaka, k.Yer, k.Tür, k.Giriş.ToString("dd MMM HH:mm"), k.Çıkış?.ToString("dd MMM HH:mm") ?? "İçeride", k.Çıkış == null ? "—" : k.TL + " TL"];
                for (int z = 0; z < 6; z++) Txt(row[z], x + a * pos[z], yy, 13, z == 4 ? Green : Ink, z == 0);
                L(x + 20, yy + 22, x + a - 20, yy + 22, Line);
            }
        }
    }
    void Abone()
    {
        float w1 = a * .63f, l = x + w1 + 18, s = a - w1 - 18;
        Card(x, y, w1, b);
        Txt("Abone listesi", x + 24, y + 36, 18, Ink, true);
        Txt($"{e.Uyeler.Count} abone", x + w1 - 24, y + 36, 14, Muted, false, Right);
        Alan(x + 22, y + 70, w1 - 44, "Plaka ara", "search");
        var arr = e.Uyeler.Where(v => e.Uyuyor("", v)).ToArray();
        string plaka = arr.Contains(e.KartPlaka) ? e.KartPlaka : arr.FirstOrDefault() ?? "";
        int n = (int)((b - 211) / 62);
        int max = Math.Max(0, (arr.Length - 1) / n);
        e.Kaydir = Math.Clamp(e.Kaydir, 0, max);
        if (arr.Length == 0) Txt("Eşleşen abonelik yok", x + w1 / 2, y + b * .5f, 16, Muted, true, Center);
        for (int i = 0; i < Math.Min(n, arr.Length - e.Kaydir * n); i++)
        {
            var name = arr[e.Kaydir * n + i];
            float yy = y + 162 + i * 62;
            if (name == plaka || hot == "member:" + name) Box(x + 13, yy - 27, w1 - 26, 54, Bg, 9);
            Hit("member:" + name, x + 13, yy - 27, w1 - 136, 54);
            Box(x + 23, yy - 18, 36, 36, Pale, 10); Icon("card", x + 41, yy, 18, Blue);
            Txt(name, x + 74, yy, 15, Ink, true);
            bool inside = e.Dolu.Values.Any(k => k.Plaka == name);
            Txt(inside ? "İçeride" : "Aktif", x + w1 * .52f, yy, 13, Green, true);
            Btn("cancel:" + name, "İptal et", x + w1 - 108, yy - 16, 86, 32, "", false, Red);
            L(x + 22, yy + 30, x + w1 - 22, yy + 30, Line);
        }
        if (max > 0)
        {
            Txt($"{e.Kaydir + 1} / {max + 1}", x + 26, y + b - 36, 13, Muted);
            Btn("prev", "", x + w1 - 105, y + b - 53, 36, 34, "prev");
            Btn("next", "", x + w1 - 60, y + b - 53, 36, 34, "next");
        }
        Card(l, y, s, 258); Txt("Yeni abonelik", l + 24, y + 39, 18, Ink, true);
        Lines("Abone plakalar, bir sonraki girişten itibaren ücretsiz park eder.", l + 24, y + 66, s - 46, 74, 14, Muted);
        Btn("new", "Abone ekle", l + 22, y + 184, s - 44, 48, "plus", true);
        var h1 = Math.Min(b - 276, 270);
        Grad(l, y + 276, s, h1, "#152953", "#3454BE", 18);
        c.Save();
        using (var r = new SkiaSharp.SKRoundRect(B(l, y + 276, s, h1), 18)) c.ClipRoundRect(r);
        for (int j = 0; j < 11; j++) Dot(l + s * .92f, y + 276 + h1 * .9f, s * .14f + j * 9, "#19FFFFFF", 1.5f);
        c.Restore();
        Logo(c, l + 24, y + 300, 36); Txt("ParkVision", l + 72, y + 318, 18, White, true);
        Txt(plaka == "" ? "Abonelik kartı" : plaka, l + 24, y + 276 + h1 * .505f, 23, White, true);
        string aktif = e.Dolu.Values.FirstOrDefault(v => v.Plaka == plaka)?.Yer ?? "";
        Txt(aktif != "" ? "Park yeri   " + aktif : "Merkez Otopark", l + 24, y + 276 + h1 - 45, 14, "#D9E8FF", true);
    }
}
