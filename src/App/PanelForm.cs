using System.Drawing.Imaging;
using System.IO;
using ParkVision;
using SkiaSharp;

namespace ParkVisionUI;

// Arayüz yerleşimini Sahne hesaplar. WinForms, klavye ve pencere olaylarını yönetir.
#if DX
public partial class PanelForm : DevExpress.XtraEditors.XtraForm
#else
public partial class PanelForm : Form
#endif
{
    readonly Otopark db;
    readonly Ekran ekran = new();
    readonly Yuzey alan = new() { Dock = DockStyle.Fill, TabStop = true };
    readonly TextBox giris = new() { BorderStyle = BorderStyle.None, BackColor = Color.White, ForeColor = Color.FromArgb(23, 43, 75), Visible = false };
    readonly System.Windows.Forms.Timer saat = new() { Interval = 1000 };
    readonly CancellationTokenSource omur = new();
    readonly ToolTip ipuclari = new();
    Bitmap? zemin;
    Plan plan = new();
    Control? grid, grafik;
    string uzerinde = "", bag = "", anahtar = "", tooltip = "";
    bool ciziliyor, hazir;
    Font? alanFontu;
    DateTime duyuruSon;
    FormWindowState eskiDurum;
    Rectangle onceki;
    string gecici = "";
    static readonly Color navy = Color.FromArgb(16, 29, 56), teal = Color.FromArgb(51, 91, 246);

    sealed class Yuzey : Panel
    {
        public Yuzey() { SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true); }
    }
    public PanelForm(Otopark veri)
    {
        db = veri;
        Text = "ParkVision   /   Merkez Otopark";
        if (Environment.ProcessPath is string yol) Icon = Icon.ExtractAssociatedIcon(yol);
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(920, 590);
        ClientSize = new Size(1280, 760);
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(243, 246, 251);
        Controls.Add(alan);
        alan.Controls.Add(giris);
        alan.Paint += (_, v) => { if (zemin != null) v.Graphics.DrawImageUnscaled(zemin, 0, 0); };
        alan.Resize += (_, _) => Ciz();
        DpiChanged += (_, _) => { if (hazir) BeginInvoke((Action)Ciz); };
        giris.GotFocus += (_, _) => ekran.Secili = -1;
        giris.TextChanged += (_, _) => MetinDegisti();
        alan.MouseMove += (_, v) => Uzerine(plan.Bul(v.X, v.Y));
        alan.MouseLeave += (_, _) => Uzerine("");
        alan.MouseClick += (_, v) =>
        {
            if (v.Button != MouseButtons.Left) return;
            var id = plan.Bul(v.X, v.Y);
            if (id == "") { alan.Focus(); return; }
            Calistir(id);
        };
        Shown += (_, _) =>
        {
            ekran.Yenile(db, DateTime.Now); hazir = true; Ciz(); saat.Start();
        };
        saat.Tick += (_, _) =>
        {
            if (ekran.Pencere != "") return;
            bool gerek = false;
            if (ekran.Bildirim != "" && DateTime.Now >= duyuruSon) { ekran.Bildirim = ""; gerek = true; }
            if (DateTime.Now.Minute != ekran.Simdi.Minute || DateTime.Now.Hour != ekran.Simdi.Hour || DateTime.Now.Date != ekran.Simdi.Date)
            {
                ekran.Yenile(db, DateTime.Now); gerek = true;
            }
            if (gerek) Ciz();
        };
        FormClosed += (_, _) =>
        {
            hazir = false; saat.Dispose(); omur.Cancel(); omur.Dispose(); ipuclari.Dispose();
            zemin?.Dispose(); alanFontu?.Dispose();
        };
    }
    void Uzerine(string id)
    {
        if (id == uzerinde) return;
        uzerinde = id; ekran.Secili = -1;
        alan.Cursor = id == "focus" ? Cursors.IBeam : id == "" || id.StartsWith("day") && ekran.Sayfa == 4 ? Cursors.Default : Cursors.Hand;
        string yardim = id switch { "full" => ekran.Tam ? "Tam ekrandan çık (Esc)" : "Tam ekran (F11)", "reload" => "Yenile (F5)", _ => "" };
        if (yardim != tooltip) { ipuclari.SetToolTip(alan, yardim); tooltip = yardim; }
        Ciz();
    }
    void Ciz()
    {
        if (!hazir || ciziliyor || IsDisposed || WindowState == FormWindowState.Minimized) return;
        var (w, h) = (alan.ClientSize.Width, alan.ClientSize.Height);
        if (w < 50 || h < 50) return;
        ciziliyor = true;
        try
        {
            if (zemin == null || zemin.Width != w || zemin.Height != h)
            {
                zemin?.Dispose();
                zemin = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            }
            var buffer = zemin.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
            try
            {
                using var surface = SKSurface.Create(new SKImageInfo(w, h, SKColorType.Bgra8888, SKAlphaType.Premul), buffer.Scan0, buffer.Stride);
                plan = Sahne.Ciz(surface.Canvas, ekran, w, h, uzerinde, false, DeviceDpi / 96f);
                surface.Canvas.Flush();
            }
            finally { zemin.UnlockBits(buffer); }
            Kontroller();
            alan.Invalidate();
        }
        finally { ciziliyor = false; }
    }
    Rectangle Fiziksel(SKRect rect) => new((int)Math.Round(rect.Left * plan.Olcek), (int)Math.Round(rect.Top * plan.Olcek),
        (int)Math.Round(rect.Width * plan.Olcek), (int)Math.Round(rect.Height * plan.Olcek));

    void Kontroller()
    {
        if (plan.Giris is SKRect g)
        {
            string belge = ekran.Pencere != "" ? ekran.Pencere : "s" + ekran.Sayfa;
            bool yeni = belge != bag;
            if (yeni)
            {
                bag = belge; giris.Clear();
                giris.UseSystemPasswordChar = belge == "config";
                giris.MaxLength = belge == "config" ? 250 : belge == "s5" ? 350 : belge == "price" ? 4 : 20;
                giris.PlaceholderText = plan.Ipucu;
                giris.Text = belge switch
                {
                    "config" => gecici,
                    "s5" => ekran.Soru,
                    "s1" or "s2" or "s3" => ekran.Arama,
                    _ => ekran.Taslak
                };
            }
            float fs = Math.Max(10, 14 * plan.Olcek);
            if (alanFontu == null || Math.Abs(alanFontu.Size - fs) > .15f)
            {
                var eski = alanFontu; alanFontu = new Font("Segoe UI", fs, FontStyle.Regular, GraphicsUnit.Pixel);
                giris.Font = alanFontu; eski?.Dispose();
            }
            var r = Fiziksel(g);
            giris.Bounds = new Rectangle(r.X, r.Y + (r.Height - giris.PreferredHeight) / 2, r.Width, giris.PreferredHeight);
            giris.Visible = true;
            if (yeni && ekran.Pencere != "") { giris.Focus(); giris.SelectAll(); }
        }
        else
        {
            giris.Visible = false; giris.Clear(); bag = "";
        }
        if (plan.Tablo is SKRect tablo)
        {
            if (grid == null) { grid = Widgets.Tablo(ekran.Sonuc()); grid.Bounds = Fiziksel(tablo); alan.Controls.Add(grid); }
            grid.Bounds = Fiziksel(tablo); grid.Visible = true;
        }
        else if (grid != null) grid.Visible = false;
#if DX
        if(plan.Grafik is SKRect chart){
            if(grafik==null){grafik=Widgets.Grafik(ekran.Haftalik(ekran.GrafikAdet));alan.Controls.Add(grafik);}
            grafik.Bounds=Fiziksel(chart);grafik.Visible=true;
        }else if(grafik!=null)grafik.Visible=false;
#endif
    }
    void MetinDegisti()
    {
        if (!hazir || ciziliyor) return;
        ekran.Hata = "";
        if (bag == "config") gecici = giris.Text;
        else if (bag == "s5") ekran.Soru = giris.Text;
        else if (bag is "s1" or "s2" or "s3")
        {
            ekran.Arama = giris.Text; ekran.Kaydir = 0;
            if (grid != null && ekran.Sayfa == 2) Widgets.Yukle(grid, ekran.Sonuc());
        }
        else ekran.Taslak = giris.Text;
        Ciz();
    }
    void TamEkran()
    {
        var monitor = Screen.FromControl(this).Bounds;
        if (!ekran.Tam)
        {
            eskiDurum = WindowState;
            onceki = eskiDurum == FormWindowState.Normal ? Bounds : RestoreBounds;
            WindowState = FormWindowState.Normal; FormBorderStyle = FormBorderStyle.None;
            Bounds = monitor; ekran.Tam = true;
        }
        else
        {
            FormBorderStyle = FormBorderStyle.Sizable; Bounds = onceki;
            WindowState = eskiDurum; ekran.Tam = false;
        }
        Ciz();
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (!hazir) return base.ProcessCmdKey(ref msg, keyData);
        if (keyData == Keys.F11) { TamEkran(); return true; }
        if (keyData == Keys.Escape)
        {
            if (ekran.Pencere != "") Calistir("quit");
            else if (ekran.Tam) TamEkran();
            else if (giris.Focused) giris.Clear();
            return true;
        }
        if (keyData == Keys.F5 && ekran.Pencere == "") { Calistir("reload"); return true; }
        if (keyData == Keys.Enter)
        {
            if (ekran.Secili >= 0 && ekran.Secili < plan.Hedefler.Count) Calistir(plan.Hedefler[ekran.Secili].Id);
            else if (ekran.Pencere != "") Calistir("accept");
            else if (ekran.Sayfa == 5) Calistir("send");
            else return base.ProcessCmdKey(ref msg, keyData);
            return true;
        }
        if (keyData == Keys.Tab || keyData == (Keys.Tab | Keys.Shift))
        {
            int count = plan.Hedefler.Count;
            int dir = keyData == Keys.Tab ? 1 : -1;
            int n = ekran.Secili + dir;
            if (n < 0 || n >= count)
            {
                if (giris.Visible && !giris.Focused) { giris.Focus(); ekran.Secili = -1; Ciz(); return true; }
                n = dir == 1 ? 0 : count - 1;
            }
            alan.Focus(); ekran.Secili = n; Ciz(); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}
