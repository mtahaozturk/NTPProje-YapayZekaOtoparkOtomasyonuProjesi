using ParkVision;
using static SkiaSharp.SKTextAlign;
namespace ParkVisionUI;
public sealed partial class Sahne
{
    void Dialog()
    {
        p.Hedefler.Clear(); p.Tablo = null; p.Giris = null; p.Grafik = null;
        Box(0, 0, w, h, "#9C0C1631");
        float l = (w - 490) / 2, t = (h - 422) / 2;
        Card(l, t, 490, 422);
        string id = e.Pencere;
        bool cik = id == "out";
        string baslik = id switch { "in" => "Araç girişi", "out" => "Araç çıkışı", "price" => "Tarifeyi düzenle", "config" => "Ayarlar", "cancel" => "Aboneliği iptal et", _ => "Yeni abonelik" };
        string onay = id switch { "in" => "Girişi kaydet", "out" => "Çıkışı onayla", "cancel" => "İptal et", "new" => "Abone ekle", _ => "Kaydet" };
        Box(l + 24, t + 22, 42, 42, Pale, 11);
        Icon(id == "in" || cik ? "car" : id == "new" || id == "cancel" ? "users" : "settings", l + 45, t + 43, 23, Blue);
        Txt(baslik, l + 80, t + 43, 20, Ink, true);
        Btn("quit", "", l + 425, t + 25, 37, 37, "close", false, Muted);
        if (id == "in")
        {
            Txt($"Park yeri    {e.Alan}", l + 26, t + 105, 15, Ink, true);
            Btn("backslot", "", l + 365, t + 88, 42, 34, "prev"); Btn("nextslot", "", l + 417, t + 88, 42, 34, "next");
            Alan(l + 26, t + 137, 438, "Araç plakası", "car", 48);
            Txt("Araç türü", l + 26, t + 216, 14, Muted, true);
            for (int i = 0; i < 3; i++) Btn("type" + i, Ekran.Turler[i], l + 26 + 149 * i, t + 239, 140, 43, "", e.Tur == i);
            var para = Arac.Sec(Ekran.Turler[e.Tur], e.Ozet.Saatlik).Ucret(TimeSpan.Zero);
            Txt(e.Uyeler.Contains(Ekran.Normal(e.Taslak)) ? "Abone · Ücretsiz park" : $"İlk saat   {para} TL", l + 26, t + 306, 14, Green, true);
        }
        else if (cik)
        {
            var k = e.Dolu[e.Alan]; var sure = e.CikisAni - k.Giriş;
            Txt(k.Plaka, l + 27, t + 114, 25, Ink, true); Txt(k.Yer + "   /   " + k.Tür, l + 462, t + 114, 15, Blue, true, Right);
            L(l + 27, t + 148, l + 462, t + 148, Line);
            Txt("Giriş", l + 27, t + 179, 14, Muted); Txt($"{k.Giriş:dd MMMM yyyy  HH:mm}", l + 462, t + 179, 14, Ink, true, Right);
            Txt("Park süresi", l + 27, t + 216, 14, Muted); Txt($"{(int)sure.TotalHours} sa {sure.Minutes} dk", l + 462, t + 216, 14, Ink, true, Right);
            Box(l + 25, t + 251, 440, 65, "#E8FAF3", 12); Txt(k.Abone ? "Abone" : "Toplam tutar", l + 44, t + 284, 16, Green, true);
            Txt(k.Hesap(e.CikisAni).ToString("N0") + " TL", l + 447, t + 284, 24, Green, true, Right);
        }
        else if (id == "config")
        {
            Txt("Asistan bağlantısı", l + 26, t + 103, 15, Ink, true);
            Alan(l + 26, t + 130, 438, "Gemini API anahtarı", "settings", 47);
            Lines("Anahtar yalnızca bu oturumda tutulur. Alan boşsa asistan cihazda çalışır. Bağlantıyı açarsan soruların ve toplu otopark verileri Google’a gönderilir. Kişisel bilgi paylaşma.", l + 26, t + 195, 438, 105, 14, Muted);
            Txt("Tam ekran    F11      /      Çıkış    Esc", l + 26, t + 312, 13, Blue, true);
        }
        else if (id == "cancel")
        {
            Txt(e.Alan, l + 25, t + 140, 26, Ink, true);
            Lines("Bu plakanın aboneliği sona erecek. Yeni girişler normal tarifeden ücretlendirilecek.", l + 25, t + 198, 432, 106, 16, Muted);
        }
        else
        {
            Txt(id == "new" ? "Araç plakası" : "Otomobil saat ücreti (TL)", l + 26, t + 118, 15, Ink, true);
            Alan(l + 26, t + 147, 438, id == "new" ? "Plaka" : "1 – 1.000 TL", id == "new" ? "car" : "wallet", 48);
            Lines(id == "new" ? "Bu plaka için bir sonraki girişten itibaren park ücreti alınmaz." : "Yeni ücret yalnızca bundan sonraki girişlere uygulanır. Diğer araçların tarifeleri otomatik hesaplanır.", l + 26, t + 227, 438, 90, 15, Muted);
        }
        Txt(e.Hata, l + 26, t + 336, 13, Red, true, Left, 438);
        Btn("quit2", "Vazgeç", l + 26, t + 354, 151, 44, "", false, Muted);
        Btn("accept", onay, l + 191, t + 354, 273, 44, "check", true, id == "cancel" ? Red : Blue);
    }
}
