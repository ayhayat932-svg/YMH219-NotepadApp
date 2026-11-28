using System.Text;
using System.Text.Json.Serialization;

namespace NotepadApp.Models;

/// <summary>
/// Tek bir notu temsil eder: başlık, içerik, kategori ve tarih bilgileri.
/// JSON dosyasına serileştirilen nesne budur.
/// </summary>
public class Not
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Baslik { get; set; } = string.Empty;

    /// <summary>Notun düz metin içeriği (arama ve .txt dışa aktarma için).</summary>
    public string Icerik { get; set; } = string.Empty;

    /// <summary>RichTextBox biçimlendirmesini (kalın, italik vb.) korumak için RTF içerik.</summary>
    public string? IcerikRtf { get; set; }

    public string Kategori { get; set; } = "Genel";

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    /// <summary>JSON deserileştirme için parametresiz yapıcı.</summary>
    public Not() { }

    public Not(string baslik, string icerik, string? icerikRtf = null, string? kategori = null)
    {
        Baslik = baslik;
        Icerik = icerik;
        IcerikRtf = icerikRtf;
        Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim();
        OlusturmaTarihi = DateTime.Now;
        DuzenlemeTarihi = OlusturmaTarihi;
    }

    /// <summary>Not içeriğini günceller ve düzenleme tarihini yeniler.</summary>
    public void Guncelle(string baslik, string icerik, string? icerikRtf, string? kategori)
    {
        Baslik = baslik;
        Icerik = icerik;
        IcerikRtf = icerikRtf;
        Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim();
        DuzenlemeTarihi = DateTime.Now;
    }

    /// <summary>Başlık, kategori veya içerikte arama yapar (büyük/küçük harf duyarsız).</summary>
    public bool Eslesir(string arama)
    {
        if (string.IsNullOrWhiteSpace(arama))
            return true;

        return Baslik.Contains(arama, StringComparison.CurrentCultureIgnoreCase)
            || Icerik.Contains(arama, StringComparison.CurrentCultureIgnoreCase)
            || Kategori.Contains(arama, StringComparison.CurrentCultureIgnoreCase);
    }

    /// <summary>Notu .txt dosyasına yazılacak düz metin biçimine çevirir.</summary>
    public string DuzMetneCevir()
    {
        var sb = new StringBuilder();
        sb.AppendLine(Baslik);
        sb.AppendLine(new string('=', Math.Max(Baslik.Length, 10)));
        sb.AppendLine($"Kategori       : {Kategori}");
        sb.AppendLine($"Oluşturulma    : {OlusturmaTarihi:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Son düzenleme  : {DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
        sb.AppendLine();
        sb.AppendLine(Icerik);
        return sb.ToString();
    }

    /// <summary>ListBox'ta görünen metin.</summary>
    [JsonIgnore]
    public string GorunenAd => $"{(string.IsNullOrWhiteSpace(Baslik) ? "(Başlıksız)" : Baslik)}  [{Kategori}]";

    public override string ToString() => GorunenAd;
}
