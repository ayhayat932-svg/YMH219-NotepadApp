using NotepadApp.Services;

namespace NotepadApp;

static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası.
    /// İsteğe bağlı olarak farklı bir veri dosyası verilebilir:  NotepadApp.exe --veri C:\yol\notlar.json
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        string veriDosyasi = JsonNotKaydedici.VarsayilanDosyaYolu();
        int i = Array.IndexOf(args, "--veri");
        if (i >= 0 && i + 1 < args.Length)
            veriDosyasi = Path.GetFullPath(args[i + 1]);

        Application.Run(new MainForm(veriDosyasi));
    }
}
