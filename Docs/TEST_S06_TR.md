# Indie Founder 3D — S06 Mobilya Yerleştirme Testi (1 Aralık 2026)

Ortam: Unity 6000.3.0f1, URP 17.3, Windows, editör Game görünümü 16:9.

## Ne eklendi (basitçe)
- Oda 12x12 kareli bir ızgaraya bölündü (her kare 0,5 m).
- Mobilya satın al → yerleştir → taşı → döndür → depoya kaldır → depodan yerleştir → sat (yarı fiyatına, onaylı).
- Hayalet önizleme: yeşil = uygun, kırmızı = uygun değil, sebebi panelde yazıyor.
- Kurucu masası ve çalışan masası önündeki yürüme alanları kırmızıyla gösteriliyor ve oraya eşya konamıyor.
- Başlangıç eşyaları (kanepe, sehpa, kitaplık, bitki) artık taşınabilir/döndürülebilir; satılamaz, bonus vermez.
- Mağazada 17 yeni 3D eşya (garaj + Cozy home paketleri); 4 eşya "daha büyük ofis" gerektiriyor (sonraki sprint).
- Kayıt sürümü v2 → v3. Eski kayıtlar otomatik yükseltilir; 2D'de odada olan eşyalar depoya gider, hiçbiri kaybolmaz.
- Dokunmatik: dokun = konumla, buton = onayla. Masaüstü: fare önizleme, R döndür, Enter onay, Esc iptal.

## Otomatik testler (Indie Founder 3D > Run S06 Tests) — 41/41 GEÇTİ
Yeni oyun başlangıç eşyaları, ekonomi regresyonu (başlangıç eşyası hızı değiştirmiyor), geçerli alım tam fiyat, aynı eşyayı iki kez alma,
oda dışı / negatif kare / çakışma / kurucu alanı / çalışan alanı reddi ve ücretsiz ret, yetersiz para, seviye kilidi, ofis kilidi,
döndürmede ayak izi değişimi, duvar yanında döndürme reddi, taşıma geçerli/geçersiz, başlangıç eşyası taşıma, depo bonus kaldırır/geri verir,
başlangıç eşyası depolanamaz/satılamaz, satış %50, kayıt gidiş-dönüş, v2→v3 göçü (eşya depoda, para aynı), bozuk kayıt temizliği,
yeni sürüm kaydın reddi, kare matematiği.

## Elle oynanış testleri (gerçek S05 kaydıyla)
| # | Test | Sonuç |
|---|------|-------|
| 1 | Eski S05 kaydı yüklendi (para, seviye, süren proje korundu) | GEÇTİ |
| 2 | Önizleme fareyi takip ediyor; oda dışı kırmızı + buton kilitli | GEÇTİ |
| 3 | Buzdolabı $250 satın alındı (para tam düştü) | GEÇTİ |
| 4 | Taşı: kanepenin üstü reddedildi ("Overlaps Starter sofa") | GEÇTİ |
| 5 | Esc iptal → eşya eski yerinde | GEÇTİ |
| 6 | Odadaki kanepeye tıklayıp seçme (sarı çerçeve) + döndürme | GEÇTİ |
| 7 | Depoya kaldır → depo listesinde; Sat → onay sorusu → Vazgeç | GEÇTİ |
| 8 | Depodan yerleştirme (çalışan alanı reddi, sonra Enter ile yerleştirme, ücret yok) | GEÇTİ |
| 9 | Play kapat/aç → döndürülmüş kanepe ve buzdolabı yerinde | GEÇTİ |
| 10 | Zemine tıklayınca kurucu yürüyor (regresyon) | GEÇTİ |
| 11 | Konsol | 0 hata, 0 uyarı |
| 12 | Performans (editör) | ~199 FPS, 697 batch |

## Açık riskler / sonraki sprint
- Karakterler mobilyanın içinden geçebilir: yol bulma (NavMesh) S07'de.
- Duvara asılan eşyalar (beyaz tahta, neon, TV) henüz 3D'de yok.
- Gerçek telefonda dokunmatik test yapılmadı.
- Modeller basit küp/küre (prosedürel); gerçek 3D modeller sanat sprintinde.
- Çizim çağrısı (batch) sayısı yüksek; mobil optimizasyonu gerekiyor.
