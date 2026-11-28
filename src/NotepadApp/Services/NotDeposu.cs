using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Notları bellekte bir List&lt;Not&gt; koleksiyonunda yönetir (ekle, güncelle, sil, ara).
/// Dosya işlemleri için <see cref="JsonNotKaydedici"/> sınıfını kullanır.
/// </summary>
public class NotDeposu
{
    private readonly List<Not> _notlar = new();
    private readonly JsonNotKaydedici _kaydedici;

    public NotDeposu(JsonNotKaydedici kaydedici)
    {
        _kaydedici = kaydedici;
    }

    /// <summary>Notlar salt okunur olarak dışarı verilir; değişiklik yalnızca bu sınıf üzerinden yapılır.</summary>
    public IReadOnlyList<Not> Notlar => _notlar;

    public string DosyaYolu => _kaydedici.DosyaYolu;

    public int Sayi => _notlar.Count;

    public Not Ekle(string baslik, string icerik, string? icerikRtf, string? kategori)
    {
        if (string.IsNullOrWhiteSpace(baslik))
            throw new ArgumentException("Not başlığı boş olamaz.", nameof(baslik));

        var not = new Not(baslik.Trim(), icerik, icerikRtf, kategori);
        _notlar.Add(not);
        return not;
    }

    public void Guncelle(Not not, string baslik, string icerik, string? icerikRtf, string? kategori)
    {
        if (!_notlar.Contains(not))
            throw new InvalidOperationException("Güncellenmek istenen not listede bulunamadı.");
        if (string.IsNullOrWhiteSpace(baslik))
            throw new ArgumentException("Not başlığı boş olamaz.", nameof(baslik));

        not.Guncelle(baslik.Trim(), icerik, icerikRtf, kategori);
    }

    public bool Sil(Not not) => _notlar.Remove(not);

    /// <summary>Arama metni ve kategoriye göre filtreler; en son düzenlenen en üstte.</summary>
    public List<Not> Filtrele(string arama, string? kategori)
    {
        return _notlar
            .Where(n => n.Eslesir(arama))
            .Where(n => string.IsNullOrEmpty(kategori) || n.Kategori == kategori)
            .OrderByDescending(n => n.DuzenlemeTarihi)
            .ToList();
    }

    public List<string> Kategoriler()
    {
        return _notlar
            .Select(n => n.Kategori)
            .Append("Genel")
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(k => k)
            .ToList();
    }

    /// <summary>Notları JSON dosyasına kaydeder.</summary>
    public void Kaydet() => _kaydedici.Kaydet(_notlar);

    /// <summary>Notları farklı bir dosyaya kaydeder ve o dosyayı geçerli dosya yapar.</summary>
    public void FarkliKaydet(string yol)
    {
        _kaydedici.DosyaYolu = yol;
        _kaydedici.Kaydet(_notlar);
    }

    /// <summary>
    /// Geçerli dosyadan notları yükler. Dosya yoksa boş liste ile başlar.
    /// Dosya bozuksa <see cref="NotDosyasiException"/> fırlatılır ve mevcut liste korunur.
    /// </summary>
    public YuklemeSonucu Yukle() => Yukle(_kaydedici.DosyaYolu);

    public YuklemeSonucu Yukle(string yol)
    {
        var sonuc = _kaydedici.Yukle(yol);   // hata olursa mevcut liste bozulmaz
        _kaydedici.DosyaYolu = yol;
        _notlar.Clear();
        _notlar.AddRange(sonuc.Notlar);
        return sonuc;
    }
}
