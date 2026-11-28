using System.Diagnostics;
using System.Globalization;
using NotepadApp.Helpers;
using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp.Forms;

/// <summary>
/// Not Defteri uygulamasının ana penceresi.
/// Kullanıcı etkileşimlerini, form kontrollerini ve olayları NotYoneticisi ile koordine eder.
/// </summary>
public partial class MainForm : Form
{
    private readonly NotYoneticisi _notYoneticisi;
    private readonly Font _varsayilanEditorFontu = new("Segoe UI", 10.5F, FontStyle.Regular);

    private Guid? _seciliNotId;
    private bool _arayuzYukleniyorMu;
    private bool _degisiklikVarMi;

    public MainForm() : this(new NotYoneticisi())
    {
    }

    public MainForm(NotYoneticisi notYoneticisi)
    {
        _notYoneticisi = notYoneticisi ?? throw new ArgumentNullException(nameof(notYoneticisi));
        InitializeComponent();
    }

    /// <summary>
    /// Uygulama açıldığında notları JSON dosyasından otomatik olarak geri yükler.
    /// </summary>
    private void MainForm_Load(object? sender, EventArgs e)
    {
        YuklemeSonucu sonuc = _notYoneticisi.BaslangictaYukle();

        KategoriSecenekleriniGuncelle();
        NotListesiniYenile();
        YeniNotModunaGec(odaklan: false);

        if (!string.IsNullOrWhiteSpace(sonuc.UyariMesaji))
        {
            MessageBox.Show(
                this,
                sonuc.UyariMesaji,
                "Not Dosyası Uyarısı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            DurumGuncelle("Uyarı ile başlatıldı; temiz not listesi hazır.");
        }
        else if (sonuc.DosyaBulunamadiMi)
        {
            DurumGuncelle("Kayıt dosyası henüz mevcut değil; ilk notunuzu ekleyerek başlayabilirsiniz.");
        }
        else
        {
            DurumGuncelle($"{_notYoneticisi.ToplamNotSayisi} adet not JSON dosyasından otomatik olarak yüklendi.");
            if (lstNotlar.Items.Count > 0)
            {
                lstNotlar.SelectedIndex = 0;
            }
        }
    }

    /// <summary>
    /// Klavye kısayollarını (zengin metin ve arama) yönetir.
    /// </summary>
    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.F)
        {
            txtArama.Focus();
            txtArama.SelectAll();
            e.SuppressKeyPress = true;
            return;
        }

        if (!rtbIcerik.Focused)
        {
            return;
        }

        if (e.Control && e.KeyCode == Keys.B)
        {
            ZenginMetinYardimcisi.YaziStiliDegistir(rtbIcerik, FontStyle.Bold);
            e.SuppressKeyPress = true;
        }
        else if (e.Control && e.KeyCode == Keys.I)
        {
            ZenginMetinYardimcisi.YaziStiliDegistir(rtbIcerik, FontStyle.Italic);
            e.SuppressKeyPress = true;
        }
        else if (e.Control && e.KeyCode == Keys.U)
        {
            ZenginMetinYardimcisi.YaziStiliDegistir(rtbIcerik, FontStyle.Underline);
            e.SuppressKeyPress = true;
        }
    }

    /// <summary>
    /// Uygulama kapatılırken kaydedilmemiş değişiklikleri kontrol eder ve verileri korur.
    /// </summary>
    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_degisiklikVarMi && !string.IsNullOrWhiteSpace(txtBaslik.Text))
        {
            DialogResult yanit = MessageBox.Show(
                this,
                "Düzenleme alanında kaydedilmemiş değişiklikleriniz var.\nÇıkmadan önce bu notu kaydetmek ister misiniz?",
                "Kaydedilmemiş Değişiklikler",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (yanit == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

            if (yanit == DialogResult.Yes && !KaydetVeyaGuncelleIslemiYap())
            {
                e.Cancel = true;
                return;
            }
        }

        try
        {
            if (!_notYoneticisi.OtomatikKaydetAktif)
            {
                _notYoneticisi.Kaydet();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Kapanış sırasında notlar kaydedilirken hata oluştu:\n{ex.Message}",
                "Kaydetme Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // ================= CRUD İŞLEMLERİ (EKLE, LİSTELE, DÜZENLE, SİL) =================

    private void btnYeniNot_Click(object? sender, EventArgs e)
    {
        YeniNotModunaGec(odaklan: true);
        DurumGuncelle("Yeni not oluşturma moduna geçildi.");
    }

    private void btnFormuTemizle_Click(object? sender, EventArgs e)
    {
        YeniNotModunaGec(odaklan: true);
        DurumGuncelle("Düzenleme formu temizlendi.");
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        KaydetVeyaGuncelleIslemiYap();
    }

    private bool KaydetVeyaGuncelleIslemiYap()
    {
        string baslik = txtBaslik.Text.Trim();
        if (string.IsNullOrWhiteSpace(baslik))
        {
            MessageBox.Show(
                this,
                "Lütfen not için geçerli bir başlık giriniz.",
                "Eksik Başlık",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtBaslik.Focus();
            return false;
        }

        string duzIcerik = rtbIcerik.Text;
        string rtfIcerik = rtbIcerik.Rtf ?? string.Empty;
        string kategori = string.IsNullOrWhiteSpace(cmbKategori.Text) ? "Genel" : cmbKategori.Text.Trim();
        List<string> etiketler = Not.MetindenEtiketleriAyristir(txtEtiketler.Text);
        bool sabitMi = chkSabitle.Checked;

        try
        {
            if (_seciliNotId == null)
            {
                Not eklenenNot = _notYoneticisi.NotEkle(baslik, duzIcerik, kategori, etiketler, rtfIcerik, sabitMi);
                _degisiklikVarMi = false;
                KategoriSecenekleriniGuncelle();
                NotListesiniYenile(eklenenNot.Id);
                NotuFormaYukle(eklenenNot);

                string otoMesaj = _notYoneticisi.OtomatikKaydetAktif ? " ve JSON dosyasına otomatik kaydedildi" : "";
                DurumGuncelle($"\"{eklenenNot.Baslik}\" eklendi{otoMesaj} ({DateTime.Now:HH:mm:ss}).");
            }
            else
            {
                Guid duzenlenenId = _seciliNotId.Value;
                bool guncellendi = _notYoneticisi.NotGuncelle(duzenlenenId, baslik, duzIcerik, kategori, etiketler, rtfIcerik, sabitMi);

                if (!guncellendi)
                {
                    MessageBox.Show(this, "Güncellenecek not koleksiyonda bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                _degisiklikVarMi = false;
                KategoriSecenekleriniGuncelle();
                NotListesiniYenile(duzenlenenId);

                Not? guncelNot = _notYoneticisi.IdIleGetir(duzenlenenId);
                if (guncelNot != null)
                {
                    NotuFormaYukle(guncelNot);
                }

                string otoMesaj = _notYoneticisi.OtomatikKaydetAktif ? " ve otomatik kaydedildi" : "";
                DurumGuncelle($"Not güncellendi{otoMesaj} ({DateTime.Now:HH:mm:ss}).");
            }

            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Not kaydedilirken bir hata oluştu:\n{ex.Message}",
                "Kaydetme Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return false;
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (_seciliNotId == null)
        {
            MessageBox.Show(
                this,
                "Silmek için lütfen sol listeden bir not seçiniz.",
                "Not Seçilmedi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        Not? silinecekNot = _notYoneticisi.IdIleGetir(_seciliNotId.Value);
        if (silinecekNot == null)
        {
            return;
        }

        DialogResult onay = MessageBox.Show(
            this,
            $"\"{silinecekNot.Baslik}\" başlıklı notu silmek istediğinize emin misiniz?",
            "Not Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _notYoneticisi.NotSil(silinecekNot.Id);
            KategoriSecenekleriniGuncelle();
            NotListesiniYenile();
            YeniNotModunaGec(odaklan: false);
            DurumGuncelle($"\"{silinecekNot.Baslik}\" silindi.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Not silinirken dosya kaydı sırasında hata oluştu:\n{ex.Message}",
                "Silme Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // ================= DOSYA İŞLEMLERİ & .TXT DIŞA / İÇE AKTARMA =================

    private void btnTxtDisaAktar_Click(object? sender, EventArgs e)
    {
        Not? aktarilacakNot = null;

        if (_seciliNotId != null)
        {
            aktarilacakNot = _notYoneticisi.IdIleGetir(_seciliNotId.Value);
        }

        if (aktarilacakNot == null)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) && string.IsNullOrWhiteSpace(rtbIcerik.Text))
            {
                MessageBox.Show(
                    this,
                    "Dışa aktarmak için listeden bir not seçin veya başlık/içerik girin.",
                    "Dışa Aktarma",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string geciciBaslik = string.IsNullOrWhiteSpace(txtBaslik.Text) ? "Başlıksız Not" : txtBaslik.Text.Trim();
            aktarilacakNot = new Not(
                geciciBaslik,
                rtbIcerik.Text,
                cmbKategori.Text,
                Not.MetindenEtiketleriAyristir(txtEtiketler.Text));
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Notu Düz Metin (.txt) Olarak Dışa Aktar",
            Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*",
            DefaultExt = "txt",
            FileName = DosyaServisi.GuvenliDosyaAdiOlustur(aktarilacakNot.Baslik)
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _notYoneticisi.NotuTxtDisaAktar(aktarilacakNot, dialog.FileName);
            DurumGuncelle($"Not başarıyla .txt olarak dışa aktarıldı: {Path.GetFileName(dialog.FileName)}");
            MessageBox.Show(
                this,
                $"Not başarıyla düz metin (.txt) dosyası olarak kaydedildi:\n\n{dialog.FileName}",
                "Dışa Aktarma Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Dışa aktarma sırasında hata oluştu:\n{ex.Message}",
                "Dışa Aktarma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void menuTxtIceAktar_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Düz Metin (.txt) Dosyasından Not İçe Aktar",
            Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            Not yeniNot = _notYoneticisi.TxtDosyasindanIceriAktar(dialog.FileName);
            KategoriSecenekleriniGuncelle();
            NotListesiniYenile(yeniNot.Id);
            NotuFormaYukle(yeniNot);
            DurumGuncelle($"\"{yeniNot.Baslik}\" metin dosyasından içe aktarıldı.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Metin dosyası içe aktarılırken hata oluştu:\n{ex.Message}",
                "İçe Aktarma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void menuTumunuKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            _notYoneticisi.Kaydet();
            DurumGuncelle($"Tüm notlar ({_notYoneticisi.ToplamNotSayisi} adet) JSON dosyasına kaydedildi ({DateTime.Now:HH:mm:ss}).");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Kaydetme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void menuYenidenYukle_Click(object? sender, EventArgs e)
    {
        JsonDosyasindanYukleVeGuncelle(ozelDosyaYolu: null);
    }

    private void menuFarkliJsonYukle_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "JSON Not Dosyasından Yükle",
            Filter = "JSON Dosyası (*.json)|*.json|Tüm Dosyalar (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            JsonDosyasindanYukleVeGuncelle(dialog.FileName);
        }
    }

    private void JsonDosyasindanYukleVeGuncelle(string? ozelDosyaYolu)
    {
        YuklemeSonucu sonuc = _notYoneticisi.DosyadanYenidenYukle(ozelDosyaYolu);

        if (!string.IsNullOrWhiteSpace(sonuc.UyariMesaji))
        {
            MessageBox.Show(
                this,
                sonuc.UyariMesaji,
                "Yükleme Uyarısı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        if (!sonuc.DosyaBulunamadiMi)
        {
            KategoriSecenekleriniGuncelle();
            NotListesiniYenile();
            YeniNotModunaGec(odaklan: false);

            if (lstNotlar.Items.Count > 0)
            {
                lstNotlar.SelectedIndex = 0;
            }

            if (ozelDosyaYolu != null && _notYoneticisi.OtomatikKaydetAktif && sonuc.Basarili)
            {
                _notYoneticisi.Kaydet();
            }

            DurumGuncelle($"{_notYoneticisi.ToplamNotSayisi} adet not dosyadan yüklendi.");
        }
    }

    private void menuJsonYedekAl_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "JSON Yedeğini Farklı Kaydet",
            Filter = "JSON Dosyası (*.json)|*.json",
            DefaultExt = "json",
            FileName = $"notlar_yedek_{DateTime.Now:yyyyMMdd_HHmm}.json"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _notYoneticisi.Kaydet(dialog.FileName);
            DurumGuncelle($"JSON yedeği kaydedildi: {Path.GetFileName(dialog.FileName)}");
            MessageBox.Show(this, $"Not yedeği başarıyla kaydedildi:\n{dialog.FileName}", "Yedekleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Yedekleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void menuKayitKlasoruAc_Click(object? sender, EventArgs e)
    {
        try
        {
            string? klasor = Path.GetDirectoryName(_notYoneticisi.KayitDosyaYolu);
            if (!string.IsNullOrWhiteSpace(klasor) && Directory.Exists(klasor))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = klasor,
                    UseShellExecute = true
                });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Klasör açılamadı:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ================= LİSTELEME, FİLTRELEME VE SEÇİM OLAYLARI =================

    private void lstNotlar_DrawItem(object? sender, DrawItemEventArgs e)
    {
        NotListesiCizici.ListeOgesiCiz(lstNotlar, e);
    }

    private void lstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_arayuzYukleniyorMu)
        {
            return;
        }

        if (lstNotlar.SelectedItem is Not secilenNot)
        {
            NotuFormaYukle(secilenNot);
        }
    }

    private void Filtre_Degisti(object? sender, EventArgs e)
    {
        if (_arayuzYukleniyorMu)
        {
            return;
        }

        NotListesiniYenile(_seciliNotId);
    }

    private void btnAramaTemizle_Click(object? sender, EventArgs e)
    {
        _arayuzYukleniyorMu = true;
        txtArama.Clear();
        if (cmbKategoriFiltre.Items.Count > 0)
        {
            cmbKategoriFiltre.SelectedIndex = 0;
        }
        _arayuzYukleniyorMu = false;

        NotListesiniYenile(_seciliNotId);
        DurumGuncelle("Arama ve kategori filtreleri temizlendi.");
    }

    private void menuSabitleDegistir_Click(object? sender, EventArgs e)
    {
        if (_seciliNotId == null)
        {
            chkSabitle.Checked = !chkSabitle.Checked;
            return;
        }

        try
        {
            Guid id = _seciliNotId.Value;
            _notYoneticisi.SabitlemeDurumuDegistir(id);
            NotListesiniYenile(id);

            Not? guncel = _notYoneticisi.IdIleGetir(id);
            if (guncel != null)
            {
                NotuFormaYukle(guncel);
                DurumGuncelle(guncel.SabitlendiMi ? "Not listenin üstüne sabitlendi." : "Notun sabitlemesi kaldırıldı.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void menuOtomatikKaydet_CheckedChanged(object? sender, EventArgs e)
    {
        _notYoneticisi.OtomatikKaydetAktif = menuOtomatikKaydet.Checked;
        lblOtomatikKayitDurumu.Text = _notYoneticisi.OtomatikKaydetAktif
            ? "Otomatik Kayıt: Açık"
            : "Otomatik Kayıt: Kapalı";
        lblOtomatikKayitDurumu.ForeColor = _notYoneticisi.OtomatikKaydetAktif
            ? Color.FromArgb(4, 120, 87)
            : Color.FromArgb(180, 83, 9);
    }

    // ================= ZENGİN METİN (RICHTEXTBOX) BİÇİMLENDİRME =================

    private void btnKalin_Click(object? sender, EventArgs e) =>
        ZenginMetinYardimcisi.YaziStiliDegistir(rtbIcerik, FontStyle.Bold);

    private void btnItalik_Click(object? sender, EventArgs e) =>
        ZenginMetinYardimcisi.YaziStiliDegistir(rtbIcerik, FontStyle.Italic);

    private void btnAltiCizili_Click(object? sender, EventArgs e) =>
        ZenginMetinYardimcisi.YaziStiliDegistir(rtbIcerik, FontStyle.Underline);

    private void cmbYaziBoyutu_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_arayuzYukleniyorMu || cmbYaziBoyutu.SelectedItem == null)
        {
            return;
        }

        string secim = cmbYaziBoyutu.SelectedItem.ToString()!.Replace(',', '.');
        if (float.TryParse(secim, NumberStyles.Float, CultureInfo.InvariantCulture, out float boyut))
        {
            ZenginMetinYardimcisi.YaziBoyutuUygula(rtbIcerik, boyut);
        }
    }

    private void menuYaziTipiSec_Click(object? sender, EventArgs e)
    {
        using var fontDialog = new FontDialog
        {
            Font = rtbIcerik.SelectionFont ?? rtbIcerik.Font
        };

        if (fontDialog.ShowDialog(this) == DialogResult.OK)
        {
            rtbIcerik.SelectionFont = fontDialog.Font;
            rtbIcerik.Focus();
        }
    }

    private void btnYaziRengi_Click(object? sender, EventArgs e)
    {
        using var renkDialog = new ColorDialog
        {
            Color = rtbIcerik.SelectionColor,
            FullOpen = true
        };

        if (renkDialog.ShowDialog(this) == DialogResult.OK)
        {
            ZenginMetinYardimcisi.YaziRengiUygula(rtbIcerik, renkDialog.Color);
        }
    }

    private void btnVurguRengi_Click(object? sender, EventArgs e)
    {
        Color mevcutVurgu = rtbIcerik.SelectionBackColor;
        Color yeniVurgu = mevcutVurgu == Color.FromArgb(254, 240, 138)
            ? rtbIcerik.BackColor
            : Color.FromArgb(254, 240, 138);

        ZenginMetinYardimcisi.VurguRengiUygula(rtbIcerik, yeniVurgu);
    }

    private void btnMaddeIsareti_Click(object? sender, EventArgs e) =>
        ZenginMetinYardimcisi.MaddeIsaretiDegistir(rtbIcerik);

    private void btnBicimTemizle_Click(object? sender, EventArgs e) =>
        ZenginMetinYardimcisi.BicimlendirmeyiTemizle(rtbIcerik, _varsayilanEditorFontu);

    private void rtbIcerik_TextChanged(object? sender, EventArgs e)
    {
        KelimeSayaciniGuncelle();
        GirdiAlani_Degisti(sender, e);
    }

    private void GirdiAlani_Degisti(object? sender, EventArgs e)
    {
        if (!_arayuzYukleniyorMu)
        {
            _degisiklikVarMi = true;
        }
    }

    // ================= YARDIM VE ÖRNEK VERİ =================

    private void menuOrnekNotlarEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            _notYoneticisi.OrnekNotlariEkle();
            KategoriSecenekleriniGuncelle();
            NotListesiniYenile();
            if (lstNotlar.Items.Count > 0)
            {
                lstNotlar.SelectedIndex = 0;
            }
            DurumGuncelle("Örnek notlar koleksiyona eklendi ve kaydedildi.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void menuHakkinda_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(
            this,
            "Not Defteri Uygulaması (YMH 219 - Nesne Tabanlı Programlama)\n\n" +
            "Özellikler:\n" +
            "• Not ekleme, listeleme, düzenleme ve silme (CRUD)\n" +
            "• System.Text.Json ve StreamReader/StreamWriter ile kalıcı kayıt\n" +
            "• Düz metin (.txt) dışa ve içe aktarma\n" +
            "• Başlık, içerik ve etikete göre anlık arama + kategori filtreleme\n" +
            "• RichTextBox zengin metin biçimlendirme ve otomatik kaydetme\n\n" +
            $"Aktif Kayıt Dosyası:\n{_notYoneticisi.KayitDosyaYolu}",
            "Uygulama Hakkında",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    // ================= YARDIMCI ARAYÜZ METOTLARI =================

    private void KategoriSecenekleriniGuncelle()
    {
        _arayuzYukleniyorMu = true;

        string mevcutFiltre = cmbKategoriFiltre.SelectedItem?.ToString() ?? "Tüm Kategoriler";
        string mevcutEditorKategori = cmbKategori.Text;

        List<string> kategoriler = _notYoneticisi.TumKategorileriGetir();

        cmbKategoriFiltre.BeginUpdate();
        cmbKategoriFiltre.Items.Clear();
        cmbKategoriFiltre.Items.Add("Tüm Kategoriler");
        foreach (string kat in kategoriler)
        {
            cmbKategoriFiltre.Items.Add(kat);
        }

        int filtreIndeks = cmbKategoriFiltre.Items.IndexOf(mevcutFiltre);
        cmbKategoriFiltre.SelectedIndex = filtreIndeks >= 0 ? filtreIndeks : 0;
        cmbKategoriFiltre.EndUpdate();

        cmbKategori.BeginUpdate();
        cmbKategori.Items.Clear();
        foreach (string kat in kategoriler)
        {
            cmbKategori.Items.Add(kat);
        }
        cmbKategori.Text = string.IsNullOrWhiteSpace(mevcutEditorKategori) ? "Genel" : mevcutEditorKategori;
        cmbKategori.EndUpdate();

        _arayuzYukleniyorMu = false;
    }

    private void NotListesiniYenile(Guid? secilecekId = null)
    {
        _arayuzYukleniyorMu = true;

        string arama = txtArama.Text;
        string? kategoriFiltresi = cmbKategoriFiltre.SelectedItem?.ToString();

        List<Not> filtrelenenler = _notYoneticisi.FiltrelenmisNotlariGetir(arama, kategoriFiltresi);

        lstNotlar.BeginUpdate();
        lstNotlar.Items.Clear();

        int secilecekIndeks = -1;
        for (int i = 0; i < filtrelenenler.Count; i++)
        {
            lstNotlar.Items.Add(filtrelenenler[i]);
            if (secilecekId.HasValue && filtrelenenler[i].Id == secilecekId.Value)
            {
                secilecekIndeks = i;
            }
        }

        if (secilecekIndeks >= 0)
        {
            lstNotlar.SelectedIndex = secilecekIndeks;
        }

        lstNotlar.EndUpdate();

        lblListeSayac.Text = $"{filtrelenenler.Count} Not";
        lblToplamNot.Text = $"Toplam: {_notYoneticisi.ToplamNotSayisi} Not";

        _arayuzYukleniyorMu = false;
    }

    private void NotuFormaYukle(Not not)
    {
        _arayuzYukleniyorMu = true;

        _seciliNotId = not.Id;
        lblDuzenlemeModu.Text = "Not Düzenleniyor";
        lblDuzenlemeModu.ForeColor = Color.FromArgb(30, 64, 175);

        txtBaslik.Text = not.Baslik;
        cmbKategori.Text = not.Kategori;
        txtEtiketler.Text = not.EtiketleriMetinOlarakGetir();
        chkSabitle.Checked = not.SabitlendiMi;

        rtbIcerik.Clear();
        if (!string.IsNullOrWhiteSpace(not.ZenginIcerikRtf))
        {
            try
            {
                rtbIcerik.Rtf = not.ZenginIcerikRtf;
            }
            catch (ArgumentException)
            {
                rtbIcerik.Text = not.Icerik;
            }
        }
        else
        {
            rtbIcerik.Text = not.Icerik;
        }

        lblOlusturmaTarihi.Text = $"Oluşturulma Tarihi: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}";
        lblDuzenlemeTarihi.Text = $"Son Düzenleme Tarihi: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}";

        btnKaydet.Text = "Değişiklikleri Kaydet";
        btnSil.Enabled = true;
        btnSil.BackColor = Color.FromArgb(220, 38, 38);

        KelimeSayaciniGuncelle();
        _degisiklikVarMi = false;
        _arayuzYukleniyorMu = false;
    }

    private void YeniNotModunaGec(bool odaklan)
    {
        _arayuzYukleniyorMu = true;

        _seciliNotId = null;
        lstNotlar.ClearSelected();

        lblDuzenlemeModu.Text = "Yeni Not Oluşturuluyor";
        lblDuzenlemeModu.ForeColor = Color.FromArgb(13, 148, 136);

        txtBaslik.Clear();
        cmbKategori.Text = "Genel";
        txtEtiketler.Clear();
        chkSabitle.Checked = false;

        rtbIcerik.Clear();
        rtbIcerik.Font = _varsayilanEditorFontu;
        rtbIcerik.ForeColor = Color.FromArgb(30, 41, 59);

        lblOlusturmaTarihi.Text = "Oluşturulma Tarihi: - (Henüz kaydedilmedi)";
        lblDuzenlemeTarihi.Text = "Son Düzenleme Tarihi: -";

        btnKaydet.Text = "Notu Ekle";
        btnSil.Enabled = false;
        btnSil.BackColor = Color.FromArgb(203, 213, 225);

        KelimeSayaciniGuncelle();
        _degisiklikVarMi = false;
        _arayuzYukleniyorMu = false;

        if (odaklan)
        {
            txtBaslik.Focus();
        }
    }

    private void KelimeSayaciniGuncelle()
    {
        string metin = rtbIcerik.Text;
        int kelimeSayisi = ZenginMetinYardimcisi.KelimeSayisiHesapla(metin);
        lblKelimeKarakter.Text = $"{kelimeSayisi} kelime | {metin.Length} karakter";
    }

    private void DurumGuncelle(string mesaj)
    {
        lblDurumMesaji.Text = mesaj;
    }
}
