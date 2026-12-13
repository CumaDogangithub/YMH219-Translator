# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

**Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında geliştirilmiş; harici bir çeviri web servisine (API) asenkron olarak bağlanarak metin çevirisi yapan C# Windows Forms uygulamasıdır.

## API Tercihi
Bu projede ücretsiz ve API anahtarı (API Key) gerektirmeyen **MyMemory Translation API** tercih edilmiştir. Harici bir gizli anahtar yapılandırmasına gerek kalmadan doğrudan HTTP GET istekleri ile çeviri yapılmaktadır.

## Kullanılan Teknolojiler ve NuGet Paketleri
* **Dil ve Platform:** C# / .NET Windows Forms (WinForms)
* **IDE:** Visual Studio
* **Ağ İletişimi:** `System.Net.Http.HttpClient`
* **Asenkron Programlama:** `async` / `await` (`Task<string>`)
* **JSON Çözümleme:** `System.Text.Json` (`JsonSerializer`, `[JsonPropertyName]`)
* **NuGet Paketleri:** Harici bir üçüncü parti NuGet paketi kullanılmamıştır; .NET SDK ile gelen yerleşik kütüphaneler kullanılmıştır.

## Uygulamanın Temel Özellikleri
* **Çoklu Dil Desteği:** Türkçe, İngilizce, Almanca, Fransızca, İspanyolca ve İtalyanca dilleri arasında kaynak ve hedef dil seçimi.
* **Asenkron ve Donmayan Arayüz:** API isteği sürerken kullanıcı arayüzü kilitlenmez; durum etiketi (`lblDurum`) üzerinden kullanıcıya anlık geri bildirim verilir.
* **Katmanlı OOP Mimarisi:** Ağ istekleri ve JSON çözümleme işlemleri arayüz katmanından (`Form1`) ayrıştırılarak `CeviriServisi` sınıfı içinde kapsüllenmiştir.
* **Kapsamlı Hata Yönetimi:** Boş metin girişi, kaynak ve hedef dilin aynı seçilmesi, internet bağlantısının kopması (`HttpRequestException`) veya sunucu zaman aşımı (`TaskCanceledException`) durumlarında uygulama çökmeden anlaşılır uyarı mesajları gösterir.

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:

    git clone https://github.com/KULLANICI_ADIN/YMH219-Translator.git

2. İndirilen klasör içerisindeki `YMH219-Translator.sln` dosyasını **Visual Studio** ile açın.
3. Aktif bir internet bağlantınız olduğundan emin olun.
4. `F5` tuşuna basarak (veya üst menüden **Start** butonuna tıklayarak) projeyi derleyip çalıştırın.

## Ekran Görüntüleri

### 1. Başarılı Çeviri Ekranı
![Başarılı Çeviri Ekranı](screenshots/ceviri-ekrani.png)

### 2. Çevrimdışı Durum / Ağ Hatası Yönetimi
![Çevrimdışı Hata Mesajı](screenshots/boskutu-hata.png)

## Bilinen Sınırlamalar ve Geliştirme Notları
* Uygulama canlı API çağrısı yaptığı için çalışması sırasında aktif internet bağlantısı gerektirir.
* Kullanılan MyMemory API'si makine çevirisine ek olarak topluluk tabanlı çeviri belleği (Translation Memory) kullandığından, tek kelimelik sorgularda zaman zaman kullanıcıların eklediği hatalı veya bağlam dışı eşleşmeler dönebilmektedir; tam cümlelerde makine çevirisi devreye girerek tutarlı sonuç üretir.
* MyMemory ücretsiz kullanım kapsamında günlük belirli bir karakter ve istek kotası uygulamaktadır.

## Öğrenci Bilgileri
* **Ad Soyad:** Cuma Doğan
* **Öğrenci Numarası:** 250542003