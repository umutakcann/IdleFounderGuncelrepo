# UI-02 — Ekranlar

UI-01 bileşenleriyle kuruldu. Tüm veriler adapter arayüzlerinden gelir; ekranlar ekonomi değeri hesaplamaz veya uydurmaz.
Dosyalar: `Runtime/Screens/`, mantık: `Core/Screens/ScreenModels.cs`.

## Ana HUD — `IFMainHud`
- Üst sol: `IFBrandCard` (logo, stüdyo adı, Lv., mor XP barı). XP, Reputation'dan ayrı tutulur.
- Üst sağ: `IFResourceBar` (Cash · Reputation · Fans · Team) + ayarlar ikonu (Painter2D ile çizilmiş dişli).
- Sol: `IFGoalsPanel` (en fazla 3 hedef, açık hedefler önce) ve `IFActiveProjectCard` (ilerleme, faz, kalan süre "~ 2h 18m"; CTA faza göre Continue/Publish/yok).
- Alt: `IFDock`. Cash burada tekrar edilmez.
- Sağ: pencere katmanı. Aynı anda tek uygulama penceresi açık. Pencereler ilk açılışta oluşturulup sonra yeniden kullanılır (lazy).
- `RegisterApp` ile kaydedilmeyen uygulamalar dock'ta "Coming soon" olarak görünür ve tıklanınca bilgi toast'ı çıkar.
- Mentor balonu ve modal/toast katmanları ofis etkileşimini engellemez (`PickingMode.Ignore`).
- **Görünür gün sayacı yok.** Kalan süre bir süre (duration) olarak gösterilir, takvim günü olarak değil.

## Studio IDE — `IFStudioIdeWindow` (`IStudioIdeService`)
- Kenar çubuğu: "New Game" aktif; My Games, Game Stats, Assets, Tools, Templates **Locked · Coming soon** olarak işaretli, tamamlanmış gibi gösterilmiyor.
- Form: Game Name (en fazla 30 karakter, sayaç), Genre/Topic/Platform/Size (kilitli seçenekler "· Lv. X" etiketiyle), Budget slider (servisin min/max/step değerine oturur).
- Tahmini süre ve beklenen inceleme puanı `Estimate()`'ten gelir; servis tahmin veremiyorsa "—" gösterilir.
- **Start Development** (turuncu): doğrulama geçene kadar disabled, eksik alan için açıklayıcı mesaj. Doğrulama sırası: aktif proje, isim, seçimler, kilit, bütçe aralığı, nakit.

## Shop / Office Store — `IFShopWindow` (`IShopService`)
- Kategoriler (seçili olan mor), tier filtresi (All/★ Basic/★★ Good/★★★ Premium), sıralama (Recommended, fiyat ↑/↓, isim).
- Kart: isim, yıldız, ilk 2 bonus, fiyat. Durumlar: alınabilir (turuncu fiyat), pahalı, seviye kilitli (Lv. rozeti), sahip olunan.
- Detay paneli: tüm bonuslar ve neden alınamadığı ("Need $1,000 more" / "Unlocks at Lv. 12"). **Buy for $X** → onay diyaloğu (Purchase turuncu, Cancel neutral) → `Buy()`.
- Fiyatlar ve bonuslar yalnızca servisten gelir.

## Game Released — `IFReleaseModal`
- Başlık, oyun adı şeridi (mor), inceleme puanı "8.6 / 10" ve yarım yıldızlı 5 yıldız, First 24h Sales, Revenue, New Fans, Reputation "+12 (66 → 78)".
- Reputation verisi yoksa "—". Mentor cümlesi gerçek puana göre seçilir: düşük puanlı bir oyuna "harika" denmez.
- **Continue** (turuncu). Scrim'e tıklayınca kapanmaz.

## Demo sahnesi
Menü: **Indie Founder 3D → UI-02 → Create Screens Demo Scene** → Play.
`Runtime/Demo/` altındaki servisler **yalnızca demo** içindir. Referans görsellerdeki sayıları kullanır, oyun dengesi değildir ve gerçek sahneye eklenmemelidir.
Demoda proje kartındaki CTA, yayın modalını göstermek için simüle edilmiş bir yayın tetikler.
