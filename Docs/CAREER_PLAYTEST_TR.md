# Indie Founder · Kariyer denemesi

**Amaç** — İlk fikirden ikinci oyuna kadar seçimlerin sonuçlarını gözle. İlk oyun sonrasında ofiste yaptığın tek bir değişikliğin sonraki projeye etkisini karşılaştır.

| Unity · Doğu kanadı | Web · Yayın merkezi |
|---|---|
| ![Üç ekipmanlı geniş Unity ofisi](Preview/UnityOffice.png) | ![Tasarım ve yayın alanlı web ofisi](Preview/WebOffice.png) |

Görseller oyun kodunun oluşturduğu geometriyi basit ışık ve kamera hesabıyla gösterir. Gerçek Unity ve WebGL görüntülerini bu referanslarla karşılaştırırken nesne yerleşimini esas al. Ekran görüntüsü ve cihaz performansı ayrı doğrulanmalıdır. Her iki ofiste de orijinal karakter için çalışma alanı korunuyor.

## Ekranlar ve beklenen davranışlar

| Ekran | Ne görmelisin? | Ne denemelisin? |
|---|---|---|
| Ana menü · Unity | Solda isim ve şirket düğmesi, sağda stüdyo | Kaydın yoksa New Company ve Try sample career ayrı seçenekler olmalı. Kaydın varsa Continue çıkmalı. |
| Ana ekran | Üstte Cash, Reputation, Fans ve Team, ortada stüdyo | Ekip üyesi al. Sayacın bir kez artmasını ve kasadan tek ödeme yapılmasını kontrol et. |
| Mentor | İlk projeye yönlendiren kısa metin | Studio IDE açıldığında oyun alanı erişilebilir kalmalı. |
| Studio IDE | Seçimler, süre, maliyet ve başlatma düğmesi | Geçersiz plan para harcamamalı. İlk bütçeyi not et. İkinci kez başlatmaya çalış. |
| Geliştirme | Proje başlığı, ilerleme ve eylem | Geliştirme bitince yayınla düğmesi açılmalı. Henüz gelir kaydedilmemeli. |
| Yayın | Puan, satış ve kazanılan hayranlar | Yayınla, tekrar tıkla ve sayfayı yeniden aç. Gelir tek sefer yazılmalı. |
| Shop ve Office | Ekipman türü, etkisi, fiyatı ve konumu | Ekipmanı yerleştir. Yeni proje başlat ve ekipmanı taşı. Başlamış projenin avantajı değişmemeli. |
| Ofis genişletme | Açılma şartı ve ücret | Unity'de iki yayından sonra doğu kanadını, webde üç ve altı yayın sonrası genişlemeleri kontrol et. |
| Research | Bağımlılıkları ve maliyetleri görünen seçenekler | İlk yayında Unity 2 RP, web 1 AP verir. Ön koşulsuz bir teknoloji aç. Harcama ve etkisi yeniden açılışta korunmalı. |
| Talent | Ekip ve alınabilecek kişiler | Kapasite ve yeterli bütçe olmadan işe alım engellenmeli. |
| Bank | Bakiye ve hareketler | Son hareketleri HUD ile karşılaştır. Web kredisinin geri ödemesi deftere işlenmeli. |
| Company | Şirket seviyesi ve ilerleme | Yayın tamamlandığında istatistiklerin güncellendiğini kontrol et. Web hedef ödülünü iki kez alamamalısın. |
| Inbox | Okunmamış ileti göstergesi | İletiyi aç ve ana ekrana dön. Okundu durumu tekrar girişte korunmalı. |
| Ayarlar | Webde ses ve 2D/3D, Unity'de hareket ve cam panel seçenekleri | Görünüm değişikliği bakiyeyi değiştirmemeli. WebGL devre dışıyken webde oyun 2D devam etmeli. |
| Katalog ve festivaller · Web | Önceki yayınlar, katılım bedeli ve sonuç | Uygun bir oyunla yarış. Aynı oyunla ikinci katılım engellenmeli. Sıralamadaki rakipler kurgusaldır. |

## Unity 6.3 LTS kontrolü

1. [Başlangıç adımlarını](../README.md) **temiz** bir klasörde uygula. Derleme bittikten sonra Console hataları varsa ilk hata ve dosya yolunu kaydet. Proje ilk açılışta kendi `.meta` dosyalarını ve sahnesini üretir. Sonraki düzenlemelerde bunları koru.
2. **Window → General → Test Runner → EditMode** altında `IndieFounder.UI01.Tests.EditMode` grubunu çalıştır. Beklenen sayı 139. Bu sayının 113'ü .NET ortamında da koşar.
3. **PlayMode** sekmesinde `OfficeSurvivesMenuToHudAndFitsLandscapeCamera` testini çalıştır. Test, örnek oturumla kamera kadrajını, iki geometri grubunu, ofis ve araştırma panellerini ve kamera durumunun geri dönmesini kontrol eder. Gerçek bir GPU ile aç. Test oyuncu kaydına yazmaz.
4. Game sekmesinde **1920×1080** ve **2532×1170** çözünürlüklerini ayrı ayrı dene. Ana alanı kapatan veya kesilen düğme, konsol hatası, mor shader, bozuk Türkçe karakter ve tıklanamaz alan olmamalı. Windows için fare ve Android/iOS için dokunma girişini ayrı dene. Metin kontrastı normal yazıda en az 4,5:1 ve büyük yazıda 3:1 olmalı.
5. UI03'te geliştirme sırasında en az beş saniye bekle, Play'i durdur, yeniden aç ve **Continue** seç. Proje hala etkin olmalı ve kalan süre devam etmeli. UI02 geçicidir. Web ve Unity arasında kayıt eşitlemesi yoktur.

Unity kariyer kaydı, eski oyun kayıtlarından ayrı bir PlayerPrefs alanında tutulur. İşlemler ve yaklaşık beş saniyelik ara kayıtlar önceki sağlam kopyayı korur. Bozuk kayıtta veya 4.096 olay sınırında yeni yazma durur. Bu durumda uyarıyı ve son işlem adımını sakla. Deneme ilerlemesini tek kalıcı yedek olarak kullanma.

## Doğrulama kapsamı

- [Web testleri](../StudioWeb/test-career.cjs) 162 proje birleşimini, 40 yayınlık kariyeri, kasayı, anlaşmaları, açılan içerikleri ve eski kayıtların taşınmasını sınar. [3D testi](../StudioWeb/check-3d.cjs) 36 oda durumunda geometrinin ekranda kalmasını ve tıklamaların doğru alana ulaşmasını denetler. GPU üzerinde piksel üretmez.
- C# mantığı, sahte Unity API'leriyle yapılan derleme kontrolü ve kurulum denetimleri ayrı çalışır. Gerçek Editor, PlayMode, cihaz, performans ve erişilebilirlik sonuçları bekleniyor.
- Kullanıcı testinde ilk yayına kadar geçen süreyi, oyuncunun hangi ekipmanı neden seçtiğini ve ikinci oyunun sonucunu kaydet. Uzun kariyerde para birikimi hızlanabiliyor. Fiyatlandırma geçicidir.
