# YMH219-SpeechApp

## Proje Hakkında
Nesne Tabanlı Programlama (YMH 219) dersi 6. uygulama ödevi. Windows Forms ile geliştirilmiş, metni sese ve sesi metne çeviren çift yönlü bir konuşma uygulamasıdır.

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms
- Visual Studio Community 2026
- `System.Speech.Synthesis` (metinden sese)
- `System.Speech.Recognition` (sesten metne, çevrimdışı)

## Kurulum ve Çalıştırma
1. Bu depoyu klonlayın veya ZIP olarak indirin.
2. `SpeechApp.sln` dosyasını Visual Studio ile açın.
3. **F5** ile uygulamayı çalıştırın.
4. Sesten metne bölümü için Windows'ta mikrofon izni açık olmalı ve İngilizce (en-US) konuşma tanıma dil desteği yüklü olmalıdır.

## Temel Özellikler
- Yazılan metni sesli okutma (Başlat / Durdur / Temizle)
- Mikrofondan alınan konuşmayı metne çevirme (İngilizce, en-US)
- Tanınan her cümleyi zaman damgasıyla listeleme
- Konuşma sırasında ses seviyesi ve anlık tahmin gösterimi
- Hangi işlemin aktif olduğunu gösteren durum etiketleri
- Mikrofon veya konuşma motoruna erişilemezse anlaşılır hata mesajı

## Ekran Görüntüleri
### Metinden Sese
![Metinden Sese](screenshots/tts.png)

### Sesten Metne
![Sesten Metne](screenshots/stt.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Konuşma tanıma İngilizce (en-US) olarak çalışır; Türkçe tanıma için bu bilgisayarda uygun dil desteği bulunmadığından kullanılamamıştır.
- Türkçe okuma için bilgisayarda Türkçe ses paketinin yüklü olması gerekir.
- Geliştirme fikirleri: ses hızı/ses seçimi, tanınan metni .txt dosyasına kaydetme.

## Öğrenci Bilgileri
- Ad Soyad: Ülkü Tuanna Kara
- Öğrenci No: 250541077