using System.Diagnostics;
using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp;

/// <summary>
/// Ana pencere: sol tarafta not listesi ve arama, sağ tarafta seçili notun düzenleyicisi.
/// Her ekleme / güncelleme / silme işleminden sonra notlar otomatik olarak JSON dosyasına kaydedilir.
/// </summary>
public partial class MainForm : Form
{
    private const string TumKategoriler = "(Tüm kategoriler)";

    private readonly NotDeposu _depo;

    /// <summary>Düzenleyicide açık olan not; null ise yeni (henüz eklenmemiş) bir not yazılıyordur.</summary>
    private Not? _seciliNot;

    /// <summary>Düzenleyicide kaydedilmemiş değişiklik var mı?</summary>
    private bool _degisti;

    /// <summary>Kod ile alan doldururken olayların "değişti" saymaması için.</summary>
    private bool _yukleniyor;

    public MainForm(string veriDosyasi)
    {
        InitializeComponent();
        _depo = new NotDeposu(new JsonNotKaydedici(veriDosyasi));

        toolTip.SetToolTip(btnKaydet, "Notu kaydeder (Ctrl+S)");
        toolTip.SetToolTip(btnYeni, "Yeni boş not açar (Ctrl+N)");
        toolTip.SetToolTip(btnSil, "Seçili notu siler (Ctrl+Del)");
        toolTip.SetToolTip(btnTxtAktar, "Seçili notu düz metin dosyası olarak kaydeder (Ctrl+E)");
    }

    // ------------------------------------------------------------------
    // Açılış / kapanış
    // ------------------------------------------------------------------

    private void MainForm_Load(object? sender, EventArgs e)
    {
        NotlariDosyadanYukle(_depo.DosyaYolu, acilista: true);
        YeniNotAc();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!KaydedilmemisDegisiklikleriSor())
            e.Cancel = true;
    }

    // ------------------------------------------------------------------
    // Yükleme / kaydetme (File I/O + JSON)
    // ------------------------------------------------------------------

    /// <returns>Yükleme başarılıysa true.</returns>
    private bool NotlariDosyadanYukle(string yol, bool acilista)
    {
        try
        {
            var sonuc = _depo.Yukle(yol);
            ListeyiYenile();
            DurumYaz($"{sonuc.Mesaj}  (Dosya: {Path.GetFileName(yol)})");
            if (!sonuc.DosyaBulundu && !acilista)
                MessageBox.Show(this, "Seçilen dosya bulunamadı.", "Yükleme",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }
        catch (NotDosyasiException ex)
        {
            if (acilista)
            {
                // Bozuk dosyanın üzerine yazmadan önce yedeğini al, sonra boş liste ile devam et.
                string yedekBilgisi;
                try
                {
                    string yedek = JsonNotKaydedici.BozukDosyayiYedekle(ex.DosyaYolu);
                    yedekBilgisi = $"Bozuk dosyanın bir kopyası şuraya alındı:\n{yedek}";
                }
                catch (Exception yedekHatasi)
                {
                    yedekBilgisi = $"Bozuk dosyanın yedeği alınamadı: {yedekHatasi.Message}";
                }

                MessageBox.Show(this,
                    $"{ex.Message}\n\n{yedekBilgisi}\n\nUygulama boş bir not defteri ile açılacak.",
                    "Not dosyası okunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Not dosyası bozuktu; boş not defteri ile başlandı.");
                ListeyiYenile();
            }
            else
            {
                MessageBox.Show(this, $"{ex.Message}\n\nMevcut notlarınız değiştirilmedi.",
                    "Yükleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Yükleme başarısız oldu.");
            }
            return false;
        }
        finally
        {
            DosyaEtiketiniGuncelle();
        }
    }

    /// <summary>Her işlemden sonra çağrılır: tüm notları JSON dosyasına yazar.</summary>
    private bool OtomatikKaydet()
    {
        try
        {
            _depo.Kaydet();
            return true;
        }
        catch (NotDosyasiException ex)
        {
            MessageBox.Show(this, ex.Message, "Kaydetme hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            DurumYaz("Notlar dosyaya kaydedilemedi!");
            return false;
        }
    }

    private void mnuYukle_Click(object? sender, EventArgs e)
    {
        if (!KaydedilmemisDegisiklikleriSor())
            return;

        using var dialog = new OpenFileDialog
        {
            Title = "Not dosyası seç",
            Filter = "JSON not dosyası (*.json)|*.json|Tüm dosyalar (*.*)|*.*",
            InitialDirectory = Path.GetDirectoryName(_depo.DosyaYolu)
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        if (NotlariDosyadanYukle(dialog.FileName, acilista: false))
            YeniNotAc();
    }

    private void mnuFarkliKaydet_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Tüm notları farklı kaydet",
            Filter = "JSON not dosyası (*.json)|*.json",
            FileName = "notlar.json",
            InitialDirectory = Path.GetDirectoryName(_depo.DosyaYolu)
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _depo.FarkliKaydet(dialog.FileName);
            DurumYaz($"{_depo.Sayi} not kaydedildi: {Path.GetFileName(dialog.FileName)}");
        }
        catch (NotDosyasiException ex)
        {
            MessageBox.Show(this, ex.Message, "Kaydetme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        DosyaEtiketiniGuncelle();
    }

    // ------------------------------------------------------------------
    // Not ekleme / düzenleme / silme
    // ------------------------------------------------------------------

    private void btnYeni_Click(object? sender, EventArgs e)
    {
        if (!KaydedilmemisDegisiklikleriSor())
            return;
        YeniNotAc();
    }

    private void btnKaydet_Click(object? sender, EventArgs e) => DuzenleyiciyiKaydet();

    /// <returns>Kaydetme başarılıysa true.</returns>
    private bool DuzenleyiciyiKaydet()
    {
        string baslik = txtBaslik.Text.Trim();
        if (baslik.Length == 0)
        {
            MessageBox.Show(this, "Lütfen nota bir başlık verin.", "Başlık gerekli",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtBaslik.Focus();
            return false;
        }

        string icerik = rtbIcerik.Text;
        string rtf = rtbIcerik.Rtf ?? string.Empty;
        string kategori = cmbKategori.Text;

        bool yeni = _seciliNot is null;
        if (_seciliNot is null)
            _seciliNot = _depo.Ekle(baslik, icerik, rtf, kategori);
        else
            _depo.Guncelle(_seciliNot, baslik, icerik, rtf, kategori);

        _degisti = false;
        bool kaydedildi = OtomatikKaydet();

        KategorileriYenile();
        ListeyiYenile(_seciliNot);
        NotuDuzenleyicideGoster(_seciliNot);

        if (kaydedildi)
            DurumYaz(yeni ? $"\"{baslik}\" eklendi ve kaydedildi." : $"\"{baslik}\" güncellendi ve kaydedildi.");
        return true;
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (_seciliNot is null)
        {
            if (_degisti && MessageBox.Show(this, "Kaydedilmemiş yeni not silinsin mi?", "Sil",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                YeniNotAc();
                DurumYaz("Taslak silindi.");
            }
            else if (!_degisti)
            {
                DurumYaz("Silmek için listeden bir not seçin.");
            }
            return;
        }

        var cevap = MessageBox.Show(this,
            $"\"{_seciliNot.Baslik}\" adlı not kalıcı olarak silinecek. Emin misiniz?",
            "Notu sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes)
            return;

        string baslik = _seciliNot.Baslik;
        _depo.Sil(_seciliNot);
        bool kaydedildi = OtomatikKaydet();

        YeniNotAc();
        KategorileriYenile();
        ListeyiYenile();
        if (kaydedildi)
            DurumYaz($"\"{baslik}\" silindi.");
    }

    private void btnTxtAktar_Click(object? sender, EventArgs e)
    {
        if (_seciliNot is null && !_degisti)
        {
            MessageBox.Show(this, "Dışa aktarmak için listeden bir not seçin veya yeni bir not yazın.",
                "Dışa aktar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // Ekrandaki son hâl dışa aktarılsın diye önce kaydet.
        if (_degisti || _seciliNot is null)
        {
            if (!DuzenleyiciyiKaydet())
                return;
        }

        var not = _seciliNot!;
        using var dialog = new SaveFileDialog
        {
            Title = "Notu düz metin olarak dışa aktar",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = TxtDisaAktarici.GuvenliDosyaAdi(not.Baslik) + ".txt",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            TxtDisaAktarici.DisaAktar(not, dialog.FileName);
            DurumYaz($"\"{not.Baslik}\" dışa aktarıldı: {dialog.FileName}");
        }
        catch (NotDosyasiException ex)
        {
            MessageBox.Show(this, ex.Message, "Dışa aktarma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ------------------------------------------------------------------
    // Liste, arama ve seçim
    // ------------------------------------------------------------------

    private void ListeyiYenile(Not? secilecek = null)
    {
        secilecek ??= _seciliNot;
        string? kategori = cmbKategoriFiltre.SelectedItem as string;
        if (kategori == TumKategoriler)
            kategori = null;

        var notlar = _depo.Filtrele(txtArama.Text.Trim(), kategori);

        _yukleniyor = true;
        lstNotlar.BeginUpdate();
        lstNotlar.Items.Clear();
        foreach (var not in notlar)
            lstNotlar.Items.Add(not);
        lstNotlar.SelectedItem = secilecek is not null && notlar.Contains(secilecek) ? secilecek : null;
        lstNotlar.EndUpdate();
        _yukleniyor = false;

        lblNotSayisi.Text = notlar.Count == _depo.Sayi
            ? $"{_depo.Sayi} not"
            : $"{notlar.Count} / {_depo.Sayi} not gösteriliyor";

        if (cmbKategoriFiltre.Items.Count == 0)
            KategorileriYenile();
    }

    private void KategorileriYenile()
    {
        var kategoriler = _depo.Kategoriler();

        _yukleniyor = true;
        string? filtre = cmbKategoriFiltre.SelectedItem as string;
        cmbKategoriFiltre.Items.Clear();
        cmbKategoriFiltre.Items.Add(TumKategoriler);
        foreach (var k in kategoriler)
            cmbKategoriFiltre.Items.Add(k);
        cmbKategoriFiltre.SelectedItem = filtre is not null && cmbKategoriFiltre.Items.Contains(filtre)
            ? filtre : TumKategoriler;

        string yazilan = cmbKategori.Text;
        cmbKategori.Items.Clear();
        foreach (var k in kategoriler)
            cmbKategori.Items.Add(k);
        cmbKategori.Text = yazilan;
        _yukleniyor = false;
    }

    private void txtArama_TextChanged(object? sender, EventArgs e) => ListeyiYenile();

    private void cmbKategoriFiltre_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_yukleniyor)
            ListeyiYenile();
    }

    private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_yukleniyor || lstNotlar.SelectedItem is not Not secilen || secilen == _seciliNot)
            return;

        if (!KaydedilmemisDegisiklikleriSor())
        {
            // Kullanıcı vazgeçti: seçimi eski nota geri al.
            _yukleniyor = true;
            lstNotlar.SelectedItem = _seciliNot;
            _yukleniyor = false;
            return;
        }

        // Soru sırasında kaydedilmiş olabilir; listedeki seçimi koru.
        _seciliNot = secilen;
        NotuDuzenleyicideGoster(secilen);
        ListeyiYenile(secilen);
        DurumYaz($"\"{secilen.Baslik}\" açıldı.");
    }

    /// <summary>Listeyi iki satırlı çizer: başlık (kalın) + kategori ve düzenleme tarihi (gri).</summary>
    private void lstNotlar_DrawItem(object? sender, DrawItemEventArgs e)
    {
        e.DrawBackground();
        if (e.Index < 0 || e.Index >= lstNotlar.Items.Count)
            return;

        var not = (Not)lstNotlar.Items[e.Index];
        bool secili = (e.State & DrawItemState.Selected) != 0;
        Color anaRenk = secili ? SystemColors.HighlightText : SystemColors.WindowText;
        Color ikincilRenk = secili ? SystemColors.HighlightText : SystemColors.GrayText;

        var bounds = e.Bounds;
        using var baslikFont = new Font(lstNotlar.Font, FontStyle.Bold);
        var baslikAlan = new Rectangle(bounds.X + 6, bounds.Y + 3, bounds.Width - 12, bounds.Height / 2);
        var altAlan = new Rectangle(bounds.X + 6, bounds.Y + bounds.Height / 2, bounds.Width - 12, bounds.Height / 2 - 2);
        const TextFormatFlags bayraklar = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter;

        TextRenderer.DrawText(e.Graphics, not.Baslik, baslikFont, baslikAlan, anaRenk, bayraklar);
        TextRenderer.DrawText(e.Graphics, $"{not.Kategori} · {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}",
            lstNotlar.Font, altAlan, ikincilRenk, bayraklar);

        using var cizgi = new Pen(SystemColors.ControlLight);
        e.Graphics.DrawLine(cizgi, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
        e.DrawFocusRectangle();
    }

    // ------------------------------------------------------------------
    // Düzenleyici
    // ------------------------------------------------------------------

    private void YeniNotAc()
    {
        _seciliNot = null;
        _yukleniyor = true;
        txtBaslik.Clear();
        rtbIcerik.Clear();
        cmbKategori.Text = "Genel";
        _yukleniyor = false;
        _degisti = false;

        _yukleniyor = true;
        lstNotlar.ClearSelected();
        _yukleniyor = false;

        lblTarihler.Text = "Yeni not — henüz kaydedilmedi";
        btnKaydet.Text = "Ekle";
        PencereBasliginiGuncelle();
        txtBaslik.Focus();
    }

    private void NotuDuzenleyicideGoster(Not not)
    {
        _yukleniyor = true;
        txtBaslik.Text = not.Baslik;
        cmbKategori.Text = not.Kategori;
        try
        {
            if (!string.IsNullOrEmpty(not.IcerikRtf))
                rtbIcerik.Rtf = not.IcerikRtf;
            else
                rtbIcerik.Text = not.Icerik;
        }
        catch (ArgumentException)
        {
            // RTF bozuksa düz metin içeriğe geri dön.
            rtbIcerik.Text = not.Icerik;
        }
        _yukleniyor = false;
        _degisti = false;

        lblTarihler.Text = $"Oluşturulma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}    " +
                           $"Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        btnKaydet.Text = "Güncelle";
        PencereBasliginiGuncelle();
    }

    private void Duzenleyici_Degisti(object? sender, EventArgs e)
    {
        if (_yukleniyor || _degisti)
            return;
        _degisti = true;
        PencereBasliginiGuncelle();
    }

    /// <summary>
    /// Kaydedilmemiş değişiklik varsa kullanıcıya sorar.
    /// </summary>
    /// <returns>İşleme devam edilebilirse true, kullanıcı vazgeçtiyse false.</returns>
    private bool KaydedilmemisDegisiklikleriSor()
    {
        if (!_degisti)
            return true;

        // Hiçbir şey yazılmamış yeni not için sormaya gerek yok.
        if (_seciliNot is null && txtBaslik.Text.Trim().Length == 0 && rtbIcerik.TextLength == 0)
            return true;

        string ad = _seciliNot?.Baslik ?? (txtBaslik.Text.Trim().Length > 0 ? txtBaslik.Text.Trim() : "Yeni not");
        var cevap = MessageBox.Show(this,
            $"\"{ad}\" notunda kaydedilmemiş değişiklikler var. Kaydedilsin mi?",
            "Kaydedilmemiş değişiklikler", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        return cevap switch
        {
            DialogResult.Yes => DuzenleyiciyiKaydet(),
            DialogResult.No => Vazgec(),
            _ => false
        };

        bool Vazgec()
        {
            _degisti = false;
            return true;
        }
    }

    // ------------------------------------------------------------------
    // Biçimlendirme (RichTextBox)
    // ------------------------------------------------------------------

    private void StilDegistir(FontStyle stil)
    {
        var mevcut = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
        var yeniStil = mevcut.Style ^ stil;
        rtbIcerik.SelectionFont = new Font(mevcut, yeniStil);
        rtbIcerik.Focus();
    }

    private void mnuKalin_Click(object? sender, EventArgs e) => StilDegistir(FontStyle.Bold);
    private void mnuItalik_Click(object? sender, EventArgs e) => StilDegistir(FontStyle.Italic);
    private void mnuAltiCizili_Click(object? sender, EventArgs e) => StilDegistir(FontStyle.Underline);

    private void mnuYaziRengi_Click(object? sender, EventArgs e)
    {
        using var dialog = new ColorDialog { Color = rtbIcerik.SelectionColor };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            rtbIcerik.SelectionColor = dialog.Color;
        rtbIcerik.Focus();
    }

    private void mnuBicimTemizle_Click(object? sender, EventArgs e)
    {
        if (rtbIcerik.SelectionLength == 0)
            rtbIcerik.SelectAll();
        rtbIcerik.SelectionFont = rtbIcerik.Font;
        rtbIcerik.SelectionColor = rtbIcerik.ForeColor;
        rtbIcerik.Focus();
    }

    // ------------------------------------------------------------------
    // Diğer
    // ------------------------------------------------------------------

    private void mnuCikis_Click(object? sender, EventArgs e) => Close();

    private void mnuVeriKlasoru_Click(object? sender, EventArgs e)
    {
        string? klasor = Path.GetDirectoryName(_depo.DosyaYolu);
        if (klasor is null)
            return;
        Directory.CreateDirectory(klasor);
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{klasor}\"") { UseShellExecute = true });
    }

    private void mnuHakkinda_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this,
            "Not Defteri\nYMH219 Nesne Tabanlı Programlama — Ek Uygulama Ödevi 6\n\n" +
            "Notlar JSON biçiminde şu dosyada saklanır:\n" + _depo.DosyaYolu,
            "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void DurumYaz(string mesaj) => lblDurum.Text = $"[{DateTime.Now:HH:mm:ss}] {mesaj}";

    private void DosyaEtiketiniGuncelle()
    {
        lblDurum.ToolTipText = "Notların kaydedildiği JSON dosyası:\n" + _depo.DosyaYolu;
    }

    private void PencereBasliginiGuncelle()
    {
        string ad = _seciliNot?.Baslik ?? "Yeni not";
        Text = $"{(_degisti ? "* " : "")}{ad} — Not Defteri";
    }
}
