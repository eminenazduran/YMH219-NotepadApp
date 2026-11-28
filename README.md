# YMH219 - Not Defteri Uygulaması (Dosya İşlemleri & JSON Serileştirme)

Nesne Tabanlı Programlama (**YMH 219**) dersi kapsamında geliştirilmiş, notları bilgisayarda kalıcı olarak saklayan masaüstü **Not Defteri** uygulamasıdır. Uygulama, nesne tabanlı tasarım ilkelerine uygun olarak geliştirilmiş olup; verilerin dosyaya yazılıp okunması (**File I/O**) ve nesne koleksiyonlarının **JSON serileştirme (Serialization)** yöntemiyle kalıcı hâle getirilmesini odak noktasına alır. Uygulama kapatılıp yeniden açılsa dahi tüm notlar, biçimlendirmeler, kategoriler ve tarih bilgileri korunur.

---

## Öğrenci Bilgileri

| Bilgi | Değer |
| :--- | :--- |
| **Adı Soyadı** | Emine Naz Duran |
| **Öğrenci Numarası** | *[Öğrenci Numaranızı Buraya Yazınız]* |
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **Depo Adı** | `YMH219-NotepadApp` |

---

## Kullanılan Teknolojiler ve Kütüphaneler

Projede harici bir üçüncü parti NuGet paketi kullanılmamış; tamamı .NET standart sınıf kütüphaneleri ile geliştirilmiştir:

- **Dil ve Platform:** C# 13 · .NET (`net10.0-windows`)
- **Kullanıcı Arayüzü:** Windows Forms (WinForms) — `ListBox`, `RichTextBox`, `TextBox`, `ComboBox`, `MenuStrip`, `StatusStrip`, `TableLayoutPanel`
- **Serileştirme (Serialization):** `System.Text.Json` (`JsonSerializer`, Türkçe karakter uyumlu `UnicodeRanges.All` kodlayıcısı)
- **Dosya İşlemleri (File I/O):** `System.IO` (`File`, `Directory`, `Path`, `StreamReader`, `StreamWriter`)
- **Koleksiyon ve Sorgulama:** `System.Collections.Generic.List<Not>` ve `System.Linq`
- **Geliştirme Ortamı:** Visual Studio / .NET SDK CLI

---

## Uygulamanın Temel Özellikleri

### 1. Asgari Gereksinimler
- **Not Yönetimi (CRUD):** Başlık ve içerikten oluşan yeni not ekleme, mevcut notları özel kart görünümünde listeleme, seçili notu düzenleme ve onay kontrolüyle silme.
- **Kalıcı JSON Serileştirme ve Otomatik Geri Yükleme:** Notlar `List<Not>` koleksiyonu üzerinden `notlar.json` dosyasına serileştirilerek kaydedilir ve uygulama açıldığında otomatik olarak geri yüklenir.
- **Düz Metin (`.txt`) Olarak Dışa Aktarma:** Seçili not; başlığı, kategorisi, etiketleri, oluşturulma/düzenlenme tarihleri ve düz metin içeriğiyle birlikte `StreamWriter` kullanılarak `.txt` dosyası olarak dışa aktarılabilir (ayrıca `.txt` dosyasından içe aktarma desteği de mevcuttur).
- **Kapsamlı Hata Yönetimi:**
  - Kayıt dosyası (`notlar.json`) bulunamadığında uygulama çökmeden temiz bir liste ile başlar; manuel yüklemelerde kullanıcıya bilgilendirici uyarı gösterir.
  - Bozuk veya geçersiz biçimli JSON dosyası algılandığında veri kaybını önlemek adına bozuk dosya otomatik olarak zaman damgalı `.bak` uzantısıyla yedeklenir ve kullanıcı uyarılarak temiz bir liste başlatılır.
  - Yazma işlemleri önce geçici (`.tmp`) dosyaya yapılıp ardından hedef dosyaya taşındığı için yarım kalan yazma işlemlerinde veri bozulması önlenir.
- **Tarih Takibi:** Her notun ilk **oluşturulma tarihi** (`OlusturmaTarihi`) ve **son düzenlenme tarihi** (`DuzenlemeTarihi`) ayrı ayrı tutulur ve arayüzde gösterilir.

### 2. İsteğe Bağlı Geliştirmeler (Tamamı Eklendi)
- **Başlığa, İçeriğe ve Etikete Göre Anlık Arama / Filtreleme:** Sol paneldeki arama kutusu ile Türkçe karakter duyarlı (`tr-TR`) anlık arama yapılabilir.
- **Kategori ve Etiket Desteği:** Notlara kategori (`Genel`, `Ders Notları`, `İş / Proje`, `Kişisel`, `Yapılacaklar`, `Fikirler` veya özel kategori) ve virgülle ayrılmış çoklu etiket atanabilir; kategoriye göre filtreleme yapılabilir.
- **Her İşlemden Sonra Otomatik Kaydetme:** Not ekleme, güncelleme, sabitleme ve silme işlemlerinin ardından veriler otomatik olarak JSON dosyasına kaydedilir (menüden açılıp kapatılabilir).
- **Zengin Metin (`RichTextBox`) Biçimlendirme:** Kalın (`Ctrl+B`), İtalik (`Ctrl+I`), Altı Çizili (`Ctrl+U`), yazı tipi/boyutu seçimi, yazı rengi, arka plan vurgulama ve madde işaretli liste desteği bulunur; zengin metin biçimlendirmeleri RTF olarak JSON içinde korunur.
- **Not Sabitleme:** Önemli notlar `★ Listede Üste Sabitle` seçeneğiyle listenin en üstüne sabitlenebilir.

---

## Proje Mimari Yapısı

```text
YMH219-NotepadApp/
├── NotepadApp/
│   ├── Forms/
│   │   ├── MainForm.cs               # Form olayları, kullanıcı etkileşimi ve akış kontrolü
│   │   └── MainForm.Designer.cs      # Windows Forms arayüz bileşen tanımları
│   ├── Helpers/
│   │   ├── NotListesiCizici.cs       # ListBox için özel kart görünümü çizici sınıfı
│   │   └── ZenginMetinYardimcisi.cs  # RichTextBox biçimlendirme yardımcı metotları
│   ├── Models/
│   │   └── Not.cs                    # Kapsüllenmiş Not veri modeli sınıfı
│   ├── Services/
│   │   ├── DosyaServisi.cs           # File, StreamReader/Writer, JSON ve .txt işlemleri
│   │   └── NotYoneticisi.cs          # List<Not> koleksiyon, CRUD ve filtreleme yönetimi
│   ├── NotepadApp.csproj             # Proje yapılandırma dosyası
│   └── Program.cs                    # Uygulama giriş noktası
├── screenshots/                      # Uygulama ekran görüntüleri
├── .gitignore                        # Derleme çıktıları (bin/, obj/, .vs/) dışlama kuralları
├── README.md                         # Proje dokümantasyonu
└── YMH219-NotepadApp.sln             # Visual Studio çözüm (Solution) dosyası
```

---

## Kurulum ve Çalıştırma Adımları

### Seçenek 1: Visual Studio ile Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/<kullanici-adi>/YMH219-NotepadApp.git
   ```
2. Klasör içerisindeki **`YMH219-NotepadApp.sln`** çözüm dosyasını **Visual Studio** ile açın.
3. Üst araç çubuğundan **Başlat (Start)** butonuna tıklayın veya **`F5`** tuşuna basın.

### Seçenek 2: Komut Satırı (.NET CLI) ile Çalıştırma
1. Proje ana dizininde bir terminal / PowerShell penceresi açın.
2. Projeyi derleyip çalıştırmak için aşağıdaki komutları uygulayın:
   ```bash
   dotnet build YMH219-NotepadApp.sln
   dotnet run --project NotepadApp/NotepadApp.csproj
   ```

---

## Ekran Görüntüleri

### 1. Ana Ekran ve Zengin Metin Düzenleyici
![Ana Ekran ve Zengin Metin Düzenleyici](screenshots/01-ana-ekran.png)

### 2. Başlık, İçerik ve Kategoriye Göre Arama / Filtreleme
![Arama ve Filtreleme](screenshots/02-arama-ve-filtreleme.png)

### 3. Yeni Not Ekleme Akışı
![Yeni Not Ekleme](screenshots/03-yeni-not-ekleme.png)

---

## Bilinen Sınırlamalar ve Geliştirme Notları

- **İşletim Sistemi Bağımlılığı:** Uygulama **Windows Forms** altyapısı üzerine inşa edildiği için yalnızca Windows işletim sistemlerinde çalışmaktadır.
- **Veri Saklama Konumu:** Varsayılan olarak tüm notlar uygulamanın çalıştığı dizindeki (`AppDomain.CurrentDomain.BaseDirectory`) `notlar.json` dosyasında saklanır. Menü üzerinden (`Dosya -> Kayıt Dosyası Konumunu Aç`) bu klasöre doğrudan erişilebilir veya farklı bir konuma JSON yedeği alınabilir.
- **Düz Metin (`.txt`) Dışa Aktarma:** `.txt` formatı yapısı gereği yazı rengi veya kalınlık gibi RTF biçimlendirmelerini barındırmaz; dışa aktarılan `.txt` dosyalarında notun başlığı, kategorisi, etiketleri, tarih bilgileri ve düz metin içeriği düzenli bir şablonla yer alır. Zengin metin biçimlendirmeleri ise uygulamanın kendi `notlar.json` kayıt dosyasında eksiksiz korunur.
- **Gelecek Geliştirme Fikirleri:** İlerleyen sürümlerde karanlık tema (Dark Mode) desteği, PDF formatında dışa aktarma ve notlar için hatırlatıcı bildirim özelliği eklenebilir.
