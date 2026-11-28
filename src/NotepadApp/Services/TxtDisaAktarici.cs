using System.Text;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>Bir notu düz metin (.txt) dosyası olarak dışa aktarır.</summary>
public static class TxtDisaAktarici
{
    public static void DisaAktar(Not not, string yol)
    {
        try
        {
            using var yazici = new StreamWriter(yol, false, new UTF8Encoding(true));
            yazici.Write(not.DuzMetneCevir());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new NotDosyasiException($"Not dışa aktarılamadı:\n{ex.Message}", yol, ex);
        }
    }

    /// <summary>Başlıktan dosya adında kullanılamayan karakterleri temizler.</summary>
    public static string GuvenliDosyaAdi(string baslik)
    {
        var gecersiz = Path.GetInvalidFileNameChars();
        string ad = new string(baslik.Select(c => gecersiz.Contains(c) ? '_' : c).ToArray()).Trim();
        return string.IsNullOrEmpty(ad) ? "not" : ad;
    }
}
