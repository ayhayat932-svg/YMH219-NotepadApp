# YMH219-NotepadApp — Not Defteri (Dosya İşlemleri + Serileştirme)

YMH219 Nesne Tabanlı Programlama dersi **6. Ek Uygulama Ödevi** kapsamında geliştirilen, notları
bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulamasıdır. Notlar
`System.Text.Json` ile JSON dosyasına serileştirilir; uygulama kapatılıp açıldığında notlar
otomatik olarak geri yüklenir.

## Projenin Amacı

- Verinin dosyaya yazılıp okunması (**File I/O** — `File`, `StreamReader`, `StreamWriter`)
- Nesnelerin **serileştirme** ile kalıcı hâle getirilmesi (`List<Not>` ↔ JSON)
- Sınıf ve koleksiyon kullanımı (`Not` sınıfı, `List<Not>`)
- Bozuk / eksik dosya durumlarında **hata yönetimi**
- Form kontrolleri ve olaylarla kullanıcı etkileşimi

## Kullanılan Teknolojiler

| Teknoloji | Kullanım |
|---|---|
| C# / .NET 10 | Uygulama dili ve çalışma ortamı |
| Windows Forms | Arayüz (`ListBox`, `TextBox`, `RichTextBox`, `ComboBox`, `MenuStrip`, `StatusStrip`) |
| `System.Text.Json` | `List<Not>` koleksiyonunun JSON'a serileştirilmesi / geri yüklenmesi |
| `System.IO` (`File`, `StreamReader`, `StreamWriter`, `Path`, `Directory`) | Dosya okuma-yazma, `.txt` dışa aktarma |

Harici NuGet paketi kullanılmamıştır; `System.Text.Json` .NET ile birlikte gelir.

## Proje Yapısı

```
NotepadApp.slnx
src/NotepadApp/
├── Models/
│   └── Not.cs                 # Not sınıfı: başlık, içerik (düz + RTF), kategori, oluşturma/düzenleme tarihi
├── Services/
│   ├── NotDeposu.cs           # List<Not> üzerinde ekle / güncelle / sil / ara / kaydet / yükle
│   ├── JsonNotKaydedici.cs    # JSON serileştirme, StreamReader/StreamWriter, hata yönetimi
│   └── TxtDisaAktarici.cs     # Notu düz metin (.txt) olarak dışa aktarma
├── MainForm.cs                # Ana pencere olayları ve arayüz mantığı
├── MainForm.Designer.cs       # Form tasarımı
└── Program.cs                 # Giriş noktası
docs/screenshots/              # README ekran görüntüleri
```

### Sınıflar arası ilişki

- **`Not`** — tek bir not. `Guncelle()` düzenleme tarihini yeniler, `Eslesir()` arama yapar,
  `DuzMetneCevir()` `.txt` çıktısını üretir.
- **`NotDeposu`** — notları `private List<Not>` içinde tutar, dışarıya yalnızca `IReadOnlyList<Not>`
  verir. Tüm değişiklikler bu sınıfın metotlarıyla yapılır (kapsülleme).
- **`JsonNotKaydedici`** — `NotDeposu`'nun kullandığı dosya katmanı. Form, dosya ayrıntılarını bilmez.
- **`MainForm`** — yalnızca kullanıcı etkileşiminden sorumludur.

### Veri dosyası

Notlar varsayılan olarak şu dosyada saklanır:

```
%AppData%\YMH219-NotepadApp\notlar.json
```

Örnek içerik:

```json
[
  {
    "Id": "ceb35284-bb24-4e6c-b995-f3687255207d",
    "Baslik": "Market listesi",
    "Icerik": "Süt\nEkmek\nYumurta",
    "IcerikRtf": "{\\rtf1\\ansi ...}",
    "Kategori": "Ev",
    "OlusturmaTarihi": "2026-11-27T18:11:00+03:00",
    "DuzenlemeTarihi": "2026-11-28T08:54:00+03:00"
  }
]
```

## Özellikler

### Asgari gereksinimler

- [x] Başlık ve içerikten oluşan not **ekleme, listeleme, düzenleme ve silme**
- [x] Notların **JSON** dosyasına serileştirilerek kaydedilmesi, açılışta **otomatik geri yüklenmesi**
- [x] Seçili notun **düz metin (.txt)** olarak dışa aktarılması
- [x] Kaydet / Yükle işlemlerinde ve **dosya bulunamadığında hata yönetimi**
- [x] Notların `Not` sınıfı ve `List<Not>` koleksiyonu ile yönetilmesi
- [x] Her notun **oluşturma ve son düzenleme tarihi** tutulur ve ekranda gösterilir

### İsteğe bağlı geliştirmeler

- [x] **Arama / filtreleme:** Başlık, içerik veya kategoriye göre anlık arama + kategori filtresi
- [x] **Otomatik kaydetme:** Her ekleme, güncelleme ve silme işleminden sonra dosyaya yazılır
- [x] **Kategori desteği:** Yazılabilir kategori kutusu; listede kategori ve tarih gösterilir
- [x] **Zengin metin:** Kalın, italik, altı çizili, yazı rengi (biçim RTF olarak saklanır)

### Diğer kullanıcı etkileşimleri

- Kaydedilmemiş değişiklik varsa başlık çubuğunda `*` işareti; not değiştirirken, yeni not açarken
  veya uygulamayı kapatırken **"Kaydedilsin mi?"** sorusu
- Silmeden önce onay
- Durum çubuğunda her işlemin sonucu (saatli)
- **Dosya → JSON Dosyasından Yükle / Farklı Kaydet** ile başka bir not dosyasıyla çalışma
- Klavye kısayolları: `Ctrl+N` yeni, `Ctrl+S` kaydet, `Ctrl+Del` sil, `Ctrl+E` .txt dışa aktar,
  `Ctrl+O` yükle, `Ctrl+B/I/U` biçimlendirme

## Kurulum ve Çalıştırma

### Gereksinimler

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- (İsteğe bağlı) Visual Studio 2022/2026 — `NotepadApp.slnx` dosyası doğrudan açılabilir

### Komut satırından

```powershell
git clone https://github.com/ayhayat932-svg/YMH219-NotepadApp.git
cd YMH219-NotepadApp
dotnet run --project src/NotepadApp
```

Farklı bir veri dosyası ile denemek için:

```powershell
dotnet run --project src/NotepadApp -- --veri C:\Temp\deneme.json
```

### Visual Studio ile

`NotepadApp.slnx` dosyasını açın → **F5**.

### Kullanım

1. **Yeni Not** ile boş not açın, başlık ve içerik yazıp **Ekle**'ye basın.
2. Listeden bir not seçip değiştirin ve **Güncelle**'ye basın.
3. **Sil** ile seçili notu (onay sonrası) silin.
4. **.txt Olarak Dışa Aktar** ile seçili notu metin dosyasına kaydedin.
5. Üstteki arama kutusu ve kategori listesi ile notları filtreleyin.

## Ekran Görüntüleri

**Ana ekran** — not listesi, biçimlendirilmiş içerik, oluşturma/düzenleme tarihleri:

![Ana ekran](docs/screenshots/ana-ekran.png)

**Arama** — "okul" araması ile 6 nottan 2'si listeleniyor:

![Arama ve filtreleme](docs/screenshots/arama-filtre.png)

## Hata Yönetimi

| Durum | Davranış |
|---|---|
| Veri dosyası yok (ilk açılış) | Boş not defteri ile başlar, ilk kayıtta dosya ve klasör oluşturulur |
| Veri dosyası boş | Boş liste olarak yüklenir |
| Veri dosyası bozuk (geçersiz JSON) | Kullanıcı uyarılır, bozuk dosyanın `*_tarih.bozuk.json` yedeği alınır, boş liste ile devam edilir |
| Menüden yüklenen dosya bozuk / bulunamadı | Hata gösterilir, mevcut notlar **değiştirilmez** |
| Dosyaya yazma izni yok / disk hatası | Hata mesajı gösterilir, notlar bellekte kalır |
| Yazma sırasında kesinti | Önce `.tmp` dosyasına yazılır, sonra değiştirilir; eski dosya bozulmaz |
| Not içindeki RTF bozuk | Düz metin içerik gösterilir |
| Başlıksız not | Kaydetmeye izin verilmez, kullanıcı uyarılır |

## Bilinen Sınırlamalar / Geliştirme Notları

- Notlar tek bir JSON dosyasında tutulur; aynı dosyayı aynı anda iki pencerede açmak son yazanın
  değişikliklerini geçerli kılar.
- `.txt` dışa aktarmada biçimlendirme (kalın, renk vb.) kaybolur; yalnızca düz metin yazılır.
- Kategoriler ayrı yönetilmez; notlarda kullanılan kategorilerden otomatik oluşturulur.
- Geliştirme fikirleri: birden çok notu tek seferde dışa aktarma, not sabitleme, şifreli kayıt.

## Geliştirici

- **Ad Soyad:** _(doldurulacak)_
- **Öğrenci No:** _(doldurulacak)_

YMH219 Nesne Tabanlı Programlama — Ek Uygulama Ödevi 6
