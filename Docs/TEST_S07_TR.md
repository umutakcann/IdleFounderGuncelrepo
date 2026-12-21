# Indie Founder 3D — S07 Founder OS İskeleti (1 Aralık 2026)

## Ne değişti (basitçe)
- Eski gri panel (IMGUI) kaldırıldı. Tüm arayüz artık **Founder OS**: masaüstü, görev çubuğu, sürüklenebilir pencereler (UI Toolkit).
- Uygulamalar: **Studio IDE** (proje, yayınla, oyun güncellemesi), **Talent** (işe al/çıkar), **Office** (S06 mobilya), **Bank** (nakit, gelir), **Inbox** (şirket mesajları), **Settings** (kamera, kaydet).
- İlk açılışta **Founder OS Setup** sihirbazı şirketi kuruyor.
- Canlı nakit widget'ı (grafik), bildirimler (toast), uygulama rozetleri (ör. yayınlanmaya hazır oyun).
- Arka plan: koyu lacivert → mor → mercan gradyan duvar kâğıdı.
- Fontlar: Space Grotesk + JetBrains Mono (Türkçe karakterli, OFL lisanslı).
- Editör aracı: **Indie Founder 3D > Trial Run** — gerçek kayda dokunmadan sıfırdan şirket kurmayı test eder.

## Testler
| # | Test | Sonuç |
|---|------|-------|
| 1 | Derleme | 0 hata |
| 2 | S06 otomatik testleri | 41/41 geçti |
| 3 | Eski kayıtla açılış (My Studio) | GEÇTİ |
| 4 | Studio IDE: Publish → bildirim + yayınlananlar listesi | GEÇTİ |
| 5 | Talent: işe alım, masa dolu kilidi | GEÇTİ (Yuki işe alındı) |
| 6 | IDE: yeni proje başlat, ekip kodluyor | GEÇTİ |
| 7 | Odadaki eşyaya tıkla → Office açılır, seçili gelir | GEÇTİ |
| 8 | Office: satın al → yerleştirme çubuğu → Enter ile yerleştir | GEÇTİ |
| 9 | Pencere kapatma (kırmızı nokta), öne getirme | GEÇTİ (2 hata bulundu, düzeltildi) |
| 10 | Kurulum sihirbazı (Trial Run): isim, sektör, renk → kur | GEÇTİ |
| 11 | Trial Run sonrası gerçek kayıt bozulmadı | GEÇTİ |
| 12 | Ekran oranları: 16:9 ve telefon yatay 2532x1170 | GEÇTİ |

## Bulunan ve düzeltilen hatalar
- Arkadaki pencereye tıklayınca öne gelirken tıklama kayboluyordu → öne getirme bırakınca ve bir kare sonra.
- Kırmızı kapatma noktası çalışmıyordu (başlık çubuğu sürükleme için fareyi yakalıyordu) → basıldığı anda kapanıyor.
- Nakit widget'ı pencerelerin üstünde kalıyordu → katman sırası düzeltildi; pencereler daha opak.

## Açık konular
- Telefonda gerçek dokunmatik test yapılmadı.
- "Capture Furniture Thumbnails" aracı dosya üretmedi; incelenecek.
- Pencere içi kaydırma çubuğu varsayılan Unity görünümünde; stil sonraki sprintte.
- S08: proje planlayıcı (tür/konu/platform/boyut...) + yavaş tycoon temposu.
