namespace NotepadApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuStrip = new MenuStrip();
        mnuDosya = new ToolStripMenuItem();
        mnuYeniNot = new ToolStripMenuItem();
        mnuKaydet = new ToolStripMenuItem();
        mnuSil = new ToolStripMenuItem();
        mnuAyirici1 = new ToolStripSeparator();
        mnuYukle = new ToolStripMenuItem();
        mnuFarkliKaydet = new ToolStripMenuItem();
        mnuAyirici2 = new ToolStripSeparator();
        mnuTxtAktar = new ToolStripMenuItem();
        mnuAyirici3 = new ToolStripSeparator();
        mnuCikis = new ToolStripMenuItem();
        mnuBicim = new ToolStripMenuItem();
        mnuKalin = new ToolStripMenuItem();
        mnuItalik = new ToolStripMenuItem();
        mnuAltiCizili = new ToolStripMenuItem();
        mnuAyirici4 = new ToolStripSeparator();
        mnuYaziRengi = new ToolStripMenuItem();
        mnuBicimTemizle = new ToolStripMenuItem();
        mnuYardim = new ToolStripMenuItem();
        mnuVeriKlasoru = new ToolStripMenuItem();
        mnuHakkinda = new ToolStripMenuItem();
        statusStrip = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        splitContainer = new SplitContainer();
        tlpSol = new TableLayoutPanel();
        lblAra = new Label();
        txtArama = new TextBox();
        cmbKategoriFiltre = new ComboBox();
        lstNotlar = new ListBox();
        lblNotSayisi = new Label();
        tlpSag = new TableLayoutPanel();
        lblBaslik = new Label();
        txtBaslik = new TextBox();
        lblKategori = new Label();
        cmbKategori = new ComboBox();
        rtbIcerik = new RichTextBox();
        lblTarihler = new Label();
        flpButonlar = new FlowLayoutPanel();
        btnYeni = new Button();
        btnKaydet = new Button();
        btnSil = new Button();
        btnTxtAktar = new Button();
        toolTip = new ToolTip(components);
        menuStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        tlpSol.SuspendLayout();
        tlpSag.SuspendLayout();
        flpButonlar.SuspendLayout();
        SuspendLayout();
        //
        // menuStrip
        //
        menuStrip.ImageScalingSize = new Size(20, 20);
        menuStrip.Items.AddRange(new ToolStripItem[] { mnuDosya, mnuBicim, mnuYardim });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1000, 28);
        menuStrip.TabIndex = 0;
        //
        // mnuDosya
        //
        mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuYeniNot, mnuKaydet, mnuSil, mnuAyirici1, mnuYukle, mnuFarkliKaydet, mnuAyirici2, mnuTxtAktar, mnuAyirici3, mnuCikis });
        mnuDosya.Name = "mnuDosya";
        mnuDosya.Text = "&Dosya";
        //
        // mnuYeniNot
        //
        mnuYeniNot.Name = "mnuYeniNot";
        mnuYeniNot.ShortcutKeys = Keys.Control | Keys.N;
        mnuYeniNot.Text = "&Yeni Not";
        mnuYeniNot.Click += btnYeni_Click;
        //
        // mnuKaydet
        //
        mnuKaydet.Name = "mnuKaydet";
        mnuKaydet.ShortcutKeys = Keys.Control | Keys.S;
        mnuKaydet.Text = "Notu &Kaydet";
        mnuKaydet.Click += btnKaydet_Click;
        //
        // mnuSil
        //
        mnuSil.Name = "mnuSil";
        mnuSil.ShortcutKeys = Keys.Control | Keys.Delete;
        mnuSil.Text = "Notu &Sil";
        mnuSil.Click += btnSil_Click;
        //
        // mnuYukle
        //
        mnuYukle.Name = "mnuYukle";
        mnuYukle.ShortcutKeys = Keys.Control | Keys.O;
        mnuYukle.Text = "JSON Dosyasından &Yükle...";
        mnuYukle.Click += mnuYukle_Click;
        //
        // mnuFarkliKaydet
        //
        mnuFarkliKaydet.Name = "mnuFarkliKaydet";
        mnuFarkliKaydet.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
        mnuFarkliKaydet.Text = "Tüm Notları &Farklı Kaydet...";
        mnuFarkliKaydet.Click += mnuFarkliKaydet_Click;
        //
        // mnuTxtAktar
        //
        mnuTxtAktar.Name = "mnuTxtAktar";
        mnuTxtAktar.ShortcutKeys = Keys.Control | Keys.E;
        mnuTxtAktar.Text = "Notu .txt Olarak &Dışa Aktar...";
        mnuTxtAktar.Click += btnTxtAktar_Click;
        //
        // mnuCikis
        //
        mnuCikis.Name = "mnuCikis";
        mnuCikis.ShortcutKeys = Keys.Alt | Keys.F4;
        mnuCikis.Text = "Çı&kış";
        mnuCikis.Click += mnuCikis_Click;
        //
        // mnuBicim
        //
        mnuBicim.DropDownItems.AddRange(new ToolStripItem[] { mnuKalin, mnuItalik, mnuAltiCizili, mnuAyirici4, mnuYaziRengi, mnuBicimTemizle });
        mnuBicim.Name = "mnuBicim";
        mnuBicim.Text = "&Biçim";
        //
        // mnuKalin
        //
        mnuKalin.Name = "mnuKalin";
        mnuKalin.ShortcutKeys = Keys.Control | Keys.B;
        mnuKalin.Text = "&Kalın";
        mnuKalin.Click += mnuKalin_Click;
        //
        // mnuItalik
        //
        mnuItalik.Name = "mnuItalik";
        mnuItalik.ShortcutKeys = Keys.Control | Keys.I;
        mnuItalik.Text = "İ&talik";
        mnuItalik.Click += mnuItalik_Click;
        //
        // mnuAltiCizili
        //
        mnuAltiCizili.Name = "mnuAltiCizili";
        mnuAltiCizili.ShortcutKeys = Keys.Control | Keys.U;
        mnuAltiCizili.Text = "&Altı Çizili";
        mnuAltiCizili.Click += mnuAltiCizili_Click;
        //
        // mnuYaziRengi
        //
        mnuYaziRengi.Name = "mnuYaziRengi";
        mnuYaziRengi.Text = "Yazı &Rengi...";
        mnuYaziRengi.Click += mnuYaziRengi_Click;
        //
        // mnuBicimTemizle
        //
        mnuBicimTemizle.Name = "mnuBicimTemizle";
        mnuBicimTemizle.Text = "Biçimi &Temizle";
        mnuBicimTemizle.Click += mnuBicimTemizle_Click;
        //
        // mnuYardim
        //
        mnuYardim.DropDownItems.AddRange(new ToolStripItem[] { mnuVeriKlasoru, mnuHakkinda });
        mnuYardim.Name = "mnuYardim";
        mnuYardim.Text = "&Yardım";
        //
        // mnuVeriKlasoru
        //
        mnuVeriKlasoru.Name = "mnuVeriKlasoru";
        mnuVeriKlasoru.Text = "Veri Dosyasının Klasörünü Aç";
        mnuVeriKlasoru.Click += mnuVeriKlasoru_Click;
        //
        // mnuHakkinda
        //
        mnuHakkinda.Name = "mnuHakkinda";
        mnuHakkinda.Text = "&Hakkında";
        mnuHakkinda.Click += mnuHakkinda_Click;
        //
        // statusStrip
        //
        statusStrip.ImageScalingSize = new Size(20, 20);
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip.Location = new Point(0, 674);
        statusStrip.Name = "statusStrip";
        statusStrip.ShowItemToolTips = true;
        statusStrip.Size = new Size(1000, 26);
        statusStrip.TabIndex = 2;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // splitContainer
        //
        splitContainer.Dock = DockStyle.Fill;
        splitContainer.Location = new Point(0, 28);
        splitContainer.Name = "splitContainer";
        //
        // splitContainer.Panel1
        //
        splitContainer.Panel1.Controls.Add(tlpSol);
        splitContainer.Panel1MinSize = 220;
        //
        // splitContainer.Panel2
        //
        splitContainer.Panel2.Controls.Add(tlpSag);
        splitContainer.Size = new Size(1000, 646);
        splitContainer.SplitterDistance = 300;
        splitContainer.TabIndex = 1;
        //
        // tlpSol
        //
        tlpSol.ColumnCount = 1;
        tlpSol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSol.Controls.Add(lblAra, 0, 0);
        tlpSol.Controls.Add(txtArama, 0, 1);
        tlpSol.Controls.Add(cmbKategoriFiltre, 0, 2);
        tlpSol.Controls.Add(lstNotlar, 0, 3);
        tlpSol.Controls.Add(lblNotSayisi, 0, 4);
        tlpSol.Dock = DockStyle.Fill;
        tlpSol.Name = "tlpSol";
        tlpSol.Padding = new Padding(8);
        tlpSol.RowCount = 5;
        tlpSol.RowStyles.Add(new RowStyle());
        tlpSol.RowStyles.Add(new RowStyle());
        tlpSol.RowStyles.Add(new RowStyle());
        tlpSol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSol.RowStyles.Add(new RowStyle());
        tlpSol.TabIndex = 0;
        //
        // lblAra
        //
        lblAra.AutoSize = true;
        lblAra.Name = "lblAra";
        lblAra.Text = "Notlarda ara (başlık / içerik / kategori):";
        //
        // txtArama
        //
        txtArama.Dock = DockStyle.Fill;
        txtArama.Name = "txtArama";
        txtArama.PlaceholderText = "Aramak için yazın...";
        txtArama.TabIndex = 0;
        txtArama.TextChanged += txtArama_TextChanged;
        //
        // cmbKategoriFiltre
        //
        cmbKategoriFiltre.Dock = DockStyle.Fill;
        cmbKategoriFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKategoriFiltre.Name = "cmbKategoriFiltre";
        cmbKategoriFiltre.TabIndex = 1;
        cmbKategoriFiltre.SelectedIndexChanged += cmbKategoriFiltre_SelectedIndexChanged;
        //
        // lstNotlar
        //
        lstNotlar.Dock = DockStyle.Fill;
        lstNotlar.DrawMode = DrawMode.OwnerDrawFixed;
        lstNotlar.IntegralHeight = false;
        lstNotlar.ItemHeight = 44;
        lstNotlar.Name = "lstNotlar";
        lstNotlar.TabIndex = 2;
        lstNotlar.DrawItem += lstNotlar_DrawItem;
        lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
        //
        // lblNotSayisi
        //
        lblNotSayisi.AutoSize = true;
        lblNotSayisi.ForeColor = SystemColors.GrayText;
        lblNotSayisi.Name = "lblNotSayisi";
        lblNotSayisi.Text = "0 not";
        //
        // tlpSag
        //
        tlpSag.ColumnCount = 2;
        tlpSag.ColumnStyles.Add(new ColumnStyle());
        tlpSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSag.Controls.Add(lblBaslik, 0, 0);
        tlpSag.Controls.Add(txtBaslik, 1, 0);
        tlpSag.Controls.Add(lblKategori, 0, 1);
        tlpSag.Controls.Add(cmbKategori, 1, 1);
        tlpSag.Controls.Add(rtbIcerik, 0, 2);
        tlpSag.Controls.Add(lblTarihler, 0, 3);
        tlpSag.Controls.Add(flpButonlar, 0, 4);
        tlpSag.SetColumnSpan(rtbIcerik, 2);
        tlpSag.SetColumnSpan(lblTarihler, 2);
        tlpSag.SetColumnSpan(flpButonlar, 2);
        tlpSag.Dock = DockStyle.Fill;
        tlpSag.Name = "tlpSag";
        tlpSag.Padding = new Padding(8);
        tlpSag.RowCount = 5;
        tlpSag.RowStyles.Add(new RowStyle());
        tlpSag.RowStyles.Add(new RowStyle());
        tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSag.RowStyles.Add(new RowStyle());
        tlpSag.RowStyles.Add(new RowStyle());
        tlpSag.TabIndex = 0;
        //
        // lblBaslik
        //
        lblBaslik.Anchor = AnchorStyles.Left;
        lblBaslik.AutoSize = true;
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Text = "Başlık:";
        //
        // txtBaslik
        //
        txtBaslik.Dock = DockStyle.Fill;
        txtBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        txtBaslik.MaxLength = 200;
        txtBaslik.Name = "txtBaslik";
        txtBaslik.PlaceholderText = "Not başlığı";
        txtBaslik.TabIndex = 0;
        txtBaslik.TextChanged += Duzenleyici_Degisti;
        //
        // lblKategori
        //
        lblKategori.Anchor = AnchorStyles.Left;
        lblKategori.AutoSize = true;
        lblKategori.Name = "lblKategori";
        lblKategori.Text = "Kategori:";
        //
        // cmbKategori
        //
        cmbKategori.Anchor = AnchorStyles.Left;
        cmbKategori.Name = "cmbKategori";
        cmbKategori.Size = new Size(220, 28);
        cmbKategori.TabIndex = 1;
        cmbKategori.TextChanged += Duzenleyici_Degisti;
        //
        // rtbIcerik
        //
        rtbIcerik.AcceptsTab = true;
        rtbIcerik.Dock = DockStyle.Fill;
        rtbIcerik.Font = new Font("Segoe UI", 10.5F);
        rtbIcerik.Name = "rtbIcerik";
        rtbIcerik.TabIndex = 2;
        rtbIcerik.Text = "";
        rtbIcerik.TextChanged += Duzenleyici_Degisti;
        //
        // lblTarihler
        //
        lblTarihler.AutoSize = true;
        lblTarihler.ForeColor = SystemColors.GrayText;
        lblTarihler.Margin = new Padding(3, 6, 3, 6);
        lblTarihler.Name = "lblTarihler";
        lblTarihler.Text = "Yeni not";
        //
        // flpButonlar
        //
        flpButonlar.AutoSize = true;
        flpButonlar.Controls.Add(btnYeni);
        flpButonlar.Controls.Add(btnKaydet);
        flpButonlar.Controls.Add(btnSil);
        flpButonlar.Controls.Add(btnTxtAktar);
        flpButonlar.Dock = DockStyle.Fill;
        flpButonlar.Name = "flpButonlar";
        flpButonlar.TabIndex = 3;
        //
        // btnYeni
        //
        btnYeni.AutoSize = true;
        btnYeni.Name = "btnYeni";
        btnYeni.Padding = new Padding(8, 2, 8, 2);
        btnYeni.TabIndex = 0;
        btnYeni.Text = "Yeni Not";
        btnYeni.UseVisualStyleBackColor = true;
        btnYeni.Click += btnYeni_Click;
        //
        // btnKaydet
        //
        btnKaydet.AutoSize = true;
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Padding = new Padding(8, 2, 8, 2);
        btnKaydet.TabIndex = 1;
        btnKaydet.Text = "Ekle";
        btnKaydet.UseVisualStyleBackColor = true;
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnSil
        //
        btnSil.AutoSize = true;
        btnSil.Name = "btnSil";
        btnSil.Padding = new Padding(8, 2, 8, 2);
        btnSil.TabIndex = 2;
        btnSil.Text = "Sil";
        btnSil.UseVisualStyleBackColor = true;
        btnSil.Click += btnSil_Click;
        //
        // btnTxtAktar
        //
        btnTxtAktar.AutoSize = true;
        btnTxtAktar.Name = "btnTxtAktar";
        btnTxtAktar.Padding = new Padding(8, 2, 8, 2);
        btnTxtAktar.TabIndex = 3;
        btnTxtAktar.Text = ".txt Olarak Dışa Aktar";
        btnTxtAktar.UseVisualStyleBackColor = true;
        btnTxtAktar.Click += btnTxtAktar_Click;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 700);
        Controls.Add(splitContainer);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(760, 480);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Not Defteri";
        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        tlpSol.ResumeLayout(false);
        tlpSol.PerformLayout();
        tlpSag.ResumeLayout(false);
        tlpSag.PerformLayout();
        flpButonlar.ResumeLayout(false);
        flpButonlar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem mnuDosya;
    private ToolStripMenuItem mnuYeniNot;
    private ToolStripMenuItem mnuKaydet;
    private ToolStripMenuItem mnuSil;
    private ToolStripSeparator mnuAyirici1;
    private ToolStripMenuItem mnuYukle;
    private ToolStripMenuItem mnuFarkliKaydet;
    private ToolStripSeparator mnuAyirici2;
    private ToolStripMenuItem mnuTxtAktar;
    private ToolStripSeparator mnuAyirici3;
    private ToolStripMenuItem mnuCikis;
    private ToolStripMenuItem mnuBicim;
    private ToolStripMenuItem mnuKalin;
    private ToolStripMenuItem mnuItalik;
    private ToolStripMenuItem mnuAltiCizili;
    private ToolStripSeparator mnuAyirici4;
    private ToolStripMenuItem mnuYaziRengi;
    private ToolStripMenuItem mnuBicimTemizle;
    private ToolStripMenuItem mnuYardim;
    private ToolStripMenuItem mnuVeriKlasoru;
    private ToolStripMenuItem mnuHakkinda;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurum;
    private SplitContainer splitContainer;
    private TableLayoutPanel tlpSol;
    private Label lblAra;
    private TextBox txtArama;
    private ComboBox cmbKategoriFiltre;
    private ListBox lstNotlar;
    private Label lblNotSayisi;
    private TableLayoutPanel tlpSag;
    private Label lblBaslik;
    private TextBox txtBaslik;
    private Label lblKategori;
    private ComboBox cmbKategori;
    private RichTextBox rtbIcerik;
    private Label lblTarihler;
    private FlowLayoutPanel flpButonlar;
    private Button btnYeni;
    private Button btnKaydet;
    private Button btnSil;
    private Button btnTxtAktar;
    private ToolTip toolTip;
}
