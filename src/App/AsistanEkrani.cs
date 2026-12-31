using ParkVision;
using System.Net.Http;

namespace ParkVisionUI;
public partial class PanelForm
{
    static readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(14) };
    async void SoruSor(string soru)
    {
        if (ekran.Bekliyor || string.IsNullOrWhiteSpace(soru)) { giris.Focus(); return; }
        ekran.SonSoru = soru.Trim();
        giris.Clear(); ekran.Bekliyor = true;
        try
        {
            IYorumlayici servis = anahtar == "" ? new YerelAsistan() : new GeminiAsistan(http, anahtar);
            string cevap = await servis.Yorumla(ekran.Ozet, soru, omur.Token);
            if (ekran.SonSoru == soru.Trim())
            {
                foreach (string prefix in new[] { "Yerel analiz  •  ", "Gemini  •  " })
                    if (cevap.StartsWith(prefix)) cevap = cevap[prefix.Length..];
                if (cevap.Contains("Yerel analiz  •  ")) cevap = "Çevrimdışı   ·   " + cevap.Split("Yerel analiz  •  ").Last();
                cevap = string.Join(" ", cevap.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
                ekran.Yanit = cevap.Length > 455 ? cevap[..452] + "…" : cevap;
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception) { ekran.Yanit = ekran.Ozet.YerelYanit(soru); }
        finally { ekran.Bekliyor = false; if (hazir) Ciz(); }
    }
}
