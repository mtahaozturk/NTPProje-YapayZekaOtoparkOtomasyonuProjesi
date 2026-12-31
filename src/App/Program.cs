using System.IO;
using System.Globalization;
using ParkVision;
namespace ParkVisionUI;
static class Program
{
    [STAThread]
    static void Main()
    {
        CultureInfo.CurrentCulture = new("tr-TR");
        ApplicationConfiguration.Initialize();
        try
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ParkVisionAI");
            Directory.CreateDirectory(dir);
            using var db = new Otopark(Path.Combine(dir, "sunum.db"));
            Application.Run(new PanelForm(db));
        }
        catch (Exception hata)
        {
            MessageBox.Show("ParkVision başlatılamadı.\n" + hata.Message, "ParkVision", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
