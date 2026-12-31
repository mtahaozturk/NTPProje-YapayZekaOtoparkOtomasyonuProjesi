using static SkiaSharp.SKTextAlign;
namespace ParkVisionUI;

public sealed partial class Sahne
{
    static readonly Dictionary<string, string> paths = new()
    {
        ["home"] = "M3 3H10V10H3Z M14 3H21V10H14Z M3 14H10V21H3Z M14 14H21V21H14Z",
        ["map"] = "M3 5L9 3L15 6L21 4V19L15 21L9 18L3 20Z M9 3V18 M15 6V21",
        ["logs"] = "M5 3H19V21L16 19L12 21L8 19L5 21Z M9 8H15 M9 12H15",
        ["users"] = "M9 12A4 4 0 1 0 9 4A4 4 0 1 0 9 12 M2 21V19Q2 15 9 15Q16 15 16 19V21 M16 4Q22 8 16 12 M18 15Q23 16 22 21",
        ["chart"] = "M4 4V20H21 M9 15V11 M14 15V5 M19 15V8",
        ["pulse"] = "M2 12H6L10 4L14 20L18 12H22",
        ["tag"] = "M3 3H12L22 13L13 22L3 12Z M8 7A1 1 0 1 0 8 9A1 1 0 1 0 8 7",
        ["pin"] = "M12 22Q20 14 20 10A8 8 0 1 0 4 10Q4 14 12 22 M12 7A3 3 0 1 0 12 13A3 3 0 1 0 12 7",
        ["full"] = "M4 10V4H10 M14 4H20V10 M20 14V20H14 M10 20H4V14",
        ["exit"] = "M4 10H10V4 M14 4V10H20 M20 14H14V20 M10 20V14H4",
        ["settings"] = "M3 7H7 M13 7H21 M3 17H12 M18 17H21 M10 4A3 3 0 1 0 10 10A3 3 0 1 0 10 4 M15 14A3 3 0 1 0 15 20A3 3 0 1 0 15 14",
        ["plus"] = "M4 12H20 M12 4V20",
        ["right"] = "M4 12H20 M14 6L20 12L14 18",
        ["down"] = "M5 9L12 16L19 9",
        ["enter"] = "M15 4H21V20H15 M3 12H15 M10 7L15 12L10 17",
        ["out"] = "M9 4H3V20H9 M9 12H21 M16 7L21 12L16 17",
        ["wallet"] = "M19 8V4L5 6Q3 6 3 8V18Q3 20 5 20H21V9H4 M21 12H16Q13 14 16 17H21",
        ["clock"] = "M12 3A9 9 0 1 0 12 21A9 9 0 1 0 12 3 M12 7V12L16 14",
        ["cal"] = "M4 5H20V21H4Z M4 10H20 M8 3V7 M16 3V7 M8 15H10",
        ["search"] = "M11 3A8 8 0 1 0 11 19A8 8 0 1 0 11 3 M17 17L22 22",
        ["car"] = "M3 17V12L6 5H18L21 12V17Z M4 11H20 M6 14H8 M16 14H18 M5 18V20 M19 18V20",
        ["send"] = "M3 4L22 12L3 20L6 12Z M6 12H14",
        ["file"] = "M5 3H14L19 8V21H5Z M14 3V8H19 M9 12H15 M9 16H13",
        ["download"] = "M12 3V15 M7 10L12 15L17 10 M4 16V21H20V16",
        ["check"] = "M4 12L10 18L20 6",
        ["close"] = "M5 5L19 19 M19 5L5 19",
        ["refresh"] = "M4 12A8 8 0 0 1 19 8L21 10M21 5V10H16 M20 14A8 8 0 0 1 5 17L3 15M3 20V15H8",
        ["minus"] = "M4 12H20",
        ["prev"] = "M14 6L8 12L14 18",
        ["next"] = "M10 6L16 12L10 18",
        ["hour"] = "M5 3H19M5 21H19 M7 3V7L17 17V21 M17 3V7L7 17V21",
        ["card"] = "M3 5H21V19H3Z M3 10H21 M7 15H11",
        ["park"] = "M3 3H21V21H3Z M10 17V7H13A3 3 0 1 1 13 13H10",
        ["chat"] = "M4 4H20V17H10L4 21Z M8 9H16 M8 13H12",
        ["info"] = "M12 3A9 9 0 1 0 12 21A9 9 0 1 0 12 3 M12 11V16 M12 7.5V8"
    };
    void Icon(string key, float cx, float cy, float size, string color)
    {
        c.Save(); c.Translate(cx - size / 2, cy - size / 2); c.Scale(size / 24);
        Path(paths[key], color, 1.85f); c.Restore();
    }
    public static void Logo(SkiaSharp.SKCanvas cv, float l, float t, float d)
    {
        cv.Save(); cv.Translate(l, t); cv.Scale(d / 40);
        using var blue = Boya("#436AFF"); cv.DrawRoundRect(B(0, 0, 40, 40), 12, 12, blue);
        using var wh = Boya(White); using var line = SkiaSharp.SKPath.ParseSvgPathData("M9 31V9H23C35 9 35 25 23 25H18V20H23C27 20 27 14 23 14H14V31Z");
        cv.DrawPath(line, wh);
        using var mint = Boya("#66F4DC"); cv.DrawRoundRect(B(18, 28, 10, 3), 1.5f, 1.5f, mint); cv.Restore();
    }
    static readonly string[] titles = ["Genel bakış", "Park haritası", "Park kayıtları", "Abonelikler", "Gelir raporu", "Park asistanı", "Tarifeler"];
    static readonly string[] icons = ["home", "map", "logs", "users", "chart", "pulse", "tag"];
    void Kabuk()
    {
        Grad(0, 0, nav, h, "#111F3D", "#0B142B");
        Logo(c, 20, 24, 37);
        Txt("ParkVision", 67, 42, 21, White, true, Left, nav - 78);
        float step = Math.Clamp(h * .062f, 44, 57), start = Math.Clamp(h * .157f, 104, 147);
        Txt("OTOPARK", 24, start - 23, 10, "#91A2C2", true);
        for (int i = 0; i < 7; i++)
        {
            var t = start + step * i + (i > 3 ? 50 : 0); string id = "nav" + i;
            if (i == 4) Txt("YÖNETİM", 24, t - 23, 10, "#91A2C2", true);
            bool sel = i == e.Sayfa;
            if (sel) Grad(13, t, nav - 26, step - 6, "#426AFF", "#3359EC", 11);
            else if (hot == id) Box(13, t, nav - 26, step - 6, "#21314F", 11);
            var v = t + (step - 6) / 2;
            Icon(icons[i], 36, v, 19, sel ? White : "#AEC0E1");
            Txt(titles[i], 57, v, 14, sel ? White : "#D2DCF1", sel);
            Hit(id, 13, t, nav - 26, step - 6);
        }
        var bot = h - 131;
        if (hot == "config") Box(14, bot - 24, nav - 28, 46, "#20335A", 10);
        Icon("settings", 36, bot, 20, "#B5C7E4"); Txt("Ayarlar", 57, bot, 14, "#E2EBFF");
        Hit("config", 14, bot - 24, nav - 28, 46);
        L(20, h - 91, nav - 20, h - 91, "#2A3A59");
        Box(20, h - 63, 36, 36, "#243762", 11);
        Icon("pin", 38, h - 45, 19, "#8FB1FF");
        Txt("Merkez Otopark", 66, h - 55, 13, White, true, Left, nav - 79);
        Txt("Elazığ", 66, h - 34, 12, "#B2BFD8");

        var mid = y / 2;
        Txt(titles[e.Sayfa], x, mid, 27, Ink, true);
        var end = x + a;
        Btn("entry", "Araç girişi", end - 140, mid - 21, 140, 42, "plus", true);
        Btn("full", "", end - 193, mid - 21, 42, 42, e.Tam ? "exit" : "full", false, Ink);
        Btn("reload", "", end - 245, mid - 21, 42, 42, "refresh", false, Ink);
        Icon("cal", end - 475, mid, 17, Muted);
        Txt(e.Simdi.ToString("dd MMMM yyyy"), end - 456, mid, 13, Muted, true);
        L(end - 339, mid - 10, end - 339, mid + 10, "#CAD3E6");
        Txt(e.Simdi.ToString("HH:mm"), end - 323, mid, 14, Ink, true);
    }
}
