using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>Bozuk veya okunamayan not dosyası için özel hata.</summary>
public class NotDosyasiException : Exception
{
    public string DosyaYolu { get; }

    public NotDosyasiException(string mesaj, string dosyaYolu, Exception? ic = null)
        : base(mesaj, ic)
    {
        DosyaYolu = dosyaYolu;
    }
}

/// <summary>Yükleme işleminin sonucu: notlar ve kullanıcıya gösterilecek bilgi.</summary>
public record YuklemeSonucu(List<Not> Notlar, bool DosyaBulundu, string Mesaj);

/// <summary>
/// List&lt;Not&gt; koleksiyonunu System.Text.Json ile JSON dosyasına serileştirir / dosyadan geri yükler.
/// Okuma-yazma StreamReader / StreamWriter ile yapılır.
/// </summary>
public class JsonNotKaydedici
{
    private static readonly JsonSerializerOptions Secenekler = new()
    {
        WriteIndented = true,
        // Türkçe karakterler (ç, ğ, ş...) dosyada okunabilir kalsın
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public string DosyaYolu { get; set; }

    public JsonNotKaydedici(string dosyaYolu)
    {
        DosyaYolu = dosyaYolu;
    }

    /// <summary>Uygulamanın varsayılan veri dosyası: %AppData%\YMH219-NotepadApp\notlar.json</summary>
    public static string VarsayilanDosyaYolu()
    {
        string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-NotepadApp");
        return Path.Combine(klasor, "notlar.json");
    }

    public void Kaydet(IEnumerable<Not> notlar)
    {
        try
        {
            string? klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);

            string json = JsonSerializer.Serialize(notlar.ToList(), Secenekler);

            // Önce geçici dosyaya yaz, sonra yer değiştir: yazma yarıda kalırsa eski dosya bozulmaz.
            string geciciDosya = DosyaYolu + ".tmp";
            using (var yazici = new StreamWriter(geciciDosya, false, new UTF8Encoding(false)))
            {
                yazici.Write(json);
            }
            File.Move(geciciDosya, DosyaYolu, overwrite: true);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new NotDosyasiException($"Dosyaya yazma izni yok:\n{DosyaYolu}", DosyaYolu, ex);
        }
        catch (IOException ex)
        {
            throw new NotDosyasiException($"Notlar kaydedilemedi:\n{ex.Message}", DosyaYolu, ex);
        }
    }

    public YuklemeSonucu Yukle(string yol)
    {
        if (!File.Exists(yol))
        {
            return new YuklemeSonucu(new List<Not>(), false,
                "Kayıtlı not dosyası bulunamadı, boş bir not defteri ile başlandı.");
        }

        string json;
        try
        {
            using var okuyucu = new StreamReader(yol, Encoding.UTF8);
            json = okuyucu.ReadToEnd();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new NotDosyasiException($"Not dosyası okunamadı:\n{ex.Message}", yol, ex);
        }

        if (string.IsNullOrWhiteSpace(json))
            return new YuklemeSonucu(new List<Not>(), true, "Not dosyası boş.");

        try
        {
            var notlar = JsonSerializer.Deserialize<List<Not>>(json, Secenekler) ?? new List<Not>();
            notlar.RemoveAll(n => n is null);
            return new YuklemeSonucu(notlar, true, $"{notlar.Count} not yüklendi.");
        }
        catch (JsonException ex)
        {
            throw new NotDosyasiException(
                $"Not dosyası bozuk veya geçersiz JSON içeriyor (satır {ex.LineNumber + 1}).", yol, ex);
        }
    }

    /// <summary>Bozuk dosyayı kaybetmemek için yanına .bozuk.json uzantılı kopya alır.</summary>
    public static string BozukDosyayiYedekle(string yol)
    {
        string yedek = Path.ChangeExtension(yol, null) + $"_{DateTime.Now:yyyyMMdd_HHmmss}.bozuk.json";
        File.Copy(yol, yedek, overwrite: true);
        return yedek;
    }
}
