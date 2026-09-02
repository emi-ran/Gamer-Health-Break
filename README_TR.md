[🇺🇸 Read in English](README.md) | [🇹🇷 Türkçe Olarak Oku](README_TR.md)

# Oyuncu Sağlık Molası 🎮❤️

Uzun oyun seansları sırasında gözlerinizi, duruşunuzu, eklemlerinizi ve genel sağlığınızı korumanıza yardımcı olmak için tasarlanmış **modern bir Windows masaüstü sağlık asistanı**.

Bu uygulama oyununuza müdahale etmeden, oyunu küçültmeden veya odak çalmadan sağlıklı mola alışkanlıkları kazanmanızı sağlar.

---

## 🌟 Öne Çıkan Özellikler

*   **Oyun Dostu HUD Katmanı:** Oyunları asla simge durumuna küçültmez, odağı çalmaz ve tıklamaları engellemez (`WS_EX_TRANSPARENT | WS_EX_LAYERED`).
*   **Esnek Ekran Katmanı (HUD):** 4 farklı ekran köşesi seçeneği (**Sağ Üst**, **Sol Üst**, **Sağ Alt**, **Sol Alt**) ve fare yaklaştığında otomatik şeffaflaşma (auto-fade). İstenirse ayarlardan kapatılabilir.
*   **Günlük Aktivite İstatistikleri:** Tamamlanan molalar 🏆, ertelemeler ⏰ ve toplam oyun süresini 🎮 gösteren canlı kontrol paneli kartı (gün değişiminde otomatik sıfırlanır).
*   **Çift Sağlık Önerisi:** Mola başladığında hem temel kural (**"En az 6 metre uzağa bakın ve evde dolanın"**) hem de rastgele seçilen 12 ek öneriden biri (göz, sırt, boyun, nefes egzersizleri vb.) ekranda gösterilir.
*   **Özel Süre & Erteleme Ayarları:** Oyun ve mola sürelerini dilediğiniz gibi dakika ve saniye bazında ayarlayın. Erteleme süresini (2, 3, 5 veya 10 dk) ve üst sınırını belirleyin.
*   **Yumuşak & Melodik Zil Sesi:** Kulak tırmalamayan, bellek içinde sentezlenmiş 2 tonlu yumuşak kavisli melodik bildirim sesi.
*   **Gelişmiş Sistem Tepsisi:** Başlat/Duraklat, Ertele ve Şimdi Mola Ver hızlı kontrolleri içeren sağ tık menüsü ve anlık kalan süreyi gösteren tepsi ipucu.
*   **Windows ile Başlatma:** Bilgisayar açılışında otomatik olarak sistem tepsisinde sessizce başlama seçeneği.
*   **Dinamik Dil Desteği:** Türkçe ve İngilizce dilleri arasında arayüz, ayarlar ve sistem tepsisinde kesintisiz geçiş.
*   **Otomatik Birim Testleri:** Zamanlayıcı durum geçişleri, erteleme limitleri, istatistikler ve kalıcılık için xUnit test paketi.

---

## 📸 Ekran Görüntüleri

| Kontrol Paneli | Molada | Ayarlar |
| :---: | :---: | :---: |
| ![Dashboard](assets/dashboard-en.png) | ![In Break](assets/inbreak-en.png) | ![Settings](assets/settings-en.png) |

### HUD Uyarısı / Bildirim
![HUD Notification](assets/inbreak-notification-en.png)

---

## 🚀 Başlarken

### Gereksinimler
*   Windows 10 / 11
*   .NET 10.0 Çalışma Zamanı (Runtime)

### Çalıştırma
1.  Uygulama klasörünü açın.
2.  `twenty.exe` dosyasını çalıştırın (veya geliştirici modunda `dotnet run` kullanın).
3.  Uygulama görev çubuğunun sağ altındaki sistem tepsisinde çalışacaktır.

### Testleri Çalıştırma
```powershell
dotnet test tests/twenty.Tests/twenty.Tests.csproj
```

---

## ⚙️ Nasıl Çalışır?

### 1. Kontrol Paneli (Dashboard)
*   **OYUNDA:** Kalan oyun süresini dairesel göstergeyle canlı takip eder.
*   **MOLADA:** Kalan mola süresini ve sağlık yönergelerini gösterir.
*   **Aktivite Kartı:** Bugün tamamlanan molaları, ertelemeleri ve odak süresini listeler.
*   **Başlat / Duraklat:** Zamanlayıcıyı dilediğiniz an durdurabilir veya devam ettirebilirsiniz.

### 2. Ayarlar (Settings)
*   **Oyun ve Mola Süresi:** Standart aralıklardan birini seçin ya da özel süre girin.
*   **HUD Katmanı ve Konumu:** Katmanı açıp kapatın ve gösterileceği ekran köşesini seçin.
*   **Erteleme Ayarları:** Erteleme süresini ve zorunlu moladan önceki maks erteleme sayısını belirleyin.
*   **Ses ve Ön Uyarı:** Sesli melodiyi ve mola öncesi sessiz ön uyarıyı yapılandırın.
*   **Windows ile Başlat:** Bilgisayar açılışında tepside otomatik başlatmayı açın.
*   **Dil:** Türkçe ve İngilizce arasında anında geçiş yapın.

---

## 🩺 Neden Oyuncu Sağlık Molası?

Uzun süre hareketsiz kalmak ve ekrana bakmak çeşitli sağlık riskleri doğurur:
*   **Dijital Göz Yorgunluğu:** 20-20-20 kuralı (her 20 dakikada bir 20 saniye boyunca en az 6 metre uzağa bakmak) göz kaslarını dinlendirir.
*   **Duruş Bozukluğu:** Kısa boyun, omuz ve sırt esneme hareketleri omurga sağlığını korur.
*   **Sıvı Tüketimi:** Düzenli su içme hatırlatması metabolizmayı canlı tutar.

*Bu uygulama tıbbi bir cihaz veya tedavi yöntemi değildir; sadece ekran başındaki yaşam kalitesini artırmaya yönelik bir sağlık asistanıdır.*
