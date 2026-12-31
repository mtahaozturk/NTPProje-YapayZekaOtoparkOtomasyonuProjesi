using SkiaSharp;
using static SkiaSharp.SKTextAlign;
namespace ParkVisionUI;

public sealed partial class Sahne
{
    // Katmanlar aynı vektör koordinatlarında çizildiği için geniş ekranlarda pikselleşmez.
    void Garaj(float l, float t, float width, float height)
    {
        c.Save();
        using var rr = new SKRoundRect(B(l, t, width, height), 18);
        c.ClipRoundRect(rr, SKClipOperation.Intersect, true);
        Grad(l, t, width, height, "#234CE1", "#547FFF");
        var z = Math.Min(height / 194, (width * .57f) / 320f);
        c.Translate(l + width - 321 * z, t + (height - 194 * z) * .5f);
        c.Scale(z);
        for (int i = -2; i < 12; i++)
        {
            L(52 * i - 190, 260, 52 * i + 380, -25, "#19FFFFFF", .8f);
            L(52 * i - 210, -20, 52 * i + 320, 245, "#13FFFFFF", .8f);
        }
        Poly("#340D279A", 12, 134, 208, 34, 352, 105, 151, 210);
        Poly("#324BB5", 17, 118, 201, 28, 322, 83, 322, 95, 136, 186, 17, 129);
        Poly("#7CABFF", 17, 117, 136, 176, 136, 184, 17, 126);
        Poly("#AECFFF", 136, 176, 324, 82, 324, 91, 136, 184);
        Poly("#E1F0FF", 17, 117, 204, 24, 324, 82, 136, 177);
        Poly("#6586EF", 24, 117, 204, 27, 317, 82, 136, 173);
        Poly("#5576DB", 110, 158, 292, 68, 314, 82, 136, 171);
        for (int i = 0; i < 6; i++) L(35 + 30 * i, 119 - 15 * i, 46 + 30 * i, 113.5f - 15 * i, "#AFE5FF", 2);
        for (int i = 0; i < 5; i++) L(144 + 32 * i, 161 - 16 * i, 155 + 32 * i, 155.5f - 16 * i, White, 2.5f);
        L(51, 126, 126, 163, White, 3); L(176, 65, 250, 101, White, 3);
        // Bariyer
        for (int j = 0; j < 2; j++)
        {
            float u = 239 + 34 * j, v = 82 + 17 * j;
            Box(u, v - 21, 9, 22, "#1B3D92", 2); Box(u, v - 21, 5, 20, "#3355B7", 2);
            Box(u, v - 15, 9, 4, "#FFD368"); Box(u, v - 21, 9, 3, "#FFE294", 1);
        }
        // P levhası
        c.Save(); c.Translate(96, 62);
        Poly("#3751B4", -7, 26, 2, 22, 21, 30, 12, 34);
        Box(0, -20, 7, 49, "#B6D6FE", 2); Box(0, -19, 3.5f, 48, White, 1);
        c.Skew(0, .31f); Box(-24, -50, 50, 49, "#1D389D", 7);
        Box(-28, -48, 49, 49, "#E8F6FF", 7); Grad(-25, -45, 43, 43, "#5BB5FF", "#2449CD", 5);
        Txt("P", -3.5f, -24, 33, White, true, Center); c.Restore();
        Poly("#61203FAB", 65, 118, 181, 62, 234, 90, 119, 148);
        // Motor kaputu, tampon ve farlar
        Path("M65 109Q67 101 79 96L104 85L127 61Q132 57 142 55L165 48Q174 45 185 50L210 62Q221 67 226 84L225 94L126 143Q120 146 109 142L72 124Q65 120 65 109Z", "#D7ECFF");
        Path("M120 121L218 70Q228 78 226 94L124 144Q114 147 117 140Z", "#7FA4E5");
        Path("M65 109L116 133L119 144Q110 144 102 140L70 124Q63 121 65 109Z", "#A6CAF8");
        Path("M66 116L114 139L121 139L221 90L223 94L122 145Q116 148 109 145L69 125Z", "#223776");
        foreach (int i in new[] { 0, 1 })
        {
            float xx = 139 + 65 * i, yy = 132 - 32 * i;
            using var d = Boya("#132761"); c.DrawOval(xx - 3, yy - 1, 10, 14, d);
            c.DrawOval(xx, yy, 10.2f, 14.2f, d);
            using var r = Boya("#AAC5F6"); c.DrawOval(xx + 1, yy, 6, 9.6f, r);
            using var q = Boya("#2A438B"); c.DrawOval(xx + 1, yy, 3, 6, q);
        }
        Path("M68 104L101 86L151 108L125 124Q116 129 106 124Z", White);
        Path("M102 86L126 62Q129 59 135 62L168 78L151 109Z", "#203D82");
        Poly("#4162A7", 106, 85, 126, 64, 146, 74, 130, 96);
        Path("M130 59L163 49Q172 46 182 50L213 65L170 79Z", "#F3FCFF");
        Path("M157 107L173 82L205 69Q212 67 216 77Z", "#152D66");
        Poly("#4A71BB", 162, 102, 175, 84, 187, 79, 186, 91);
        Poly("#385A9F", 191, 77, 205, 71, 211, 77, 191, 88);
        L(187, 94, 186, 112, "#6182C2", 1); L(157, 109, 158, 126, "#6182C2", 1);
        L(181, 100, 176, 102, "#3255A4", 2); L(211, 85, 207, 87, "#3255A4", 2);
        Path("M68 107L82 114L82 119L68 112Z M102 124L115 129L122 127L120 132L114 134L103 129Z", "#142D6A");
        L(104, 125, 115, 130, "#86F7FC", 2); L(69, 108, 79, 113, "#86F7FC", 2);
        Poly("#294178", 83, 117, 100, 125, 99, 132, 85, 125);
        L(87, 121, 96, 125, White, 2); L(223, 80, 218, 83, "#F56D6A", 3);
        Box(155, 99, 11, 5, "#F2F8FF", 2);
        c.Restore();
    }
    void MiniArac(float cx, float cy, float size, int i, string tur)
    {
        c.Save(); c.Translate(cx, cy); c.Scale(size / 67);
        string boya = tur == "Minibüs" ? "#7289B1" : new[] { "#2D64EA", "#864FDB", "#E36544", "#228C9D", "#425477", "#DA9943" }[i % 6];
        if (tur == "Motosiklet")
        {
            Box(-27, -4, 54, 8, "#203053", 3);
            Box(-21, -7, 38, 14, boya, 7); Box(-13, -5, 15, 10, "#213151", 4);
            Dot(5, 0, 6, "#F4FAFF"); L(14, -11, 14, 11, "#182845", 3); L(-22, -4, -22, 4, "#FD9068", 2);
        }
        else
        {
            foreach (var n in new[] { -1, 1 }) foreach (var m in new[] { -1, 1 }) Box(n * 19 - 6, m * 12 - 3, 12, 6, Ink, 2);
            Box(-32, -12, 64, 27, "#350F2753", 9);
            Box(-32, -13, 64, 26, boya, 8);
            Box(-27, -11, 53, 22, "#26FFFFFF", 6);
            Box(-22, -10, tur == "Minibüs" ? 44 : 39, 20, "#172B4B", 6);
            Box(-16, -8, tur == "Minibüs" ? 28 : 24, 16, boya, 4); Box(-15, -7, 19, 12, "#24FFFFFF", 4);
            L(13, -7, 15, 1, "#6589AD", 1.5f);
            L(-30, -7, -30, -4, "#FFBA87", 2); L(-30, 4, -30, 7, "#FFBA87", 2);
            L(29, -8, 30, -4, White, 2); L(29, 8, 30, 4, White, 2);
        }
        c.Restore();
    }
}
