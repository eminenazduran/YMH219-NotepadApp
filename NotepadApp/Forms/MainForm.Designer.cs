#nullable enable

namespace NotepadApp.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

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
        toolTipBilgi = new ToolTip(components);

        // Menü Çubuğu
        menuStripAna = new MenuStrip();
        menuDosya = new ToolStripMenuItem("&Dosya");
        menuYeniNot = new ToolStripMenuItem("Yeni Not", null, btnYeniNot_Click) { ShortcutKeys = Keys.Control | Keys.N };
        menuKaydet = new ToolStripMenuItem("Notu Kaydet / Güncelle", null, btnKaydet_Click) { ShortcutKeys = Keys.Control | Keys.S };
        menuTumunuKaydet = new ToolStripMenuItem("Tümünü JSON Dosyasına Kaydet", null, menuTumunuKaydet_Click);
        menuYenidenYukle = new ToolStripMenuItem("JSON Dosyasından Yeniden Yükle", null, menuYenidenYukle_Click) { ShortcutKeys = Keys.F5 };
        menuFarkliJsonYukle = new ToolStripMenuItem("Farklı JSON Dosyasından Yükle...", null, menuFarkliJsonYukle_Click);
        menuJsonYedekAl = new ToolStripMenuItem("JSON Yedeğini Farklı Kaydet...", null, menuJsonYedekAl_Click);
        menuTxtDisaAktar = new ToolStripMenuItem("Seçili Notu .txt Olarak Dışa Aktar...", null, btnTxtDisaAktar_Click) { ShortcutKeys = Keys.Control | Keys.E };
        menuTxtIceAktar = new ToolStripMenuItem(".txt Dosyasından Not İçe Aktar...", null, menuTxtIceAktar_Click) { ShortcutKeys = Keys.Control | Keys.O };
        menuKayitKlasoruAc = new ToolStripMenuItem("Kayıt Dosyası Konumunu Aç", null, menuKayitKlasoruAc_Click);
        menuCikis = new ToolStripMenuItem("Çıkış", null, (_, _) => Close()) { ShortcutKeys = Keys.Alt | Keys.F4 };

        menuDuzen = new ToolStripMenuItem("&Düzen");
        menuNotuSil = new ToolStripMenuItem("Seçili Notu Sil", null, btnSil_Click);
        menuSabitleDegistir = new ToolStripMenuItem("Notu Sabitle / Sabitlemeyi Kaldır", null, menuSabitleDegistir_Click);
        menuOtomatikKaydet = new ToolStripMenuItem("Her İşlemden Sonra Otomatik Kaydet")
        {
            Checked = true,
            CheckOnClick = true
        };
        menuOtomatikKaydet.CheckedChanged += menuOtomatikKaydet_CheckedChanged;
        menuFiltreleriTemizle = new ToolStripMenuItem("Arama ve Kategori Filtresini Sıfırla", null, btnAramaTemizle_Click);

        menuBicim = new ToolStripMenuItem("&Biçim");
        menuKalin = new ToolStripMenuItem("Kalın", null, btnKalin_Click);
        menuItalik = new ToolStripMenuItem("İtalik", null, btnItalik_Click);
        menuAltiCizili = new ToolStripMenuItem("Altı Çizili", null, btnAltiCizili_Click);
        menuYaziTipiSec = new ToolStripMenuItem("Yazı Tipi Seç...", null, menuYaziTipiSec_Click);
        menuYaziRengiSec = new ToolStripMenuItem("Yazı Rengi Seç...", null, btnYaziRengi_Click);
        menuVurguRengiSec = new ToolStripMenuItem("Vurgu Rengi Seç...", null, btnVurguRengi_Click);
        menuMaddeIsareti = new ToolStripMenuItem("Madde İşareti Ekle / Kaldır", null, btnMaddeIsareti_Click);
        menuBicimTemizle = new ToolStripMenuItem("Biçimlendirmeyi Temizle", null, btnBicimTemizle_Click);

        menuYardim = new ToolStripMenuItem("&Yardım");
        menuOrnekNotlarEkle = new ToolStripMenuItem("Örnek Notları Yükle", null, menuOrnekNotlarEkle_Click);
        menuHakkinda = new ToolStripMenuItem("Hakkında", null, menuHakkinda_Click);

        menuDosya.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuYeniNot,
            menuKaydet,
            new ToolStripSeparator(),
            menuTumunuKaydet,
            menuYenidenYukle,
            menuFarkliJsonYukle,
            menuJsonYedekAl,
            new ToolStripSeparator(),
            menuTxtDisaAktar,
            menuTxtIceAktar,
            menuKayitKlasoruAc,
            new ToolStripSeparator(),
            menuCikis
        });

        menuDuzen.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuNotuSil,
            menuSabitleDegistir,
            new ToolStripSeparator(),
            menuOtomatikKaydet,
            menuFiltreleriTemizle
        });

        menuBicim.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuKalin,
            menuItalik,
            menuAltiCizili,
            new ToolStripSeparator(),
            menuYaziTipiSec,
            menuYaziRengiSec,
            menuVurguRengiSec,
            menuMaddeIsareti,
            new ToolStripSeparator(),
            menuBicimTemizle
        });

        menuYardim.DropDownItems.AddRange(new ToolStripItem[]
        {
            menuOrnekNotlarEkle,
            new ToolStripSeparator(),
            menuHakkinda
        });

        menuStripAna.BackColor = Color.White;
        menuStripAna.Font = new Font("Segoe UI", 9.25F);
        menuStripAna.Padding = new Padding(8, 3, 0, 3);
        menuStripAna.Items.AddRange(new ToolStripItem[] { menuDosya, menuDuzen, menuBicim, menuYardim });

        // Alt Durum Çubuğu (StatusStrip)
        statusStripAlt = new StatusStrip
        {
            BackColor = Color.White,
            Font = new Font("Segoe UI", 9F),
            SizingGrip = true
        };
        lblDurumMesaji = new ToolStripStatusLabel("Hazır.")
        {
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(51, 65, 85)
        };
        lblKelimeKarakter = new ToolStripStatusLabel("0 kelime | 0 karakter")
        {
            BorderSides = ToolStripStatusLabelBorderSides.Left,
            Padding = new Padding(10, 0, 10, 0),
            ForeColor = Color.FromArgb(100, 116, 139)
        };
        lblOtomatikKayitDurumu = new ToolStripStatusLabel("Otomatik Kayıt: Açık")
        {
            BorderSides = ToolStripStatusLabelBorderSides.Left,
            Padding = new Padding(10, 0, 10, 0),
            ForeColor = Color.FromArgb(4, 120, 87)
        };
        lblToplamNot = new ToolStripStatusLabel("Toplam: 0 Not")
        {
            BorderSides = ToolStripStatusLabelBorderSides.Left,
            Padding = new Padding(10, 0, 6, 0),
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 64, 175)
        };
        statusStripAlt.Items.AddRange(new ToolStripItem[]
        {
            lblDurumMesaji,
            lblKelimeKarakter,
            lblOtomatikKayitDurumu,
            lblToplamNot
        });

        // Ana Gövde Düzeni (Sol Liste Kartı + Sağ Düzenleyici Kartı)
        tlpAnaGovde = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(14, 12, 14, 12),
            BackColor = Color.FromArgb(241, 245, 249)
        };
        tlpAnaGovde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 370F));
        tlpAnaGovde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 14F));
        tlpAnaGovde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpAnaGovde.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // ================= SOL KART (ARAMA, KATEGORİ FİLTRESİ, LİSTE) =================
        pnlSolKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(14)
        };

        var tlpSol = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5
        };
        tlpSol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

        // Sol Başlık Satırı
        var tlpSolBaslik = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 8)
        };
        tlpSolBaslik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSolBaslik.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var lblSolBaslik = new Label
        {
            Text = "Kayıtlı Notlar",
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            Anchor = AnchorStyles.Left
        };
        lblListeSayac = new Label
        {
            Text = "0 Not",
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(37, 99, 235),
            BackColor = Color.FromArgb(239, 246, 255),
            Padding = new Padding(8, 3, 8, 3),
            AutoSize = true,
            Anchor = AnchorStyles.Right
        };
        tlpSolBaslik.Controls.Add(lblSolBaslik, 0, 0);
        tlpSolBaslik.Controls.Add(lblListeSayac, 1, 0);

        // Arama Kutusu Satırı
        var tlpArama = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 8)
        };
        tlpArama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpArama.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));

        txtArama = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F),
            PlaceholderText = "Başlık, içerik veya etikette ara...",
            Margin = new Padding(0, 2, 4, 2)
        };
        txtArama.TextChanged += Filtre_Degisti;

        btnAramaTemizle = new Button
        {
            Text = "×",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = Color.FromArgb(71, 85, 105),
            Margin = new Padding(0, 1, 0, 1),
            Cursor = Cursors.Hand
        };
        btnAramaTemizle.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnAramaTemizle.Click += btnAramaTemizle_Click;
        toolTipBilgi.SetToolTip(btnAramaTemizle, "Arama ve filtreyi temizle");

        tlpArama.Controls.Add(txtArama, 0, 0);
        tlpArama.Controls.Add(btnAramaTemizle, 1, 0);

        // Kategori Filtre Satırı
        var tlpKategoriFiltre = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 10)
        };
        tlpKategoriFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpKategoriFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var lblKategoriFiltre = new Label
        {
            Text = "Kategori:",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 0, 8, 0)
        };
        cmbKategoriFiltre = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.25F),
            Margin = new Padding(0)
        };
        cmbKategoriFiltre.SelectedIndexChanged += Filtre_Degisti;

        tlpKategoriFiltre.Controls.Add(lblKategoriFiltre, 0, 0);
        tlpKategoriFiltre.Controls.Add(cmbKategoriFiltre, 1, 0);

        // Not Listesi (ListBox) Çerçevesi
        var pnlListeCerceve = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(226, 232, 240),
            Padding = new Padding(1),
            Margin = new Padding(0, 0, 0, 10)
        };

        lstNotlar = new ListBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = 64,
            IntegralHeight = false,
            Font = new Font("Segoe UI", 9.5F)
        };
        lstNotlar.DrawItem += lstNotlar_DrawItem;
        lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;

        pnlListeCerceve.Controls.Add(lstNotlar);

        // Yeni Not Oluştur Butonu
        btnYeniNot = ButonOlustur("+ Yeni Not Oluştur", Color.FromArgb(13, 148, 136), Color.White, kalinYazi: true);
        btnYeniNot.Click += btnYeniNot_Click;
        toolTipBilgi.SetToolTip(btnYeniNot, "Yeni bir not oluşturmak için formu hazırlar (Ctrl+N)");

        tlpSol.Controls.Add(tlpSolBaslik, 0, 0);
        tlpSol.Controls.Add(tlpArama, 0, 1);
        tlpSol.Controls.Add(tlpKategoriFiltre, 0, 2);
        tlpSol.Controls.Add(pnlListeCerceve, 0, 3);
        tlpSol.Controls.Add(btnYeniNot, 0, 4);
        pnlSolKart.Controls.Add(tlpSol);

        // ================= SAĞ KART (NOT DÜZENLEYİCİ & ZENGİN METİN) =================
        pnlSagKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(18, 14, 18, 14)
        };

        var tlpSag = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 7
        };
        tlpSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

        // 1. Üst Bilgi ve Sabitleme Satırı
        var tlpUstBilgi = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 8)
        };
        tlpUstBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpUstBilgi.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        lblDuzenlemeModu = new Label
        {
            Text = "Yeni Not Oluşturuluyor",
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 64, 175),
            AutoSize = true,
            Anchor = AnchorStyles.Left
        };
        chkSabitle = new CheckBox
        {
            Text = "★ Listede Üste Sabitle",
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(180, 83, 9),
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            Cursor = Cursors.Hand
        };
        chkSabitle.CheckedChanged += GirdiAlani_Degisti;

        tlpUstBilgi.Controls.Add(lblDuzenlemeModu, 0, 0);
        tlpUstBilgi.Controls.Add(chkSabitle, 1, 0);

        // 2. Başlık Giriş Alanı
        var pnlBaslikGrubu = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 8)
        };
        pnlBaslikGrubu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var lblBaslik = new Label
        {
            Text = "Not Başlığı *",
            Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 3)
        };
        txtBaslik = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
            PlaceholderText = "Not başlığını girin...",
            Margin = new Padding(0)
        };
        txtBaslik.TextChanged += GirdiAlani_Degisti;

        pnlBaslikGrubu.Controls.Add(lblBaslik, 0, 0);
        pnlBaslikGrubu.Controls.Add(txtBaslik, 0, 1);

        // 3. Kategori ve Etiketler Satırı
        var tlpKategoriEtiket = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 3,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 10)
        };
        tlpKategoriEtiket.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        tlpKategoriEtiket.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 14F));
        tlpKategoriEtiket.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));

        var lblKategori = new Label
        {
            Text = "Kategori",
            Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 3)
        };
        var lblEtiketler = new Label
        {
            Text = "Etiketler (virgülle ayırın)",
            Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 3)
        };

        cmbKategori = new ComboBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F),
            DropDownStyle = ComboBoxStyle.DropDown,
            Margin = new Padding(0)
        };
        cmbKategori.TextChanged += GirdiAlani_Degisti;

        txtEtiketler = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F),
            PlaceholderText = "Örn: ymh219, ntp, json, ödev",
            Margin = new Padding(0)
        };
        txtEtiketler.TextChanged += GirdiAlani_Degisti;

        tlpKategoriEtiket.Controls.Add(lblKategori, 0, 0);
        tlpKategoriEtiket.Controls.Add(lblEtiketler, 2, 0);
        tlpKategoriEtiket.Controls.Add(cmbKategori, 0, 1);
        tlpKategoriEtiket.Controls.Add(txtEtiketler, 2, 1);

        // 4. Zengin Metin Biçimlendirme Araç Çubuğu
        var flpBicim = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(6, 5, 6, 5),
            Margin = new Padding(0, 0, 0, 4),
            WrapContents = true
        };

        btnKalin = BicimButonuOlustur("K", new Font("Segoe UI", 9F, FontStyle.Bold), 34, "Kalın (Ctrl+B)", btnKalin_Click);
        btnItalik = BicimButonuOlustur("T", new Font("Georgia", 9.5F, FontStyle.Italic), 34, "İtalik (Ctrl+I)", btnItalik_Click);
        btnAltiCizili = BicimButonuOlustur("A", new Font("Segoe UI", 9F, FontStyle.Underline), 34, "Altı Çizili (Ctrl+U)", btnAltiCizili_Click);

        var lblBoyut = new Label
        {
            Text = "Boyut:",
            Font = new Font("Segoe UI", 8.75F),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Margin = new Padding(8, 6, 4, 0)
        };

        cmbYaziBoyutu = new ComboBox
        {
            Width = 58,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9F),
            Margin = new Padding(0, 2, 8, 2)
        };
        cmbYaziBoyutu.Items.AddRange(new object[] { "9", "10", "10,5", "11", "12", "14", "16", "18", "20" });
        cmbYaziBoyutu.SelectedIndex = 2;
        cmbYaziBoyutu.SelectedIndexChanged += cmbYaziBoyutu_SelectedIndexChanged;

        btnYaziRengi = BicimButonuOlustur("Yazı Rengi", new Font("Segoe UI", 8.75F), 82, "Seçili metnin rengini değiştir", btnYaziRengi_Click);
        btnVurguRengi = BicimButonuOlustur("Vurgula", new Font("Segoe UI", 8.75F), 70, "Seçili metni sarı/renkli vurgula", btnVurguRengi_Click);
        btnMaddeIsareti = BicimButonuOlustur("• Liste", new Font("Segoe UI", 8.75F), 64, "Madde işaretli liste ekle/kaldır", btnMaddeIsareti_Click);
        btnBicimTemizle = BicimButonuOlustur("Temizle", new Font("Segoe UI", 8.75F), 68, "Zengin metin biçimlendirmesini sıfırla", btnBicimTemizle_Click);

        flpBicim.Controls.AddRange(new Control[]
        {
            btnKalin,
            btnItalik,
            btnAltiCizili,
            lblBoyut,
            cmbYaziBoyutu,
            btnYaziRengi,
            btnVurguRengi,
            btnMaddeIsareti,
            btnBicimTemizle
        });

        // 5. Zengin Metin Editörü (RichTextBox)
        var pnlIcerikCerceve = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(203, 213, 225),
            Padding = new Padding(1),
            Margin = new Padding(0, 0, 0, 8)
        };

        var pnlIcerikIcBosluk = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(10, 8, 10, 8)
        };

        rtbIcerik = new RichTextBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            Font = new Font("Segoe UI", 10.5F),
            AcceptsTab = true,
            DetectUrls = true
        };
        rtbIcerik.TextChanged += rtbIcerik_TextChanged;

        pnlIcerikIcBosluk.Controls.Add(rtbIcerik);
        pnlIcerikCerceve.Controls.Add(pnlIcerikIcBosluk);

        // 6. Oluşturma ve Son Düzenleme Tarihi Bilgi Çubuğu
        var tlpTarihler = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(0, 0, 0, 10)
        };
        tlpTarihler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpTarihler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        lblOlusturmaTarihi = new Label
        {
            Text = "Oluşturulma Tarihi: -",
            Font = new Font("Segoe UI", 8.75F),
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true,
            Anchor = AnchorStyles.Left
        };
        lblDuzenlemeTarihi = new Label
        {
            Text = "Son Düzenleme Tarihi: -",
            Font = new Font("Segoe UI", 8.75F),
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true,
            Anchor = AnchorStyles.Right
        };

        tlpTarihler.Controls.Add(lblOlusturmaTarihi, 0, 0);
        tlpTarihler.Controls.Add(lblDuzenlemeTarihi, 1, 0);

        // 7. Alt İşlem Butonları
        var tlpAltButonlar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 7,
            RowCount = 1,
            Margin = new Padding(0)
        };
        tlpAltButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        tlpAltButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
        tlpAltButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
        tlpAltButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
        tlpAltButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        tlpAltButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
        tlpAltButonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tlpAltButonlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        btnKaydet = ButonOlustur("Notu Ekle", Color.FromArgb(37, 99, 235), Color.White, kalinYazi: true);
        btnKaydet.Click += btnKaydet_Click;
        toolTipBilgi.SetToolTip(btnKaydet, "Notu kaydeder veya günceller (Ctrl+S)");

        btnTxtDisaAktar = ButonOlustur(".txt Dışa Aktar", Color.FromArgb(71, 85, 105), Color.White, kalinYazi: true);
        btnTxtDisaAktar.Click += btnTxtDisaAktar_Click;
        toolTipBilgi.SetToolTip(btnTxtDisaAktar, "Notu düz metin (.txt) dosyası olarak bilgisayara kaydeder (Ctrl+E)");

        btnFormuTemizle = ButonOlustur("Formu Temizle", Color.FromArgb(226, 232, 240), Color.FromArgb(30, 41, 59), kalinYazi: false);
        btnFormuTemizle.Click += btnFormuTemizle_Click;

        btnSil = ButonOlustur("Notu Sil", Color.FromArgb(220, 38, 38), Color.White, kalinYazi: true);
        btnSil.Click += btnSil_Click;
        toolTipBilgi.SetToolTip(btnSil, "Seçili notu kalıcı olarak siler");

        tlpAltButonlar.Controls.Add(btnKaydet, 0, 0);
        tlpAltButonlar.Controls.Add(btnTxtDisaAktar, 2, 0);
        tlpAltButonlar.Controls.Add(btnFormuTemizle, 4, 0);
        tlpAltButonlar.Controls.Add(btnSil, 6, 0);

        tlpSag.Controls.Add(tlpUstBilgi, 0, 0);
        tlpSag.Controls.Add(pnlBaslikGrubu, 0, 1);
        tlpSag.Controls.Add(tlpKategoriEtiket, 0, 2);
        tlpSag.Controls.Add(flpBicim, 0, 3);
        tlpSag.Controls.Add(pnlIcerikCerceve, 0, 4);
        tlpSag.Controls.Add(tlpTarihler, 0, 5);
        tlpSag.Controls.Add(tlpAltButonlar, 0, 6);
        pnlSagKart.Controls.Add(tlpSag);

        tlpAnaGovde.Controls.Add(pnlSolKart, 0, 0);
        tlpAnaGovde.Controls.Add(pnlSagKart, 2, 0);

        // Ana Form Özellikleri
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1180, 720);
        MinimumSize = new Size(960, 620);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5F);
        KeyPreview = true;
        MainMenuStrip = menuStripAna;
        Text = "Not Defteri Uygulaması — YMH 219 (File I/O & JSON Serialization)";

        // WinForms Docking sırası: önce Fill, sonra Bottom/Top
        Controls.Add(tlpAnaGovde);
        Controls.Add(statusStripAlt);
        Controls.Add(menuStripAna);

        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;
        KeyDown += MainForm_KeyDown;
    }

    private static Button ButonOlustur(string metin, Color arkaPlan, Color yaziRengi, bool kalinYazi)
    {
        var btn = new Button
        {
            Text = metin,
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = arkaPlan,
            ForeColor = yaziRengi,
            Font = new Font(kalinYazi ? "Segoe UI Semibold" : "Segoe UI", 9.5F, kalinYazi ? FontStyle.Bold : FontStyle.Regular),
            Margin = new Padding(0),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private Button BicimButonuOlustur(string metin, Font font, int genislik, string ipucu, EventHandler tiklamaOlayi)
    {
        var btn = new Button
        {
            Text = metin,
            Width = genislik,
            Height = 28,
            Font = font,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            Margin = new Padding(0, 0, 4, 0),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btn.Click += tiklamaOlayi;
        toolTipBilgi.SetToolTip(btn, ipucu);
        return btn;
    }

    #endregion

    private ToolTip toolTipBilgi = null!;
    private MenuStrip menuStripAna = null!;
    private ToolStripMenuItem menuDosya = null!;
    private ToolStripMenuItem menuYeniNot = null!;
    private ToolStripMenuItem menuKaydet = null!;
    private ToolStripMenuItem menuTumunuKaydet = null!;
    private ToolStripMenuItem menuYenidenYukle = null!;
    private ToolStripMenuItem menuFarkliJsonYukle = null!;
    private ToolStripMenuItem menuJsonYedekAl = null!;
    private ToolStripMenuItem menuTxtDisaAktar = null!;
    private ToolStripMenuItem menuTxtIceAktar = null!;
    private ToolStripMenuItem menuKayitKlasoruAc = null!;
    private ToolStripMenuItem menuCikis = null!;
    private ToolStripMenuItem menuDuzen = null!;
    private ToolStripMenuItem menuNotuSil = null!;
    private ToolStripMenuItem menuSabitleDegistir = null!;
    private ToolStripMenuItem menuOtomatikKaydet = null!;
    private ToolStripMenuItem menuFiltreleriTemizle = null!;
    private ToolStripMenuItem menuBicim = null!;
    private ToolStripMenuItem menuKalin = null!;
    private ToolStripMenuItem menuItalik = null!;
    private ToolStripMenuItem menuAltiCizili = null!;
    private ToolStripMenuItem menuYaziTipiSec = null!;
    private ToolStripMenuItem menuYaziRengiSec = null!;
    private ToolStripMenuItem menuVurguRengiSec = null!;
    private ToolStripMenuItem menuMaddeIsareti = null!;
    private ToolStripMenuItem menuBicimTemizle = null!;
    private ToolStripMenuItem menuYardim = null!;
    private ToolStripMenuItem menuOrnekNotlarEkle = null!;
    private ToolStripMenuItem menuHakkinda = null!;

    private StatusStrip statusStripAlt = null!;
    private ToolStripStatusLabel lblDurumMesaji = null!;
    private ToolStripStatusLabel lblKelimeKarakter = null!;
    private ToolStripStatusLabel lblOtomatikKayitDurumu = null!;
    private ToolStripStatusLabel lblToplamNot = null!;

    private TableLayoutPanel tlpAnaGovde = null!;
    private Panel pnlSolKart = null!;
    private Panel pnlSagKart = null!;

    private Label lblListeSayac = null!;
    private TextBox txtArama = null!;
    private Button btnAramaTemizle = null!;
    private ComboBox cmbKategoriFiltre = null!;
    private ListBox lstNotlar = null!;
    private Button btnYeniNot = null!;

    private Label lblDuzenlemeModu = null!;
    private CheckBox chkSabitle = null!;
    private TextBox txtBaslik = null!;
    private ComboBox cmbKategori = null!;
    private TextBox txtEtiketler = null!;
    private Button btnKalin = null!;
    private Button btnItalik = null!;
    private Button btnAltiCizili = null!;
    private ComboBox cmbYaziBoyutu = null!;
    private Button btnYaziRengi = null!;
    private Button btnVurguRengi = null!;
    private Button btnMaddeIsareti = null!;
    private Button btnBicimTemizle = null!;
    private RichTextBox rtbIcerik = null!;
    private Label lblOlusturmaTarihi = null!;
    private Label lblDuzenlemeTarihi = null!;
    private Button btnKaydet = null!;
    private Button btnTxtDisaAktar = null!;
    private Button btnFormuTemizle = null!;
    private Button btnSil = null!;
}
