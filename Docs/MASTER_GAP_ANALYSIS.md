# Master Tasarım v1.0 — Eksik Analizi ve Sprint Eşlemesi (v0.18.2 → v0.19)

Kaynak: `Docs/Master/IndieFounder_Master_Tasarim.md` (+ PDF 16 sayfa, 12 görsel). Baseline: commit `7b5f5a4`, v0.18.2 (Build 28), EditMode 106/106.

## Baseline (doküman öncesi gerçek durum)
| Alan | Mevcut | Durum |
| --- | --- | --- |
| Izgara | `FurnGrid` 12×12 hücre (0,5 m), oda büyüdükçe NX/NZ artar, ayrılmış alanlar (kurucu masası, çalışan masası) | Var, tek katman |
| Yerleştirme | `FurniturePanel` ghost + yeşil/kırmızı plaka, R döndür, Enter onay | Var, tek eşya/tek işlem |
| Taşı / döndür / depola / sat | `FurnOps` (Move3D, Rotate3D, Store3D, Sell3D) | Var, anında kaydedilir, undo yok |
| Sahiplik | `S.decor` (id başına 1 kayıt) + `S.placed3d` | **Her eşyadan yalnızca 1 adet**; benzersiz instance yok; uid yeniden kullanılıyor |
| Sahne | S05 `sceneIsFinal = true` | **Satın alınan eşyalar odada çizilmiyor, çalışanlar görünmüyor** (Sync kapalı) |
| Mağaza | Shop v2: kategoriler, kalite yıldızı, kilit | "Buy and place" para düşer ve aynı anda yerleştirir; önizleme ücretsiz değil, envantere düşmüyor |
| Bonus | Yerleştirilen dekor (`on`) bonus verir | Tavan / azalan getiri yok |
| İstasyon | Sabit 1 çalışan koltuğu | Mobilyadan istasyon üretilmiyor |
| Navigasyon | NavMesh (OfficeNav) mobilya değişince yeniden kurulur | Var (A* yerine NavMesh — eşdeğer) |
| HUD | Stüdyo kartı + Cash/Fans/Team çipleri, 9 uygulamalı dock, hız düğmeleri | Reputation çipi yok, "More" yok, sağ kontrol kolonu ve Edit Room yok |
| Giriş | Key art + logo + Continue kartı + New Company | Başarımlar ve köşe kontrolleri yok, logoda roket yok |
| Kayıt | v3, PlayerPrefs + `_bak` + dosya yedeği | Şema v4 ve envanter göçü gerekli; bozuk kayıt sessizce yok sayılıyor |

## Eksikler → iş paketleri (doküman §14 A–G)
| Paket | Bu projedeki karşılığı | Yapılacaklar |
| --- | --- | --- |
| **A — Baseline + HUD** | S18 | Ortak buton bileşeni (`.ifb` varyant/durumlar, 48 px dokunma, 120 ms basma), üst kaynak çubuğu (Cash · Reputation · Fans · Team · Founder Lv/XP), alt nav 7 sekme (Office, Projects, Team, Store, Finance, Goals, More), More sayfası (Research, Marketing, Expansion, Inbox, Company, Settings), sağ kolon (Settings, Kamera reset, Zoom ±, hız), sağ altta **Edit Room**, sol küçültülebilir aktif hedef; giriş ekranı: başlıksız key art + roket logo, Devam Et (kayıt varsa birincil), Yeni Oyun (kayıt varsa onay), Ayarlar, Başarımlar; köşede stüdyo, sürüm, ses |
| **B — Grid + editör** | S19 | `RoomEditSession`: taslak kopya, Move/Rotate/Store/Style/Undo/Redo, Done (atomik doğrula+kaydet) / Cancel (geri yükle); katmanlar (Zemin, Halı, Duvar, Tavan, Yüzey); doğrulama sırası; kapı/istasyon erişimi (BFS); ızgara çizgileri, ghost, gerekçe metni; uzun basma = Edit Room |
| **C — Store + inventory** | S19 | Benzersiz instance (`nextUid`, asla yeniden kullanılmaz), aynı eşyadan çok adet, `stored3d` envanter, idempotent satın alma (op id), ayrı onaylı satış, ücretsiz odada önizleme, kategori/filtre/arama, kart: ad, fiyat, kilit, nadirlik, footprint, bonus, sahip olunan adet |
| **D — İşlevsel mobilya** | S20 | Masa+PC+koltuk = istasyon, yüzey slotları (monitör/lamba masaya bağlı, masa ile taşınır, masa depolanınca envantere döner), rol bonusları (kitaplık→araştırma/XP, sunucu, toplantı masası, kahve makinesi, ödül vitrini), kategori tavanı + azalan getiri, envanterdeki eşya bonus vermez |
| **E — Living Office** | S20 | Çalışanlar atanmış istasyona NavMesh ile yürür, oturur, yazar; istasyon yoksa bekler (%50 verim, işten atılmaz); editörde hareket durur, onaydan sonra yollar yeniden hesaplanır |
| **F — Expansion** | S20 | Ofis taşıma önizlemesi (kapasite, maliyet, eşyaların korunduğu), taşıma/büyütme sonrası geçersiz eşya envantere döner |
| **G — Quality** | S21 | Şema v4 göçü, bozuk kayıt korunur (`_corrupt`), EditMode test matrisi, Play-in-editor doğrulaması, TR/EN anahtarları (yeni UI), dokümantasyon |

## Bilinçli eşlemeler (doküman "zorla isim değiştirme" der)
- RoomGridSystem/PlacementValidator → `FurnGrid` + `RoomRules`; FurnitureDefinition → `FurnDef`; FurnitureInstance → `Placed3D`; InventoryService/ShopService/EconomyService → `FurnOps`; RoomEditSession → `RoomEditSession`; WorkstationManager → `Stations`; EmployeeNavigation → `OfficeNav` + `FounderVisual`; SaveService → `Game.Save/Load`.
- Hücre 0,5 m olduğundan footprint'ler dokümandaki örneklerin ~2 katı hücre sayısıdır (masa 3×2 hücre = 1,5×1 m).
- Oyun 3D low-poly (izometrik ortografik kamera); doküman "2D izometrik" der — motor değişikliği yapılmaz, sanat yönü korunur.
- Gün takvimi, enerji ve mood zaten kapalı (`D.ShowCalendar=false`, `D.UseEnergy=false`).

## Kapsam dışı / risk (açıkça raporlanır)
- Gerçek mobil cihaz ölçümü (iPhone 11, 60 FPS) bu PC'de yapılamaz; iddia edilmez.
- Tüm oyun metinlerinin Türkçeleştirilmesi: yalnızca yeni HUD/editör/mağaza/giriş anahtarları TR/EN; eski metinler İngilizce kalır.
- Yeni eşyaların görselleri prosedürel low-poly; üçüncü parti paketlerden model gerekirse ayrıca eklenir.

## Durum (v0.19.0, 10.12.2026)
Tüm boşluklar S19 sprintlerinde (A–G) kapatıldı. Kanıt ve kalan riskler: `Docs/S19_ROADMAP.md`, `Docs/TEST_S19_TR.md`, `DEVAM.md`.
