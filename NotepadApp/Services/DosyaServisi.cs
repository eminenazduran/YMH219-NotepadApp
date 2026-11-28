using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Dosyadan not yükleme işleminin sonucunu ve olası uyarı/hata mesajlarını taşır.
/// </summary>
public class YuklemeSonucu
{
    public List<Not> Notlar { get; init; } = new();
    public bool Basarili { get; init; } = true;
    public bool DosyaBulunamadiMi { get; init; }
    public string? UyariMesaji { get; init; }
}

/// <summary>
/// Notların JSON biçiminde serileştirilerek kaydedilmesi, geri yüklenmesi ve
/// düz metin (.txt) olarak dışa/içe aktarılması işlemlerini yürüten servis sınıfı.
/// System.IO (File, StreamReader, StreamWriter) ve System.Text.Json kullanır.
/// </summary>
public class DosyaServisi
{
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    /// <summary>
    /// Notların varsayılan olarak kaydedileceği JSON dosya yolu.
    /// </summary>
    public string VarsayilanDosyaYolu { get; }

    public DosyaServisi(string? ozelDosyaYolu = null)
    {
        VarsayilanDosyaYolu = string.IsNullOrWhiteSpace(ozelDosyaYolu)
            ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notlar.json")
            : ozelDosyaYolu;
    }

    /// <summary>
    /// Not koleksiyonunu JSON formatında serileştirerek dosyaya kaydeder.
    /// Yazma sırasında dosya bozulmasını önlemek için önce geçici dosyaya yazar.
    /// </summary>
    public void NotlariKaydet(List<Not> notlar, string? hedefDosyaYolu = null)
    {
        ArgumentNullException.ThrowIfNull(notlar);

        string dosyaYolu = string.IsNullOrWhiteSpace(hedefDosyaYolu)
            ? VarsayilanDosyaYolu
            : hedefDosyaYolu;

        string? klasorYolu = Path.GetDirectoryName(dosyaYolu);
        if (!string.IsNullOrWhiteSpace(klasorYolu) && !Directory.Exists(klasorYolu))
        {
            Directory.CreateDirectory(klasorYolu);
        }

        string geciciDosyaYolu = dosyaYolu + ".tmp";

        try
        {
            string jsonMetni = JsonSerializer.Serialize(notlar, JsonAyarlari);

            using (var writer = new StreamWriter(geciciDosyaYolu, append: false, Encoding.UTF8))
            {
                writer.Write(jsonMetni);
                writer.Flush();
            }

            File.Move(geciciDosyaYolu, dosyaYolu, overwrite: true);
        }
        catch (UnauthorizedAccessException ex)
        {
            TemizleGeciciDosya(geciciDosyaYolu);
            throw new IOException($"Dosyaya yazma izni reddedildi: '{dosyaYolu}'", ex);
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            TemizleGeciciDosya(geciciDosyaYolu);
            throw new IOException($"Notlar kaydedilirken bir dosya hatası oluştu: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// JSON dosyasındaki notları okuyup nesne listesine geri yükler (deserialization).
    /// Eksik veya bozuk dosya durumlarını yakalayarak güvenli şekilde yönetir.
    /// </summary>
    public YuklemeSonucu NotlariYukle(string? kaynakDosyaYolu = null, bool eksikDosyadaUyariVer = false)
    {
        string dosyaYolu = string.IsNullOrWhiteSpace(kaynakDosyaYolu)
            ? VarsayilanDosyaYolu
            : kaynakDosyaYolu;

        if (!File.Exists(dosyaYolu))
        {
            return new YuklemeSonucu
            {
                Notlar = new List<Not>(),
                Basarili = !eksikDosyadaUyariVer,
                DosyaBulunamadiMi = true,
                UyariMesaji = eksikDosyadaUyariVer
                    ? $"Belirtilen kayıt dosyası bulunamadı:\n{dosyaYolu}"
                    : null
            };
        }

        try
        {
            string jsonMetni;
            using (var reader = new StreamReader(dosyaYolu, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
            {
                jsonMetni = reader.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(jsonMetni))
            {
                return new YuklemeSonucu
                {
                    Notlar = new List<Not>(),
                    Basarili = true,
                    UyariMesaji = "Kayıt dosyası boş olduğu için yeni bir not listesi başlatıldı."
                };
            }

            List<Not>? yuklenenNotlar = JsonSerializer.Deserialize<List<Not>>(jsonMetni, JsonAyarlari);

            if (yuklenenNotlar == null)
            {
                return new YuklemeSonucu
                {
                    Notlar = new List<Not>(),
                    Basarili = false,
                    UyariMesaji = "Kayıt dosyasındaki veriler okunamadı. Boş liste ile devam ediliyor."
                };
            }

            return new YuklemeSonucu
            {
                Notlar = yuklenenNotlar,
                Basarili = true
            };
        }
        catch (JsonException)
        {
            string yedekYolu = BozukDosyayiYedekle(dosyaYolu);
            string yedekBilgisi = string.IsNullOrEmpty(yedekYolu)
                ? string.Empty
                : $"\n\nBozuk dosyanın yedeği şu konuma alındı:\n{yedekYolu}";

            return new YuklemeSonucu
            {
                Notlar = new List<Not>(),
                Basarili = false,
                UyariMesaji = "Not kayıt dosyası (JSON) bozuk veya geçersiz biçimde olduğu için okunamadı. " +
                              "Veri kaybını önlemek adına mevcut dosya yedeklendi ve temiz bir not listesi başlatıldı." +
                              yedekBilgisi
            };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new YuklemeSonucu
            {
                Notlar = new List<Not>(),
                Basarili = false,
                UyariMesaji = $"Not dosyası okunurken erişim hatası oluştu:\n{ex.Message}"
            };
        }
    }

    /// <summary>
    /// Seçili bir notu düz metin (.txt) dosyası olarak dışa aktarır.
    /// </summary>
    public void NotuTxtOlarakDisaAktar(Not not, string hedefTxtYolu)
    {
        ArgumentNullException.ThrowIfNull(not);

        if (string.IsNullOrWhiteSpace(hedefTxtYolu))
        {
            throw new ArgumentException("Dışa aktarma dosya yolu boş olamaz.", nameof(hedefTxtYolu));
        }

        string? klasor = Path.GetDirectoryName(hedefTxtYolu);
        if (!string.IsNullOrWhiteSpace(klasor) && !Directory.Exists(klasor))
        {
            Directory.CreateDirectory(klasor);
        }

        try
        {
            string metinIcerigi = not.DisaAktarimMetniOlustur();
            using var writer = new StreamWriter(hedefTxtYolu, append: false, Encoding.UTF8);
            writer.Write(metinIcerigi);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new IOException($"Not .txt olarak dışa aktarılırken hata oluştu: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Düz metin (.txt) dosyasını okuyarak yeni bir Not nesnesi oluşturur.
    /// </summary>
    public Not TxtDosyasindanNotOku(string kaynakTxtYolu)
    {
        if (string.IsNullOrWhiteSpace(kaynakTxtYolu) || !File.Exists(kaynakTxtYolu))
        {
            throw new FileNotFoundException("İçe aktarılacak metin dosyası bulunamadı.", kaynakTxtYolu);
        }

        try
        {
            using var reader = new StreamReader(kaynakTxtYolu, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            string icerik = reader.ReadToEnd();
            string dosyaAdiBaslik = Path.GetFileNameWithoutExtension(kaynakTxtYolu);

            if (string.IsNullOrWhiteSpace(dosyaAdiBaslik))
            {
                dosyaAdiBaslik = "İçe Aktarılan Not";
            }

            return new Not(dosyaAdiBaslik, icerik, "Genel", new[] { "içe-aktarılan" });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new IOException($"Metin dosyası okunurken hata oluştu: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Dosya adında geçersiz olabilecek karakterleri temizleyerek güvenli bir .txt dosya adı üretir.
    /// </summary>
    public static string GuvenliDosyaAdiOlustur(string baslik)
    {
        if (string.IsNullOrWhiteSpace(baslik))
        {
            return "Not.txt";
        }

        char[] gecersizKarakterler = Path.GetInvalidFileNameChars();
        var temizAd = new StringBuilder();

        foreach (char karakter in baslik.Trim())
        {
            temizAd.Append(gecersizKarakterler.Contains(karakter) ? '_' : karakter);
        }

        string sonuc = temizAd.ToString().Trim();
        return string.IsNullOrWhiteSpace(sonuc) ? "Not.txt" : $"{sonuc}.txt";
    }

    private static string BozukDosyayiYedekle(string dosyaYolu)
    {
        try
        {
            if (!File.Exists(dosyaYolu))
            {
                return string.Empty;
            }

            string zamanDamgasi = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string yedekYolu = $"{dosyaYolu}.{zamanDamgasi}.bak";
            File.Copy(dosyaYolu, yedekYolu, overwrite: true);
            return yedekYolu;
        }
        catch
        {
            return string.Empty;
        }
    }

    private static void TemizleGeciciDosya(string geciciDosyaYolu)
    {
        try
        {
            if (File.Exists(geciciDosyaYolu))
            {
                File.Delete(geciciDosyaYolu);
            }
        }
        catch
        {
            // Geçici dosya silinemezse ana hatayı gölgelememek için yutulur.
        }
    }
}
