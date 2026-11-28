using System.Drawing.Drawing2D;
using NotepadApp.Models;

namespace NotepadApp.Helpers;

/// <summary>
/// ListBox içerisindeki Not nesnelerini başlık, kategori etiketi, sabitlenme durumu,
/// içerik özeti ve tarih bilgisiyle okunaklı kartlar halinde çizen yardımcı sınıf.
/// </summary>
public static class NotListesiCizici
{
    private static readonly Color SeciliArkaPlan = Color.FromArgb(239, 246, 255);
    private static readonly Color NormalArkaPlan = Color.White;
    private static readonly Color SeciliVurguCizgisi = Color.FromArgb(37, 99, 235);
    private static readonly Color AyiriciCizgiRengi = Color.FromArgb(226, 232, 240);
    private static readonly Color BaslikRengi = Color.FromArgb(15, 23, 42);
    private static readonly Color OzetRengi = Color.FromArgb(100, 116, 139);
    private static readonly Color TarihRengi = Color.FromArgb(148, 163, 184);
    private static readonly Color SabitYildizRengi = Color.FromArgb(217, 119, 6);

    public static void ListeOgesiCiz(ListBox listeKutusu, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= listeKutusu.Items.Count)
        {
            return;
        }

        if (listeKutusu.Items[e.Index] is not Not not)
        {
            e.DrawBackground();
            return;
        }

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        bool seciliMi = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Rectangle alan = e.Bounds;

        // Arka plan dolgusu
        using (var arkaPlanFircasi = new SolidBrush(seciliMi ? SeciliArkaPlan : NormalArkaPlan))
        {
            g.FillRectangle(arkaPlanFircasi, alan);
        }

        // Seçili öğe sol vurgu çubuğu
        if (seciliMi)
        {
            using var vurguFircasi = new SolidBrush(SeciliVurguCizgisi);
            g.FillRectangle(vurguFircasi, new Rectangle(alan.X, alan.Y + 4, 4, alan.Height - 8));
        }

        // Alt ayırıcı çizgi
        using (var cizgiKalemi = new Pen(AyiriciCizgiRengi, 1f))
        {
            g.DrawLine(cizgiKalemi, alan.X + 10, alan.Bottom - 1, alan.Right - 10, alan.Bottom - 1);
        }

        int solBosluk = alan.X + 14;
        int sagSinir = alan.Right - 12;

        // Tarih metni (sağ üst)
        string tarihMetni = not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
        using var tarihFontu = new Font("Segoe UI", 8f, FontStyle.Regular);
        Size tarihBoyutu = TextRenderer.MeasureText(g, tarihMetni, tarihFontu);
        var tarihAlani = new Rectangle(sagSinir - tarihBoyutu.Width, alan.Y + 8, tarihBoyutu.Width, 18);
        TextRenderer.DrawText(g, tarihMetni, tarihFontu, tarihAlani, TarihRengi, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

        // Sabitlenme ikonu ve Başlık (sol üst)
        int baslikBaslangicX = solBosluk;
        if (not.SabitlendiMi)
        {
            using var sabitFont = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold);
            string sabitMetin = "★ ";
            Size sabitBoyut = TextRenderer.MeasureText(g, sabitMetin, sabitFont, Size.Empty, TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, sabitMetin, sabitFont, new Point(baslikBaslangicX, alan.Y + 8), SabitYildizRengi, TextFormatFlags.NoPadding);
            baslikBaslangicX += sabitBoyut.Width + 2;
        }

        int baslikGenislik = Math.Max(40, tarihAlani.Left - baslikBaslangicX - 8);
        var baslikAlani = new Rectangle(baslikBaslangicX, alan.Y + 7, baslikGenislik, 21);
        using var baslikFontu = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
        TextRenderer.DrawText(
            g,
            not.Baslik,
            baslikFontu,
            baslikAlani,
            seciliMi ? SeciliVurguCizgisi : BaslikRengi,
            TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

        // Kategori rozeti (sol alt satır başı)
        (Color rozetArka, Color rozetYazi) = KategoriRenkleriGetir(not.Kategori);
        using var rozetFontu = new Font("Segoe UI Semibold", 7.5f, FontStyle.Bold);
        Size kategoriMetinBoyut = TextRenderer.MeasureText(g, not.Kategori, rozetFontu, Size.Empty, TextFormatFlags.NoPadding);
        int rozetGenislik = kategoriMetinBoyut.Width + 12;
        var rozetAlani = new Rectangle(solBosluk, alan.Y + 34, rozetGenislik, 19);

        using (var rozetYolu = YuvarlatilmisDikdortgenOlustur(rozetAlani, 5))
        using (var rozetFircasi = new SolidBrush(rozetArka))
        {
            g.FillPath(rozetFircasi, rozetYolu);
        }

        TextRenderer.DrawText(
            g,
            not.Kategori,
            rozetFontu,
            rozetAlani,
            rozetYazi,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

        // İçerik tek satır özeti (kategori rozetinin sağında)
        string tekSatirIcerik = TekSatirOzetOlustur(not.Icerik);
        int ozetX = rozetAlani.Right + 8;
        int ozetGenislik = Math.Max(20, sagSinir - ozetX);
        var ozetAlani = new Rectangle(ozetX, alan.Y + 34, ozetGenislik, 19);
        using var ozetFontu = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        TextRenderer.DrawText(
            g,
            tekSatirIcerik,
            ozetFontu,
            ozetAlani,
            OzetRengi,
            TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }

    private static string TekSatirOzetOlustur(string icerik)
    {
        if (string.IsNullOrWhiteSpace(icerik))
        {
            return "(İçerik yok)";
        }

        string temiz = icerik
            .Replace("\r\n", " ")
            .Replace('\n', ' ')
            .Replace('\r', ' ')
            .Trim();

        return temiz.Length > 80 ? temiz[..80] + "..." : temiz;
    }

    private static (Color ArkaPlan, Color Yazi) KategoriRenkleriGetir(string kategori)
    {
        return kategori.Trim().ToLowerInvariant() switch
        {
            "ders notları" => (Color.FromArgb(219, 234, 254), Color.FromArgb(29, 78, 216)),
            "iş / proje" => (Color.FromArgb(224, 231, 255), Color.FromArgb(67, 56, 202)),
            "kişisel" => (Color.FromArgb(252, 231, 243), Color.FromArgb(190, 24, 93)),
            "yapılacaklar" => (Color.FromArgb(209, 250, 229), Color.FromArgb(4, 120, 87)),
            "fikirler" => (Color.FromArgb(254, 243, 199), Color.FromArgb(180, 83, 9)),
            _ => (Color.FromArgb(241, 245, 249), Color.FromArgb(71, 85, 105))
        };
    }

    private static GraphicsPath YuvarlatilmisDikdortgenOlustur(Rectangle dikdortgen, int yaricap)
    {
        var yol = new GraphicsPath();
        int cap = yaricap * 2;
        yol.AddArc(dikdortgen.X, dikdortgen.Y, cap, cap, 180, 90);
        yol.AddArc(dikdortgen.Right - cap, dikdortgen.Y, cap, cap, 270, 90);
        yol.AddArc(dikdortgen.Right - cap, dikdortgen.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(dikdortgen.X, dikdortgen.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
