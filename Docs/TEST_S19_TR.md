# S19 Test Raporu — v0.19.0 (Build 29), 10.12.2026

## Otomatik
- Unity Test Runner EditMode: **134 / 134 geçti**, 0 hata, 0 atlanan (≈0,39 sn).
  - `S19Tests` (28 yeni): yeni oyun v4; geçerli yer, sınır dışı, çakışma, döndürme ayak izi, halı katmanı, duvar, yüzey yuvası, kapı; ebeveyn depolanınca çocuklar; satın alma idempotent; yetersiz para; çoklu kopya; satış değeri; hediye satılamaz; azalan bonus + tavan; geri al/yinele + iptal; atomik commit; geri al satışı geri getirmez/para iade etmez; döndürme geçerli kalır; yol kapatma engeli; istasyon başına tek kişi; v3→v4 göç; 3D öncesi göç; gelecek sürüm reddi; bozuk kayıt yedeği; oda büyüyünce revalidate; enerji/takvim yok; Loc iki dil.
  - `S06Tests` S19 kurallarına güncellendi (41/41).
- Konsol: derleme sonrası hata yok.

## Elle (Windows build + editör Play)
| Senaryo | Sonuç |
|---|---|
| Başlık: Devam, Yeni Şirket, Ayarlar, Başarımlar, ses düğmesi | ✅ |
| HUD: 7 sekmeli dock + Daha fazla, itibar çipi, sağ yuvarlak düğmeler, Odayı Düzenle | ✅ |
| Mağaza: arama/sıralama, kahraman kartı, Önizle / Envantere al / Al ve yerleştir | ✅ |
| Önizleme hayaleti imleci izler, geçersiz yerde kırmızı neden, Al devre dışı | ✅ |
| Döndür, Depola, Geri al, Bitti (istasyon korunur) | ✅ |
| Önizleme → Vazgeç → İptal / Bitti | ✅ (editörde gerçek tıklamayla; build’de sağ üst köşe tıklaması Claude kaplama penceresine düştüğü için otomasyonla doğrulanamadı — `WindowFromPoint` ile kanıtlandı) |

## Çalıştırılmayan
- Gerçek Android/iOS cihaz testi yapılmadı.
- PlayMode otomatik test paketi yok (elle doğrulandı).
