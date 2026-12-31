using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ParkVision;

// Sadece toplu sayılar içerir. Metin servisi veritabanına erişemez.
public sealed record Durum(int Dolu, int Giris, Dictionary<string, int> Gelir,
    Dictionary<string, int> Beklenti, int Saatlik)
{
    public const int Kapasite = 60;
    public int Bos => Kapasite - Dolu;
    public KeyValuePair<string, int> Zirve => Beklenti.MaxBy(x => x.Value);
    public string Ozet => $"Şu an {Dolu} araç içeride, {Bos} yer boş. Bugün {Giris} giriş yapıldı. " +
        $"Bugünkü tahsilat {Gelir.Last().Value:N0} TL. Dün toplam {Gelir.SkipLast(1).Last().Value:N0} TL tahsil edildi.";
    public string Yogunluk => Zirve.Value == 0
        ? "Önümüzdeki 8 saat için geçmişte kayda değer hareket görülmedi. Anlık duruma göre plan yap."
        : $"Önümüzdeki 8 saatin en yüksek tahmini saat {Zirve.Key} için {Zirve.Value} araç. " +
          $"O saatte yaklaşık {Kapasite - Zirve.Value} boş yer kalabilir.";
    public string YerelYanit(string soru)
    {
        var s = soru.ToLower(CultureInfo.GetCultureInfo("tr-TR"));
        bool Var(params string[] terimler) => terimler.Any(s.Contains);
        if (Var("tarife", "ücret", "fiyat"))
            return $"Otomobil {Saatlik} TL, minibüs {2 * Saatlik} TL. Motosiklet otomobilin yarısıdır. Başlanan her saat için ücret alınır. Aboneler ücretsiz park eder.";
        if (Var("gelir", "kazanç", "ciro", "tahsil", "para", "kazand"))
            return $"Son 7 günde toplam {Gelir.Values.Sum():N0} TL, bugün {Gelir.Last().Value:N0} TL tahsil edildi. " +
                   $"En yüksek gelir {Gelir.MaxBy(x => x.Value).Key} günü {Gelir.Values.Max():N0} TL oldu. Bugün henüz tamamlanmadı.";
        if (Var("tahmin", "yoğun", "zirve", "kalır", "beklen", "sonra", "ileride")) return Yogunluk;
        if (Var("boş", "dolu", "araç", "giriş", "durum", "özet", "park")) return Ozet;
        return "Çevrimdışı olarak doluluk, tahmin, gelir veya tarife hakkında soru sorabilirsin.\r\n" + Ozet;
    }
}
public interface IYorumlayici
{
    Task<string> Yorumla(Durum durum, string soru, CancellationToken token = default);
}
public sealed class YerelAsistan : IYorumlayici
{
    public Task<string> Yorumla(Durum durum, string soru, CancellationToken token = default) =>
        Task.FromResult("Yerel analiz  •  " + durum.YerelYanit(soru));
}
public sealed class GeminiAsistan(HttpClient http, string anahtar) : IYorumlayici
{
    public async Task<string> Yorumla(Durum durum, string soru, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(anahtar)) return await new YerelAsistan().Yorumla(durum, soru, token);
        if (Regex.IsMatch(soru, @"\b\d{2}[ -]*[A-Za-z]{1,3}[ -]*\d{2,5}\b"))
            return "Soru gönderilmedi. Plakayı kaldırarak tekrar dene.";
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post,
                "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.1-flash-lite:generateContent");
            req.Headers.Add("x-goog-api-key", anahtar.Trim());
            string text = "Otopark asistanısın. Sadece verilen örnek verilerle Türkçe, düz metin ve en çok 4 cümleyle yanıtla. " +
                "Tahminler kesin değildir. Saatlik tarife otomobil içindir, minibüs iki kat, motosiklet yarım ücretlidir. " +
                $"Kapasite {Durum.Kapasite}. " + JsonSerializer.Serialize(durum) + " Soru: " + soru;
            req.Content = JsonContent.Create(new { contents = new[] { new { parts = new[] { new { text } } } } });
            using var response = await http.SendAsync(req, token);
            response.EnsureSuccessStatusCode();
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token));
            var parts = json.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts");
            var cevap = string.Join(" ", parts.EnumerateArray()
                .Where(p => !p.TryGetProperty("thought", out var v) || v.ValueKind != JsonValueKind.True)
                .Select(p => p.TryGetProperty("text", out var t) ? t.GetString() : ""));
            if (string.IsNullOrWhiteSpace(cevap)) throw new InvalidDataException();
            return "Gemini  •  " + cevap;
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            string hata = ex is HttpRequestException h && h.StatusCode != null ? $" (HTTP {(int)h.StatusCode})" : "";
            return $"Gemini yanıtı alınamadı{hata}.\r\n" + await new YerelAsistan().Yorumla(durum, soru, token);
        }
    }
}
