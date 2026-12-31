using ParkVision;
using System.IO;
using System.Text;

namespace ParkVisionUI;
public partial class PanelForm
{
    void Duyur(string text)
    {
        ekran.Bildirim = text; duyuruSon = DateTime.Now.AddSeconds(2.4);
    }
    void Yenile()
    {
        grid?.Dispose(); grid = null; grafik?.Dispose(); grafik = null;
        ekran.Yenile(db, DateTime.Now);
    }
    void Git(int sayfa)
    {
        ekran.Sayfa = sayfa; ekran.Filtre = 0; ekran.Arama = ""; ekran.Kaydir = 0;
        ekran.GrafikAdet = false; ekran.Bildirim = "";
        Yenile();
    }
    void Ac(string id, string secim = "")
    {
        ekran.Bildirim = ""; ekran.Hata = ""; ekran.Pencere = id;
        ekran.Alan = secim; ekran.Tur = 0; ekran.Taslak = "";
        if (id == "config") gecici = anahtar;
        if (id == "price") ekran.Taslak = db.Fiyat.ToString();
        if (id == "out") ekran.CikisAni = DateTime.Now;
    }
    void Kapat()
    {
        ekran.Pencere = ""; gecici = ""; ekran.Hata = ""; ekran.Taslak = "";
    }
    void Onay()
    {
        var e = ekran;
        switch (e.Pencere)
        {
            case "in":
                db.Gir(e.Alan, e.Taslak, Ekran.Turler[e.Tur], DateTime.Now);
                Duyur($"{e.Alan}   ·   {Otopark.Plaka(e.Taslak)} giriş yaptı");
                break;
            case "out":
                var k = e.Dolu[e.Alan];
                db.Cik(k, e.CikisAni);
                Duyur($"{k.Plaka}   ·   {k.Hesap(e.CikisAni):N0} TL tahsil edildi");
                break;
            case "cancel":
                db.Uye(e.Alan, false);
                Duyur("Abonelik iptal edildi"); break;
            case "new":
                if (e.Uyeler.Contains(Otopark.Plaka(e.Taslak))) throw new InvalidOperationException("Bu plakanın aktif aboneliği var.");
                db.Uye(e.Taslak, true); e.KartPlaka = Otopark.Plaka(e.Taslak); e.Kaydir = 0;
                Duyur("Abonelik oluşturuldu"); break;
            case "price":
                if (!int.TryParse(e.Taslak, out var price)) throw new ArgumentException("Geçerli bir tam sayı gir.");
                db.Fiyat = price; Duyur("Yeni tarife kaydedildi"); break;
            case "config":
                anahtar = gecici.Trim();
                Duyur("Ayarlar kaydedildi"); break;
        }
        e.Filtre = 0; e.Arama = ""; e.Yanit = e.SonSoru = "";
        Kapat(); Yenile();
    }
    void Calistir(string id)
    {
        var e = ekran;
        try
        {
            e.Secili = -1; uzerinde = "";
            if (id.StartsWith("nav")) Git(id[3] - '0');
            else if (id.StartsWith("filter")) { e.Filtre = id[6] - '0'; if (grid != null) Widgets.Yukle(grid, e.Sonuc()); }
            else if (id.StartsWith("type")) { e.Tur = id[4] - '0'; giris.Focus(); }
            else if (id.StartsWith("ask")) SoruSor(Sahne.Sorular[id[3] - '0']);
            else if (id.StartsWith("member:")) e.KartPlaka = id[7..];
            else if (id.StartsWith("day") && e.Sayfa == 0) Git(4);
            else if (id.StartsWith("cancel:")) Ac("cancel", id[7..]);
            else if (Otopark.Yerler.Contains(id)) Ac(e.Dolu.ContainsKey(id) ? "out" : "in", id);
            else switch (id)
                {
                    case "full": TamEkran(); break;
                    case "focus": giris.Focus(); break;
                    case "config": case "new": case "price": Ac(id); break;
                    case "reload": Yenile(); e.Yanit = e.SonSoru = ""; break;
                    case "map": Git(1); break;
                    case "logs": case "history": Git(2); break;
                    case "incomes": case "revenue": Git(4); break;
                    case "forecast": Git(5); break;
                    case "entry":
                    case "nextslot":
                    case "backslot":
                        var bos = Otopark.Yerler.Where(r => !e.Dolu.ContainsKey(r)).ToArray();
                        if (bos.Length == 0) { Duyur("Tüm park yerleri dolu"); break; }
                        if (id == "entry") Ac("in", bos[0]);
                        else
                        {
                            int ix = Array.IndexOf(bos, e.Alan) + (id == "nextslot" ? 1 : -1);
                            e.Alan = bos[(ix + bos.Length) % bos.Length];
                        }
                        break;
                    case "quit": case "quit2": Kapat(); break;
                    case "accept": Onay(); break;
                    case "prev": e.Kaydir--; break;
                    case "next": e.Kaydir++; break;
                    case "sum": case "count": e.GrafikAdet = id == "count"; grafik?.Dispose(); grafik = null; break;
                    case "print": Yazdir(); break;
                    case "csv":
                        using (var d = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "ParkVision.csv" })
                        {
                            if (d.ShowDialog(this) == DialogResult.OK)
                            {
                                var rows = e.Liste.Select(k => $"{k.Yer};{k.Plaka};{k.Tür};{k.Giriş:g};{k.Çıkış:g};{k.TL};{(k.Abone ? "Evet" : "Hayır")}");
                                File.WriteAllLines(d.FileName, rows.Prepend("Yer;Plaka;Tür;Giriş;Çıkış;TL;Abone"), Encoding.UTF8);
                                Duyur("Kayıtlar dışa aktarıldı");
                            }
                        }
                        break;
                    case "send": SoruSor(e.Soru); break;
                }
        }
        catch (Exception ex)
        {
            if (e.Pencere != "") e.Hata = ex.Message; else MessageBox.Show(this, ex.Message, "ParkVision");
        }
        Ciz();
    }
}
