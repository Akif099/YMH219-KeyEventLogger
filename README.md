# YMH219 - Key Event Logger (Eğitsel Keylogger)

Windows Forms'ta klavye olaylarının nasıl yakalandığını gösteren bir eğitim uygulaması. Uygulama penceresi aktifken basılan her tuşu, basıldığı saatle birlikte listeler. İstenirse bu kayıtlar bir `.txt` dosyasına kaydedilebilir.

> **Kapsam ve güvenlik:** Bu uygulama gerçek bir keylogger değildir. Tuşları **yalnızca kendi penceresi odaktayken** yakalar. Global keyboard hook, arka planda gizli çalışma, başka uygulamalardan veri toplama veya kayıtları ağ üzerinden gönderme **yoktur**.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- Ek NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/Akif099/YMH219-KeyEventLogger.git
   ```
2. `KeyEventLogger.slnx` dosyasını **Visual Studio 2022 veya üzeri** ile açın (.NET 10 SDK gereklidir).
3. **F5** ile derleyip çalıştırın.

## Özellikler

- **Başlat / Durdur:** Kayıt yalnızca Başlat'a basıldıktan sonra yapılır, Durdur'a basılınca durur.
- **Durum göstergesi:** Kayıt açıkken yeşil "● KAYIT AÇIK", kapalıyken kırmızı "● KAYIT KAPALI" yazısı gösterilir. Kayıt açıkken Başlat, kapalıyken Durdur butonu pasiftir.
- **Tuş ve zaman kaydı:** Basılan tuşun adı ve saati (`SS:dd:ss`) listeye eklenir. Liste her zaman son kayda kayar.
- **Test alanı:** Kullanıcı test alanına yazarken basılan tuşlar da kaydedilir. Formun `KeyPreview` özelliği açık olduğu için tuşlar önce forma gelir.
- **Temizle:** Listedeki tüm kayıtları siler.
- **Kaydet (.txt):** Kayıtlar, kullanıcının seçtiği konuma bir metin dosyası olarak kaydedilir.
  - Liste boşsa kullanıcı uyarılır.
  - Dosya yazılamazsa (izin yok, disk dolu vb.) uygulama çökmez, hata mesajı gösterilir.

## Ekran Görüntüleri

**Kayıt açıkken:**

![Kayıt açık](screenshots/1-kayit-acik.png)

**Kayıt durdurulduktan sonra:**

![Kayıt kapalı](screenshots/2-kayit-kapali.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama `KeyDown` olayındaki `KeyCode` değerini kullandığı için **karakteri değil, fiziksel tuşun adını** gösterir. Bu yüzden rakamlar `D0`, `D1` gibi, Türkçe karakterler ise `OemSemicolon` (Ş), `Oem2`, `Oem4` gibi görünür.
- İleride yapılabilecek geliştirmeler:
  - Rakamları ve Türkçe karakterleri okunur şekilde gösterme
  - Toplam tuş sayısı ve en sık kullanılan tuşların istatistiği
  - Kayıtları tarih/saat aralığına göre filtreleme

## Geliştirici

- **Ad Soyad:** Ahmet Akif Yılmaz
- **Öğrenci No:** 250542011
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
