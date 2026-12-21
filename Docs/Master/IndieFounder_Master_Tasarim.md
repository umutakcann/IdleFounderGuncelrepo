# Indie Founder — Master Tasarım

INDIE FOUNDER

UI/UX • Room Builder • Store • Teknik uygulama

![Ana menü için oluşturulan başlıklı key art. Oyun içi ekran görüntüsü değildir.](Gorseller/02_baslikli_key_art.png)

Geliştirme ve tasarım ana dokümanı | v1.0 | 10 Aralık 2026

MightHawk Studios — Claude Code uygulama paketi

Amaç: yapay görünen menüleri ürün kalitesinde bir arayüze dönüştürmek; satın alınan eşyaları kalıcı, serbestçe düzenlenebilir ve işlevsel bir ofis simülasyonuna bağlamak.

Durum: tasarım önerisi. Kaynak kod ve güncel build bu çalışma kapsamında test edilmedi. Eski ekran referansı 2 Aralık tarihli kütüphane görselidir.

### İçindekiler

01 Mevcut durum • 02 Giriş • 03 HUD • 04 UI sistemi • 05 Ekranlar • 06 Oda düzenleme • 07 Katmanlar • 08 Mağaza • 09 İşlevsel eşya • 10 Kamera ve çalışan • 11 İlerleme • 12 Mimari • 13 Kayıt • 14 Sprint ve QA • 15 Claude Code talimatı

## 01 / Mevcut durum ve görsel hedef

![Kütüphanedeki mevcut Unity ekranları, Aralık 2026 referansı.](Gorseller/04_mevcut_ekranlar.png)

Gözlem: alt çubukta küçük, farklı renklerde ve çoğunlukla kısaltmalı düğmeler bulunuyor. Para ayrı bir kartta, görev ve mentor panelleri oda çevresinde, IDE ve gelen kutusu pencereleri ise aynı anda ekrana gelebiliyor. Başlangıç ekranında sol metin paneli ve sağ oda önizlemesi var.

| Sorun | Hedef |
| --- | --- |
| Renkli küçük butonlar | Tek ikon ailesi, okunur etiket, tutarlı yüzey ve seçili durum. |
| Dağınık bilgi | Cash, Reputation, Fans ve Team tek üst HUD içinde. |
| Birden çok pencere | Tek ana panel; öğretici bağlamsal ve küçültülebilir. |
| Gün göstergesi | Görünür gün takvimi kaldırılır. Enerji ve mood eklenmez. |

Yeni ekran görüntüsü paylaşılmadığı için son build hakkında kesin hüküm verilmez; Claude önce güncel ekranları kaydetmeli.

## 02 / Ana giriş ekranı

![Önerilen buton yerleşimi; metinler sonradan UI katmanına eklenmiştir.](Gorseller/09_giris_wireframe.png)

Key art 19.5:9 yatay oranında, merkezde başlık ve altında menü. İlk girişte Yeni Oyun birincil; geçerli kayıt varsa Devam Et birincil. Kayıt yoksa Devam Et gizlenir. Yeni oyun mevcut kaydı silmez; slot veya açık onay kullanılır.

| Menü | Davranış |
| --- | --- |
| Devam Et / Yeni Oyun | Kayıt yükle / şirket adı, sektör, karakter ve logo seçimi. |
| Ayarlar | Ses, müzik, dil, grafik, erişilebilirlik. |
| Başarımlar | Kazanılmış ve kilitli başarımlar; hazır değilse gizle. |
| Ses / sürüm / stüdyo | Köşelerde düşük öncelikli kontroller. |

Slogan önerisi: Start Small. Build Big. Become a Founder. Menü animasyonları: ışık parıltısı, kahve buharı, monitör hareketi ve sakin lo-fi; statik görseli hareketliymiş gibi göstermeyin, ayrı katmanlar üretin.

## 03 / Oyun içi ana ekran ve HUD

![Yerleşim şeması: oda merkezde, üst kaynaklar, alt navigasyon ve sağ düzenleme kontrolü.](Gorseller/10_ofis_hud_wireframe.png)

Oda görsel olarak ekranın yaklaşık %70–80’ini kaplamalı; paneller açıldığında kamera uygun şekilde yeniden çerçevelenmeli. Üst kaynaklar: Cash, Reputation (0–100), Fans, Team (örn. 1/6). Founder XP ikincil ve mor.

| Bölge | İçerik |
| --- | --- |
| Üst | Kaynaklar, seviye ve XP; para ayrı widget olarak tekrarlanmaz. |
| Alt | Office, Projects, Team, Store, Finance, Goals, More. |
| Sol | Küçültülebilir aktif görev; mentor sadece gerektiğinde. |
| Sağ | Ayarlar, kamera reset, zoom; alt sağ Edit Room. |
| Merkez | Oda, karakterler, seçili eşya ve kısa proje ilerleme balonu. |

Normal HUD, editör ve modal birbirini dışlayan giriş durumlarıdır. Modal açıkken dünya girdisi engellenir; editörde normal navigasyon gizlenir.

## 04 / Yapay butonları yeniden tasarla

![Önceki görsel hedef: oda atmosferi ve ikonlu navigasyon referansı. Enerji, mood, gün ve saat göstergeleri yeni tasarımda kullanılmaz.](Gorseller/05_eski_gorsel_hedef.png)

| Token / bileşen | Kural |
| --- | --- |
| Renkler | #6C5CE7 marka/seçili; #FFB347 birincil aksiyon; #14121F arka plan; #242033 panel. |
| Metin | #F5F3FF ana; #B8B0CC ikincil; #0B0F1A turuncu, yeşil ve altın üzerinde. |
| Radius | Chip 8, Button 12, Card 16, Panel 20, Modal 24; referans UI birimi. |
| İkonlar | Tek aile; 24–28 mantıksal birim, aynı stroke; emoji ve kısaltma yerine ikon + etiket. |
| Dokunma | En az 48×48 mantıksal birim hedefi; safe area, 8–12 aralık. |
| Durumlar | Default, pressed, selected, disabled, loading, locked; sadece renk ile anlam verme. |

Mat yüzey, ince sınır, hafif gölge; aşırı gradient, neon kontur, rastgele renk, kalın bevel ve plastik görünüm yok. Basma animasyonu 100–150 ms, panel geçişi 180–240 ms önerilir. Mor üzerinde beyaz metin kontrastını ölç; gerekirse koyu mor kullan. WCAG AA normal metin 4.5:1.

## 05 / Ekran haritası ve navigasyon

| Ekran | İçerik ve ana aksiyon |
| --- | --- |
| Office | Oda, eşya detayları, Edit Room. |
| Projects | Proje adı/türü, geliştirme aşamaları, ilerleme, Publish. |
| Team | Adaylar, yetenek, maaş, istasyon atama, Hire. |
| Store | Katalog, filtre, önizleme, Buy, envanter. |
| Finance | Gelir, gider, net kâr, dönem grafikleri ve işlem geçmişi. |
| Goals | Ana görevler, ödüller, başarımlar. |
| More | Research, Marketing, Expansion, Settings. |
| Research | Teknoloji ağacı ve kilit açma. |
| Marketing | Kampanya bütçesi, hedef kitle, sonuçlar. |
| Expansion | Ofis karşılaştırması, maliyet ve taşıma önizlemesi. |

### Yeni şirket akışı

Şirket adı → sektör → karakter/logo → başlangıç odası → kısa öğretici. Game Studio MVP’de tam işlevsel; Software Company, E-Commerce ve Fashion Brand daha sonra, hazır değilse açıkça kilitli. Geri tuşu paneli kapatır; kaydedilmemiş değişiklikte onay ister.

### Karakter

![Mevcut karakter referansı; generic karakterle değiştirilmemeli.](Gorseller/06_karakter.png)

## 06 / Room Builder: grid ve düzenleme

![Oda düzenleme şeması. Yeşil geçerli, kırmızı çakışma; renk yanında açıklama da gösterilir.](Gorseller/11_oda_editoru.png)

Öneri: 10×10 başlangıç grid, sabit izometrik kamera. Eşya sürüklenirken şeffaf ghost ve footprint gösterilir. Parmağın üstünde önizleme, snap-to-grid, 90° dönüş, sınır ve çakışma kontrolü. Geçersiz konumda onay kapalı ve neden görünür.

| Komut | Davranış |
| --- | --- |
| Move / Rotate | Taşı / desteklenen 0, 90, 180, 270 derece. |
| Store / Sell | Envantere kaldır / ayrı onaylı satış; karıştırma. |
| Style | Mevcut renk veya kaplama varyantı. |
| Undo / Redo | Düzenleme oturumu içinde geri/ileri al. |
| Done / Cancel | Geçerli düzeni atomik kaydet / önceki düzeni geri yükle. |

Satın alma edit oturumundan ayrı kalıcı işlemdir. Cancel yerleşimi iptal eder; satın alınmış eşya envanterde kalır. Satış ayrı işlem ve onay gerektirir; edit undo ile para yaratılmamalı.

## 07 / Yerleştirme katmanları ve doğrulama

| Eşya / footprint | Katman |
| --- | --- |
| Bitki 1×1; koltuk 1×1 | Zemin |
| Masa 2×1; büyük masa 3×1 | Zemin |
| Kanepe 2×1; kitaplık 2×1 | Zemin |
| Toplantı masası 3×2 | Zemin |
| Halı 3×3 | Zemin alt katmanı; mobilya üstüne gelebilir. |
| Monitör 1 slot; lamba | Masa yüzeyi; parent ID ve slot. |
| Tablo 2×1 | Duvar; duvar segmenti ve yükseklik. |
| Avize 1×1 | Tavan; ayrı işgal katmanı. |

### Doğrulama sırası

Sahiplik → oda ve katman → dönüş desteği → footprint sınırı → aynı katmanda çakışma → parent/slot uyumu → kapı ve istasyon erişimi → commit. Taşınan eşyanın eski footprint’i geçici olarak hariç tutulur.

### Parent-child ve derinlik

Masa taşındığında ve döndüğünde bağlı monitör/lamba yerel koordinatlarıyla birlikte hareket eder. Masa depolanırsa çocuklar güvenle envantere döner veya grup olarak saklanır. Döngüsel parent ilişkisi yasak. Zemin, halı, duvar, mobilya/karakter, yüzey nesnesi, ghost/grid ve UI ayrı mantıksal katmanlar; mobilya ve karakterler temas noktası ve footprint ile dinamik sıralanır.

Footprint ölçüleri örnektir; asset pivotları ve yön sprite’ları ile doğrulanmalıdır.

## 08 / Mağaza ve envanter

![Mağaza wireframe: gerçek fiyat ve bonuslar değil, örnek katalog.](Gorseller/12_magaza_wireframe.png)

Kategori: Computers, Desks, Chairs, Furniture, Decor, Lighting, Technology, Wall Items, Premium. Kart: sprite, ad, fiyat, unlock seviyesi, rarity, footprint, bonus, sahip olunan adet. Filtre ve arama; kilitli kartta neden.

Akış: seç → odada ücretsiz ghost önizleme → satın al → benzersiz instance envantere → yerleştir → kaydet. Para yetersizse satın alma yok. Yer yoksa eşya envanterde. Çift dokunma/tekrar istek idempotent olmalı.

![Önceki mağaza konsepti; metin ve fiyatlar referans, üretimde gerçek UI metni kullanılmalı.](Gorseller/07_magaza_konsept.png)

## 09 / Eşyaların oynanış etkileri

| Eşya | İşlev |
| --- | --- |
| PC / masa / koltuk | Geçerli çalışma istasyonu; PC geliştirme gücü, koltuk sınırlı verim. |
| Sunucu | Teknik kapasite ve ileri projeler. |
| Toplantı masası | Takım koordinasyonu. |
| Kitaplık | Araştırma kapasitesi. |
| Ödül vitrini | Başarımları sergileme. |
| Bitki / halı / poster / RGB | Dekorasyon ve görsel kişiselleştirme. |
| Kahve makinesi | Sınırlı üretim bonusu; enerji/mood yok. |

### Çalışma istasyonu

Uyumlu masa + PC + koltuk + erişilebilir oturma hücresi = aktif istasyon. Bir istasyon aynı anda bir çalışan. Team kapasitesi ofis limitidir; aktif üretim istasyon sayısıyla sınırlıdır. İstasyon bozulursa çalışan işten atılmaz; boş uygun istasyona geçer veya bekler.

### Ekonomi ve denge

Örnek: Starter PC $450 / +5, Chair $180 / +3%, Bitki $75 / dekor +5, Masa $250, Kanepe $650 / dekor +15. Pro Workstation Lv.12 / +25. Bunlar kesin değer değil. Bonuslar yalnızca yerleştirilmiş ve geçerli eşyalardan, kategori tavanı ve azalan getiri ile hesaplanır. Envanterdeki eşya bonus vermez.

Temel döngü: geliştir → yayınla → gelir → ekipman al → yerleştir → üretim kapasitesi artar → yeni proje ve ofis. Dekorasyon zorunlu ödeme duvarına dönüşmemeli.

## 10 / Kamera, dokunmatik ve canlı ofis

![Önceki ofis atmosferi konsepti; üretim HUD kuralları bu dokümanda tanımlanır.](Gorseller/08_ofis_konsept.png)

| Girdi | Sonuç |
| --- | --- |
| Tek dokunma | Eşya detayı; boş alan seçimi kaldırır. |
| Uzun basma | Edit Room; UI üstünde tetiklenmez. |
| Boş alan sürükleme | Kamera pan; editörde seçili eşya sürükleme öncelikli. |
| Pinch / mouse wheel | Sınırlı zoom; kamera reset. |
| Rotate | Eşya yönü; kamera dönüşü ancak sprite desteği varsa. |

Idle, Walk, Sit, Stand Up, Typing, Talking, Celebrate animasyonları. A* grid navigasyonu; kapı ve istasyon erişimi zorunlu, mobilya içinden geçiş yok. Edit sırasında karakter hareketini güvenli durdur, commit sonrası yolları yeniden hesapla. Her frame grid rebuild yapma.

Kamera sınırı oda ölçüsüne göre hesaplanır; UI input raycast dünya inputundan önce gelir. Pinch başlayınca drag iptal edilir; yanlış satın alma veya taşıma oluşmaz.

## 11 / Ofis ilerlemesi ve görsel üretim

| Tier (öneri) | Boyut / kapasite |
| --- | --- |
| Bedroom Studio | 10×10 / 1–2 çalışan |
| Small Studio | 14×14 / 2–6 çalışan |
| Professional Office | 20×20 / 6–15 çalışan |
| Corporate HQ | 28×28 / 15–40 çalışan |

Ofis değişiminde eşya sahipliği korunur. Uyumlu eşyalar yeni odaya taşınır veya envantere döner. Taşıma önizlemesi ve maliyet onayı. Mevcut iş ve çalışan atamaları yeniden doğrulanır.

### Art direction

Ana menü: sıcak 3D/clay key art. Oyun içi: mevcut 2D izometrik/pixel art yönünü koru; kendi karakter ve assetlerini kullan. Referansın gerçekçi 3D görünümünü doğrudan engine değişikliği olarak yorumlama. Sprite atlas, tutarlı perspektif, pivot, ışık ve gölge.

![Orijinal roket + gamepad ikon konsepti; mağaza yayınında platformun ikon formatı ayrıca doğrulanır.](Gorseller/03_app_icon.png)

Key art ve ikon ayrı PNG olarak pakette. Menü yazıları ve etkileşimli butonlar Unity UI üzerinden, arka plana gömülü olmadan uygulanmalı. Başlıklı key art konsept; üretimde başlıksız key art + ayrı başlık tercih edilir.

## 12 / Unity mimarisi ve veri modeli

| Modül | Sorumluluk |
| --- | --- |
| RoomGridSystem / PlacementValidator | Grid, footprint, katman, erişim ve doğrulama. |
| FurnitureDefinition / FurnitureInstance | ScriptableObject katalog / benzersiz sahiplik kaydı. |
| PlacementController / RoomEditSession | Ghost, input, draft ve commit/cancel. |
| UndoRedoService / RoomCameraController | İşlem geçmişi, pan/zoom. |
| InventoryService / ShopService / EconomyService | Sahiplik, satın alma, satış ve para. |
| WorkstationManager / EmployeeNavigation | İstasyon atama, A* ve animasyon. |
| SaveService / UIStateController | Versiyonlu kayıt, ekran ve input durumları. |

### Örnek veri sözleşmesi

FurnitureDefinition: itemId, displayName, description, category, rarity, purchasePrice, sellPrice, unlockLevel, footprintWidth, footprintHeight, placementType, allowedRotations, blocksMovement, surfaceSlots, spriteRefs, bonuses.

FurnitureInstance: instanceId, itemId, roomId, gridX, gridY, rotation, isPlaced, parentInstanceId, surfaceSlotId, styleId. Envanterde roomId ve konum boş olabilir. Benzersiz ID yeniden kullanılmaz.

Servisler domain verisini tek otoriteden okur. UI yalnızca komut gönderir; doğrudan para veya envanter değiştirmez. Mevcut mimari farklıysa isimleri zorla değiştirme; sorumlulukları eşleştir.

## 13 / Kayıt, performans ve mobil uyumluluk

### Kayıt ve işlem bütünlüğü

- Save schema version, migration, son geçerli yedek ve güvenli dosya değiştirme. Bozuk kaydı sessizce sıfırlama.

- Para düşümü + instance oluşturma tek işlem. Purchase operation ID tekrar işlenmez. Satışta sahiplik ve bakiye birlikte değişir.

- RoomEditSession taslak kopya kullanır. Commit sırasında tüm oda yeniden doğrulanır; başarısızsa önceki kayıt korunur.

- Kayıtta oda, envanter, instance ID, konum, rotation, parent/slot, style, çalışan atamaları ve ekonomi bulunur.

- Uygulama kapanması, arka plana geçiş, düşük depolama ve yarıda kesilen kayıt senaryolarını test et.

### Mobil kalite

- 2532×1170 referans, 19.5:9 landscape; Canvas Scaler ve Screen.safeArea. 16:9 ve tablet oranlarını da test et.

- Sprite atlas, pooling, olay tabanlı HUD güncellemesi, gereksiz per-frame allocation ve layout rebuild yok.

- iPhone 11 gibi eski cihazlarda ölçüm yap; 60 FPS hedef, gerekirse kararlı 30 FPS kalite modu. Gerçek ölçüm yoksa başarı iddia etme.

- TR/EN yerelleştirme anahtarları, Türkçe karakter destekli TMP font atlası, uzun etiketler ve taşma testleri. Metinleri görsele gömme.

- Hedef kontrast 4.5:1; renk körlüğü için simge/metin, animasyon azaltma ve ses ayarları.

## 14 / Sprint sırası ve kabul testleri

| İş paketi | Çıkış kriteri |
| --- | --- |
| A — Baseline + HUD | Mevcut testler, ekran görüntüleri, ortak buton prefabı, navigasyon. |
| B — Grid + editör | Ghost, rotate, çakışma, erişim, undo/redo, cancel. |
| C — Store + inventory | Satın alma, idempotency, depolama, satış, kayıt. |
| D — İşlevsel mobilya | Parent-child, workstation, bonuslar ve ekonomi. |
| E — Living Office | A*, karakter animasyonu, erişim ve yeniden rota. |
| F — Expansion | Ofis tier, taşıma ve sahiplik korunumu. |
| G — Quality | Migration, mobil test, performans, regresyon, rapor. |

### Zorunlu test matrisi

EditMode: geçerli/çakışan/sınır dışı yerleşim, rotation footprint, katman, slot, parent taşıma, kapı ve erişim, bonus tavanı, yeterli/yetersiz para, çift satın alma, satış, undo/redo, cancel, migration.

PlayMode: touch/mouse, UI input engeli, pinch, editör aç/kapa, satın al → yerleştir → kaydet → yeniden yükle, karakter pathfinding, ofis değişimi, öğretici paneli, tüm menüler, eski gameplay regresyonu.

Her sprintte gerçek test çıktısı, önce/sonra ekranı, değişen dosyalar, açık riskler. Sprint numaraları mevcut roadmap’e göre eşlenir; tamamlanmış iş yeniden yapılmaz.

## 15 / Claude Code ana uygulama talimatı

Rol: Senior Unity Developer, UI/UX Designer, Technical Artist, Game Systems Architect ve QA Engineer. Bu dokümanın tüm bölümlerini gereksinim olarak oku; görseller konsept ve referanstır, çalışan kod yerine geçmez.

- İlk olarak AGENTS.md, README.md, DEVAM.md (varsa), sprint belgeleri, mevcut sahneler, prefablar, servisler ve save formatını incele. Git durumu, baseline build/test ve mevcut ekranları kaydet.

- Mevcut çalışan sistemleri, karakteri, assetleri, ekonomi ve kayıtları koru. Sıfırdan proje oluşturma; mock ile çalışan fonksiyon değiştirme.

- Önce yapay görünen düğmeleri ortak UI bileşenine taşı; ikon/etiket, durum, safe area, kontrast, tema ve erişilebilirlik. Ardından HUD ve navigasyon.

- Room Builder, Store ve Inventory’yi birlikte tasarla; transaction sınırlarını, parent-child, grid, A*, undo/redo ve persistence sözleşmelerini uygula.

- Mevcut yol haritasına A–G iş paketlerini eşleştir. Kapsam çakışması, eksik asset veya motor kısıtı varsa raporla. Onaylanmamış büyük mimari değişiklik yapma.

- Her aşamada EditMode/PlayMode testleri ve gerçek cihaz kontrolü. Başarısız veya çalıştırılmamış testleri açıkça belirt.

- Teslim: güncel Unity kaynak, prefab/sahneler, katalog, mimari belge, sprint roadmap, test çıktıları, ekran görüntüleri, performans raporu, changelog, build talimatı, AGENTS/DEVAM güncellemesi ve kalan riskler.

### Definition of Done

Tüm menüler işlevsel; oda açık ve okunur; satın alınan eşya kaybolmaz; grid serbest ve doğrulanır; parent/child birlikte taşınır; çalışanlar mobilyadan geçmez; istasyon üretime bağlı; edit iptali ve kayıt geri yükleme doğru; enerji/mood/gün takvimi yok; eski kayıtlar ve mekanikler korunur. Kanıt yoksa tamamlandı sayılmaz.
