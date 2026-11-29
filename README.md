# YMH219 - Not Defteri Uygulaması (NotepadApp)

Fırat Üniversitesi Yazılım Mühendisliği Bölümü **Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında geliştirilmiş; dosya işlemleri (`System.IO`) ve JSON serileştirme (`System.Text.Json`) kullanarak notları bilgisayarda kalıcı olarak saklayan Windows Forms masaüstü uygulamasıdır.

-----------------------------------------------------

## Kullanılan Teknolojiler ve Kütüphaneler
* ***Programlama Dili:** C#
* **Arayüz Çatısı:** .NET Windows Forms
* **Dosya İşlemleri:** `System.IO` (`File`, `StreamWriter`, `Path`)
* **Serileştirme:** `System.Text.Json` (`JsonSerializer`)
* **Geliştirme Ortamı:** Visual Studio

-----------------------------------------------------

## Uygulamanın Temel Özellikleri
* **Not Yönetimi (CRUD):** Başlık ve içerikten oluşan yeni not ekleme, mevcut notları listeleme, düzenleme ve silme.
* **Kalıcı Veri Saklama (JSON Serialization):** Notlar `List<Not>` koleksiyonu üzerinden otomatik olarak `notlar.json` dosyasına serileştirilir ve uygulama her açıldığında geri yüklenir.
* **Zaman Damgası:** Her not için oluşturma (`OlusturmaTarihi`) ve son güncelleme (`DuzenlemeTarihi`) tarihleri otomatik tutulur.
* **Anlık Arama ve Filtreleme:** Başlık veya içerik metnine göre kayıtlı notlar arasında gerçek zamanlı filtreleme.
* **Düz Metin (.txt) Dışa Aktarma:** Seçili notun başlık, tarih ve içerik bilgilerini `SaveFileDialog` aracılığıyla `.txt` formatında dışa aktarma.
* **Hata Yönetimi ve Geri Bildirim:** Eksik/bozuk JSON dosyası durumlarına karşı `try-catch` blokları ile güvenli başlatma ve alt durum çubuğu üzerinden kullanıcı bilgilendirmesi.

-----------------------------------------------------

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/YusufHexx/YMH219-NotepadApp.git](https://github.com/YusufHexx/YMH219-NotepadApp.git)
2. Proje klasöründeki NotePad.slnx dosyasını Visual Studio ile açın.
3. Gerekli NuGet paketlerinin (varsa System.Text.Json) otomatik yüklenmesini bekleyin veya Build -> Build Solution ile projeyi derleyin.
4. F5 tuşuna basarak veya Start butonuna tıklayarak uygulamayı çalıştırın.

-----------------------------------------------------
## Ekran Görüntüleri
1. Ana Ekran ve Not Yönetimi
![Ana Ekran](screenshots/ana-gorunum.png)

2. Arama ve Filtreleme
![Arama Özelliği](screenshots/arama-filtreleme.png)

3. Düz Metin (.txt) Olarak Dışa Aktarma
![Dışa Aktarma1](screenshots/disa-aktar1.png)
![Dışa Aktarma2](screenshots/disa-aktar2.png)

-----------------------------------------------------
## Bilinen Sınırlamalar ve Geliştirme Notları
Veriler yerel olarak uygulamanın çalıştığı dizindeki notlar.json dosyasında saklanmaktadır; bulut senkronizasyonu bulunmamaktadır.

İlerleyen sürümlerde RichTextBox üzerinden kalın/italik metin biçimlendirme araç çubuğu ve kategori/etiket sistemi eklenebilir.

-----------------------------------------------------
## Geliştirici Bilgileri

Ad Soyad: Yusuf Tilli

Öğrenci Numarası: 260541301

Ders: YMH 219 - Nesne Tabanlı Programlama

GitHub: @YusufHexx
