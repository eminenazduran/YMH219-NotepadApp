using System.Globalization;
using System.Text;

namespace NotepadApp.Models;

/// <summary>
/// Uygulamadaki her bir notu temsil eden veri modeli sınıfı.
/// Kapsülleme (encapsulation) prensibine uygun olarak not bilgilerini ve
/// not üzerindeki temel davranışları barındırır.
/// </summary>
public class Not
{
    private static readonly CultureInfo TrKultur = new("tr-TR");

    private string _baslik = string.Empty;
    private string _icerik = string.Empty;
    private string _kategori = "Genel";

    /// <summary>
    /// Notun benzersiz kimlik numarası.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Notun başlığı. Boş bırakılamaz, başındaki ve sonundaki boşluklar temizlenir.
    /// </summary>
    public string Baslik
    {
        get => _baslik;
        set => _baslik = string.IsNullOrWhiteSpace(value) ? "Başlıksız Not" : value.Trim();
    }

    /// <summary>
    /// Notun düz metin içeriği (arama ve .txt dışa aktarma işlemleri için kullanılır).
    /// </summary>
    public string Icerik
    {
        get => _icerik;
        set => _icerik = value ?? string.Empty;
    }

    /// <summary>
    /// RichTextBox biçimlendirme bilgilerini (kalın, italik, renk vb.) koruyan RTF metni.
    /// </summary>
    public string ZenginIcerikRtf { get; set; } = string.Empty;

    /// <summary>
    /// Notun ait olduğu kategori (örn: Genel, Ders Notları, İş, Kişisel).
    /// </summary>
    public string Kategori
    {
        get => _kategori;
        set => _kategori = string.IsNullOrWhiteSpace(value) ? "Genel" : value.Trim();
    }

    /// <summary>
    /// Nota eklenen anahtar kelime etiketleri.
    /// </summary>
    public List<string> Etiketler { get; set; } = new();

    /// <summary>
    /// Notun ilk oluşturulma tarihi ve saati.
    /// </summary>
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    /// <summary>
    /// Notun son düzenlenme tarihi ve saati.
    /// </summary>
    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    /// <summary>
    /// Notun listenin en üstüne sabitlenip sabitlenmediğini belirtir.
    /// </summary>
    public bool SabitlendiMi { get; set; }

    /// <summary>
    /// JSON serileştirme/geri yükleme (deserialization) için parametresiz kurucu metot.
    /// </summary>
    public Not()
    {
    }

    /// <summary>
    /// Yeni bir not nesnesi oluşturur.
    /// </summary>
    public Not(
        string baslik,
        string icerik,
        string kategori = "Genel",
        IEnumerable<string>? etiketler = null,
        string zenginIcerikRtf = "",
        bool sabitlendiMi = false)
    {
        if (string.IsNullOrWhiteSpace(baslik))
        {
            throw new ArgumentException("Not başlığı boş olamaz.", nameof(baslik));
        }

        Id = Guid.NewGuid();
        Baslik = baslik;
        Icerik = icerik;
        ZenginIcerikRtf = zenginIcerikRtf ?? string.Empty;
        Kategori = kategori;
        Etiketler = EtiketleriDuzenle(etiketler);
        SabitlendiMi = sabitlendiMi;

        DateTime simdi = DateTime.Now;
        OlusturmaTarihi = simdi;
        DuzenlemeTarihi = simdi;
    }

    /// <summary>
    /// Mevcut notun bilgilerini günceller ve son düzenleme tarihini yeniler.
    /// </summary>
    public void Guncelle(
        string yeniBaslik,
        string yeniIcerik,
        string yeniKategori,
        IEnumerable<string>? yeniEtiketler = null,
        string yeniZenginIcerikRtf = "",
        bool? sabitlendiMi = null)
    {
        if (string.IsNullOrWhiteSpace(yeniBaslik))
        {
            throw new ArgumentException("Not başlığı boş olamaz.", nameof(yeniBaslik));
        }

        Baslik = yeniBaslik;
        Icerik = yeniIcerik;
        Kategori = yeniKategori;
        Etiketler = EtiketleriDuzenle(yeniEtiketler);
        ZenginIcerikRtf = yeniZenginIcerikRtf ?? string.Empty;

        if (sabitlendiMi.HasValue)
        {
            SabitlendiMi = sabitlendiMi.Value;
        }

        DuzenlemeTarihi = DateTime.Now;
    }

    /// <summary>
    /// Verilen arama metninin başlık, içerik, kategori veya etiketlerde geçip geçmediğini kontrol eder.
    /// </summary>
    public bool AramaEslesiyorMu(string aramaMetni)
    {
        if (string.IsNullOrWhiteSpace(aramaMetni))
        {
            return true;
        }

        string aranan = aramaMetni.Trim().ToLower(TrKultur);

        bool baslikEslesme = Baslik.ToLower(TrKultur).Contains(aranan);
        bool icerikEslesme = Icerik.ToLower(TrKultur).Contains(aranan);
        bool kategoriEslesme = Kategori.ToLower(TrKultur).Contains(aranan);
        bool etiketEslesme = Etiketler.Any(e => e.ToLower(TrKultur).Contains(aranan));

        return baslikEslesme || icerikEslesme || kategoriEslesme || etiketEslesme;
    }

    /// <summary>
    /// Virgülle ayrılmış etiket metnini temizlenmiş etiket listesine dönüştürür.
    /// </summary>
    public static List<string> MetindenEtiketleriAyristir(string? etiketMetni)
    {
        if (string.IsNullOrWhiteSpace(etiketMetni))
        {
            return new List<string>();
        }

        string[] parcalar = etiketMetni.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
        return EtiketleriDuzenle(parcalar);
    }

    /// <summary>
    /// Etiketleri virgülle ayrılmış tek satır metin olarak döndürür.
    /// </summary>
    public string EtiketleriMetinOlarakGetir()
    {
        return Etiketler.Count == 0 ? string.Empty : string.Join(", ", Etiketler);
    }

    /// <summary>
    /// Notu düz metin (.txt) dosyası olarak dışa aktarmak için biçimlendirilmiş metin üretir.
    /// </summary>
    public string DisaAktarimMetniOlustur()
    {
        var sb = new StringBuilder();
        sb.AppendLine("============================================================");
        sb.AppendLine($"BAŞLIK           : {Baslik}");
        sb.AppendLine($"KATEGORİ         : {Kategori}");
        if (Etiketler.Count > 0)
        {
            sb.AppendLine($"ETİKETLER        : {EtiketleriMetinOlarakGetir()}");
        }
        sb.AppendLine($"OLUŞTURMA TARİHİ : {OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine($"SON DÜZENLEME    : {DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}");
        sb.AppendLine("============================================================");
        sb.AppendLine();
        sb.AppendLine(Icerik);
        return sb.ToString();
    }

    private static List<string> EtiketleriDuzenle(IEnumerable<string>? hamEtiketler)
    {
        if (hamEtiketler == null)
        {
            return new List<string>();
        }

        return hamEtiketler
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .Select(e => e.Trim().TrimStart('#'))
            .Where(e => e.Length > 0)
            .Distinct(StringComparer.Create(TrKultur, ignoreCase: true))
            .ToList();
    }

    public override string ToString()
    {
        string sabitlemeIkonu = SabitlendiMi ? "[Sabit] " : string.Empty;
        return $"{sabitlemeIkonu}{Baslik} [{Kategori}] - {DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
    }
}
