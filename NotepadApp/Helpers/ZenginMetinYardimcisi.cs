namespace NotepadApp.Helpers;

/// <summary>
/// RichTextBox kontrolü üzerinde kalın, italik, altı çizili, yazı boyutu, renk
/// ve madde işareti gibi basit zengin metin biçimlendirme işlemlerini yönetir.
/// </summary>
public static class ZenginMetinYardimcisi
{
    /// <summary>
    /// Seçili metne verilen yazı stilini (Bold, Italic, Underline, Strikeout) ekler veya kaldırır.
    /// </summary>
    public static void YaziStiliDegistir(RichTextBox rtb, FontStyle hedefStil)
    {
        ArgumentNullException.ThrowIfNull(rtb);

        Font bazFont = rtb.SelectionFont ?? rtb.Font;
        FontStyle yeniStil = bazFont.Style ^ hedefStil;

        rtb.SelectionFont = new Font(bazFont.FontFamily, bazFont.Size, yeniStil);
        rtb.Focus();
    }

    /// <summary>
    /// Seçili metnin yazı boyutunu günceller.
    /// </summary>
    public static void YaziBoyutuUygula(RichTextBox rtb, float yeniBoyut)
    {
        ArgumentNullException.ThrowIfNull(rtb);
        if (yeniBoyut < 6f || yeniBoyut > 72f)
        {
            return;
        }

        Font bazFont = rtb.SelectionFont ?? rtb.Font;
        rtb.SelectionFont = new Font(bazFont.FontFamily, yeniBoyut, bazFont.Style);
        rtb.Focus();
    }

    /// <summary>
    /// Seçili metnin yazı rengini değiştirir.
    /// </summary>
    public static void YaziRengiUygula(RichTextBox rtb, Color renk)
    {
        ArgumentNullException.ThrowIfNull(rtb);
        rtb.SelectionColor = renk;
        rtb.Focus();
    }

    /// <summary>
    /// Seçili metnin arka plan vurgu (highlight) rengini değiştirir.
    /// </summary>
    public static void VurguRengiUygula(RichTextBox rtb, Color renk)
    {
        ArgumentNullException.ThrowIfNull(rtb);
        rtb.SelectionBackColor = renk;
        rtb.Focus();
    }

    /// <summary>
    /// Seçili paragrafta madde işaretli liste (bullet) görünümünü açar veya kapatır.
    /// </summary>
    public static void MaddeIsaretiDegistir(RichTextBox rtb)
    {
        ArgumentNullException.ThrowIfNull(rtb);
        rtb.BulletIndent = 18;
        rtb.SelectionBullet = !rtb.SelectionBullet;
        rtb.Focus();
    }

    /// <summary>
    /// Seçili metnin (veya seçim yoksa tüm metnin) biçimlendirmesini varsayılan görünüme sıfırlar.
    /// </summary>
    public static void BicimlendirmeyiTemizle(RichTextBox rtb, Font varsayilanFont)
    {
        ArgumentNullException.ThrowIfNull(rtb);

        int baslangic = rtb.SelectionStart;
        int uzunluk = rtb.SelectionLength;

        if (uzunluk == 0 && rtb.TextLength > 0)
        {
            rtb.SelectAll();
        }

        rtb.SelectionFont = varsayilanFont;
        rtb.SelectionColor = Color.FromArgb(30, 41, 59);
        rtb.SelectionBackColor = rtb.BackColor;
        rtb.SelectionBullet = false;

        if (uzunluk == 0)
        {
            rtb.Select(Math.Min(baslangic, rtb.TextLength), 0);
        }

        rtb.Focus();
    }

    /// <summary>
    /// Metin içerisindeki kelime sayısını hesaplar.
    /// </summary>
    public static int KelimeSayisiHesapla(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return 0;
        }

        return metin.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}
