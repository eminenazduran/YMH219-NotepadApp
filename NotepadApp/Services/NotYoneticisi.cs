using System.Globalization;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Not nesnelerini List&lt;Not&gt; koleksiyonu üzerinde yöneten, ekleme/düzenleme/silme,
/// arama, kategori filtreleme ve otomatik kaydetme işlemlerini koordine eden iş katmanı sınıfı.
/// </summary>
public class NotYoneticisi
{
    private static readonly CultureInfo TrKultur = new("tr-TR");

    public static readonly IReadOnlyList<string> VarsayilanKategoriler = new[]
    {
        "Genel",
        "Ders Notları",
        "İş / Proje",
        "Kişisel",
        "Yapılacaklar",
        "Fikirler"
    };

    private readonly List<Not> _notlar = new();
    private readonly DosyaServisi _dosyaServisi;

    /// <summary>
    /// Her ekleme, güncelleme ve silme işleminden sonra otomatik kaydetme yapılıp yapılmayacağını belirler.
    /// </summary>
    public bool OtomatikKaydetAktif { get; set; } = true;

    /// <summary>
    /// Koleksiyondaki toplam not sayısı.
    /// </summary>
    public int ToplamNotSayisi => _notlar.Count;

    /// <summary>
    /// Kullanılan aktif JSON kayıt dosyası yolu.
    /// </summary>
    public string KayitDosyaYolu => _dosyaServisi.VarsayilanDosyaYolu;

    public NotYoneticisi(DosyaServisi? dosyaServisi = null)
    {
        _dosyaServisi = dosyaServisi ?? new DosyaServisi();
    }

    /// <summary>
    /// Uygulama açılışında notları varsayılan JSON dosyasından geri yükler.
    /// </summary>
    public YuklemeSonucu BaslangictaYukle()
    {
        YuklemeSonucu sonuc = _dosyaServisi.NotlariYukle(eksikDosyadaUyariVer: false);
        _notlar.Clear();
        _notlar.AddRange(sonuc.Notlar);
        return sonuc;
    }

    /// <summary>
    /// Belirtilen (veya varsayılan) JSON dosyasından notları yeniden yükler; dosya yoksa uyarı üretir.
    /// </summary>
    public YuklemeSonucu DosyadanYenidenYukle(string? ozelDosyaYolu = null)
    {
        YuklemeSonucu sonuc = _dosyaServisi.NotlariYukle(ozelDosyaYolu, eksikDosyadaUyariVer: true);
        if (sonuc.Basarili || !sonuc.DosyaBulunamadiMi)
        {
            _notlar.Clear();
            _notlar.AddRange(sonuc.Notlar);
        }
        return sonuc;
    }

    /// <summary>
    /// Tüm notları JSON dosyasına serileştirerek kaydeder.
    /// </summary>
    public void Kaydet(string? ozelDosyaYolu = null)
    {
        _dosyaServisi.NotlariKaydet(_notlar, ozelDosyaYolu);
    }

    /// <summary>
    /// Yeni bir not oluşturup koleksiyona ekler.
    /// </summary>
    public Not NotEkle(
        string baslik,
        string icerik,
        string kategori = "Genel",
        IEnumerable<string>? etiketler = null,
        string zenginIcerikRtf = "",
        bool sabitlendiMi = false)
    {
        var yeniNot = new Not(baslik, icerik, kategori, etiketler, zenginIcerikRtf, sabitlendiMi);
        _notlar.Add(yeniNot);
        OtomatikKaydetGerekirse();
        return yeniNot;
    }

    /// <summary>
    /// Dışarıdan (ör. .txt dosyasından) oluşturulan bir Not nesnesini koleksiyona ekler.
    /// </summary>
    public Not HazirNotEkle(Not yeniNot)
    {
        ArgumentNullException.ThrowIfNull(yeniNot);
        _notlar.Add(yeniNot);
        OtomatikKaydetGerekirse();
        return yeniNot;
    }

    /// <summary>
    /// Kimliği verilen notu günceller.
    /// </summary>
    public bool NotGuncelle(
        Guid id,
        string yeniBaslik,
        string yeniIcerik,
        string yeniKategori,
        IEnumerable<string>? yeniEtiketler = null,
        string yeniZenginIcerikRtf = "",
        bool? sabitlendiMi = null)
    {
        Not? mevcutNot = IdIleGetir(id);
        if (mevcutNot == null)
        {
            return false;
        }

        mevcutNot.Guncelle(yeniBaslik, yeniIcerik, yeniKategori, yeniEtiketler, yeniZenginIcerikRtf, sabitlendiMi);
        OtomatikKaydetGerekirse();
        return true;
    }

    /// <summary>
    /// Kimliği verilen notu koleksiyondan siler.
    /// </summary>
    public bool NotSil(Guid id)
    {
        Not? mevcutNot = IdIleGetir(id);
        if (mevcutNot == null)
        {
            return false;
        }

        bool silindi = _notlar.Remove(mevcutNot);
        if (silindi)
        {
            OtomatikKaydetGerekirse();
        }
        return silindi;
    }

    /// <summary>
    /// Kimliği verilen notun sabitleme (pin) durumunu tersine çevirir.
    /// </summary>
    public bool SabitlemeDurumuDegistir(Guid id)
    {
        Not? mevcutNot = IdIleGetir(id);
        if (mevcutNot == null)
        {
            return false;
        }

        mevcutNot.SabitlendiMi = !mevcutNot.SabitlendiMi;
        mevcutNot.DuzenlemeTarihi = DateTime.Now;
        OtomatikKaydetGerekirse();
        return true;
    }

    /// <summary>
    /// Kimlik (Guid) değerine göre notu bulur.
    /// </summary>
    public Not? IdIleGetir(Guid id)
    {
        return _notlar.FirstOrDefault(n => n.Id == id);
    }

    /// <summary>
    /// Arama metni ve kategori seçimine göre filtrelenmiş, sabitlenme ve son düzenleme
    /// tarihine göre sıralanmış not listesini döndürür.
    /// </summary>
    public List<Not> FiltrelenmisNotlariGetir(string? aramaMetni = null, string? kategoriFiltresi = null)
    {
        IEnumerable<Not> sorgu = _notlar;

        if (!string.IsNullOrWhiteSpace(kategoriFiltresi) &&
            !string.Equals(kategoriFiltresi, "Tüm Kategoriler", StringComparison.OrdinalIgnoreCase))
        {
            sorgu = sorgu.Where(n =>
                string.Equals(n.Kategori, kategoriFiltresi.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            sorgu = sorgu.Where(n => n.AramaEslesiyorMu(aramaMetni));
        }

        return sorgu
            .OrderByDescending(n => n.SabitlendiMi)
            .ThenByDescending(n => n.DuzenlemeTarihi)
            .ToList();
    }

    /// <summary>
    /// Varsayılan kategoriler ile notlarda kullanılan özel kategorilerin birleşimini döndürür.
    /// </summary>
    public List<string> TumKategorileriGetir()
    {
        var kategoriler = new List<string>(VarsayilanKategoriler);

        var karsilastirici = StringComparer.Create(TrKultur, ignoreCase: true);

        foreach (string kategori in _notlar.Select(n => n.Kategori))
        {
            if (!string.IsNullOrWhiteSpace(kategori) &&
                !kategoriler.Any(k => karsilastirici.Equals(k, kategori)))
            {
                kategoriler.Add(kategori);
            }
        }

        return kategoriler;
    }

    /// <summary>
    /// Seçili notu düz metin (.txt) olarak dışa aktarır.
    /// </summary>
    public void NotuTxtDisaAktar(Not not, string hedefDosyaYolu)
    {
        _dosyaServisi.NotuTxtOlarakDisaAktar(not, hedefDosyaYolu);
    }

    /// <summary>
    /// Bir .txt dosyasını okuyup yeni not olarak ekler.
    /// </summary>
    public Not TxtDosyasindanIceriAktar(string kaynakDosyaYolu)
    {
        Not okunanNot = _dosyaServisi.TxtDosyasindanNotOku(kaynakDosyaYolu);
        return HazirNotEkle(okunanNot);
    }

    /// <summary>
    /// Uygulamayı hızlıca test etmek veya tanıtmak için örnek notlar ekler.
    /// </summary>
    public void OrnekNotlariEkle()
    {
        NotEkle(
            baslik: "YMH 219 - Nesne Tabanlı Programlama Ders Özeti",
            icerik: "Bu haftaki laboratuvar dersinde dosya işlemleri ve serileştirme konuları işlendi:\n" +
                    "• System.IO isim alanı ile File, StreamReader ve StreamWriter kullanımı\n" +
                    "• System.Text.Json ile List<Not> koleksiyonunun JSON formatına dönüştürülmesi\n" +
                    "• Try-Catch blokları ile eksik ve bozuk dosya senaryolarının güvenli yönetimi\n" +
                    "• Kapsülleme (encapsulation) ve katmanlı sınıf tasarımı",
            kategori: "Ders Notları",
            etiketler: new[] { "ymh219", "ntp", "json", "file-io" },
            sabitlendiMi: true);

        NotEkle(
            baslik: "Proje Teslim Kontrol Listesi",
            icerik: "Teslim öncesi kontrol edilecek maddeler:\n" +
                    "1. Tüm CRUD (Ekle, Listele, Düzenle, Sil) işlevlerini doğrula.\n" +
                    "2. Uygulamayı kapatıp açarak JSON otomatik geri yüklemeyi test et.\n" +
                    "3. Bir notu .txt olarak dışa aktar ve içeriğini incele.\n" +
                    "4. README.md dosyasını ve ekran görüntülerini hazırla.",
            kategori: "Yapılacaklar",
            etiketler: new[] { "ödev", "teslim", "github" },
            sabitlendiMi: false);

        NotEkle(
            baslik: "Haftalık Kitap ve Makale Okuma Fikirleri",
            icerik: "Yazılım mimarisi ve temiz kod pratikleri üzerine okunacak başlıklar:\n" +
                    "- SOLID Prensipleri ve Tek Sorumluluk İlkesi (SRP)\n" +
                    "- C# Koleksiyon Yapıları ve LINQ Sorguları\n" +
                    "- Masaüstü Uygulamalarında Kullanıcı Deneyimi İpuçları",
            kategori: "Fikirler",
            etiketler: new[] { "kitap", "clean-code", "csharp" },
            sabitlendiMi: false);
    }

    private void OtomatikKaydetGerekirse()
    {
        if (OtomatikKaydetAktif)
        {
            Kaydet();
        }
    }
}
