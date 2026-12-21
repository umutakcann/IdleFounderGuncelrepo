# UI-03 Handover

Otomatik geçiş yapılmadı. Önce UI-01 ve UI-02'nin PC'de kapatılması gerekiyor (iki checklist'teki ❌ maddeleri).

## Sıradaki adımlar (PC bağlanınca, öncelik sırasıyla)
1. Paketi kopyala → derle → 78 + 14 testi çalıştır.
2. Adapter'lar: `DelegateHudSource` (S.cash …), `IStudioIdeService` (proje başlatma), `IShopService` (S12 Shop v2 verisi), yayın sonucu → `ReleaseResult`.
3. Mevcut HUD'u `IFMainHud` ile değiştir. Energy/Mood/gün göstergelerini ve dock'taki Cash'i kaldır.
4. Üç çözünürlükte ekran görüntüleri ve before/after.
5. Tutorial (ref. görsel 4: "Open the Studio IDE" adımı, dock'u işaret eden mentor) mevcut tutorial koduna bağlanmalı. `IFMentorBubble` ve `Navigation.Changed` olayı hazır.

## UI-03 adayları
- Talent (işe alım: Hire turuncu, Team kapasitesi HUD'a), Bank, Inbox (badge), Company, Research ekranları.
- Settings: Low quality ve Reduced motion anahtarları (`IFQuality` hazır).
- Ana menü (ref. görsel 5): Continue / New Company (turuncu) / Settings (neutral). **Görsel 5'teki "Day 12" gösterilmeyecek** (ürün kararı); yerine stüdyo adı ve Cash kullanılabilir.
- Dropdown popup teması, ikon seti, gölge sprite'ı.
