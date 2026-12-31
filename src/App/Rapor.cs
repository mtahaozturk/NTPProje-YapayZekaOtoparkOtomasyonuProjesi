using System.Drawing.Printing;

namespace ParkVisionUI;

public partial class PanelForm
{
    void Yazdir()
    {
        using var doc = new PrintDocument { DocumentName = "ParkVision - Haftalık Gelir" };
        var gunler = ekran.Ozet.Gelir;
        doc.PrintPage += (_, ev) =>
        {
            var g = ev.Graphics!;
            var rect = ev.MarginBounds;
            int x = rect.Left, y = rect.Top;
            using var baslik = new Font("Segoe UI", 21, FontStyle.Bold);
            using var normal = new Font("Segoe UI", 12);
            using var lacivert = new SolidBrush(navy);
            using var yesil = new SolidBrush(teal);
            g.DrawString("ParkVision", baslik, lacivert, x, y);
            g.DrawString($"Tahsilat raporu    /    {DateTime.Today.AddDays(-6):dd.MM.yyyy} – {DateTime.Today:dd.MM.yyyy}", normal, yesil, x, y + 55);
            y += 122;
            foreach (var (gun, tutar) in gunler)
            {
                g.DrawString(gun, normal, lacivert, x, y);
                g.FillRectangle(yesil, x + 105, y + 5, Math.Max(1, rect.Width - 260) * tutar / Math.Max(1, gunler.Values.Max()), 15);
                g.DrawString($"{tutar:N0} TL", normal, lacivert, rect.Right - 124, y);
                y += 48;
            }
            g.DrawString($"Toplam    {gunler.Values.Sum():N0} TL", baslik, lacivert, x, y + 20);
            g.DrawString($"Merkez Otopark   /   {DateTime.Now:g} itibarıyla tamamlanan işlemler", normal, lacivert, x, y + 88);
            ev.HasMorePages = false;
        };
        using var dialog = new PrintDialog { Document = doc, UseEXDialog = true };
        if (dialog.ShowDialog(this) == DialogResult.OK) doc.Print();
    }
}
