# YMH219 - Speech-to-Text ve Text-to-Speech Uygulaması (Nexus Speech Studio)

## Proje Açıklaması
Bu proje, YMH 219 - Nesne Tabanlı Programlama dersi kapsamında geliştirilmiş, metin seslendirme (Text-to-Speech) ve konuşma tanıma (Speech-to-Text) işlemlerini çift yönlü gerçekleştiren bir C# Windows Forms uygulamasıdır.

## Kullanılan Teknolojiler ve Kavramlar
- Dil & Platform: C# / .NET Windows Forms
- Konuşma Kütüphanesi: System.Speech (SpeechSynthesizer, SpeechRecognitionEngine)
- Nesne Tabanlı Tasarım: Seslendirme ve tanıma işlemlerinin SpeechService sınıfı altında olay tabanlı (event-driven) kapsüllenmesi
- Dosya İşlemleri & Hata Yönetimi: SaveFileDialog ile .txt dışa aktarma ve donanım/dil paketi eksikliklerini yakalayan try-catch kontrolleri

## Kurulum ve Çalıştırma Adımları
1. Repoyu bilgisayarınıza klonlayın: git clone https://github.com/Avsin-Pelin-Bilgic/YMH219-SpeechApp.git
2. YMH219-SpeechApp.slnx dosyasını Visual Studio ile açın.
3. NuGet üzerinden System.Speech paketinin yüklü olduğundan emin olun.
4. F5 tuşuna basarak uygulamayı başlatın.

## Uygulamanın Temel Özellikleri
- Text-to-Speech panelinde girilen metni seçilen sistem sesi (Voice) ve okuma hızı (-10 ile +10 arası) ile seslendirme
- Okuma işlemini Başlat, Duraklat/Devam Et, Durdur ve Temizle kontrolleri ile yönetme
- Speech-to-Text panelinde mikrofon üzerinden konuşma tanıma ve zaman damgalı (HH:mm:ss) geçmiş listeleme
- Dönüştürülen metinleri .txt dosyası olarak bilgisayara kaydetme
- Üst durum çubuğunda aktif işlem durumunun canlı gösterimi
- Konuşma tanıma dil paketi veya mikrofon bulunamadığında uygulamanın çökmesini önleyen kullanıcı uyarı mekanizması

## Ekran Görüntüleri
![Text-to-Speech Arayüzü](screenshots/ekran1.png)
![Hata Yönetimi ve Konuşma Tanıma Kontrolü](screenshots/ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Speech-to-Text özelliği Windows işletim sisteminin yerel Speech Recognition motorunu kullandığından, ilgili dilin (örn. en-US) Windows Konuşma paketinin yüklü olmasını gerektirir.

## Geliştirici Bilgileri
- Ad Soyad: Avşin Pelin Bilgiç
- Öğrenci No: 250541067
