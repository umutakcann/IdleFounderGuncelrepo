# UI-01 — Open Risks

| # | Risk | Etki | Önerilen adım |
|---|---|---|---|
| 1 | Runtime/Editor kodu Unity'de hiç derlenmedi. API farkları olabilir (ör. `PanelSettings.match`, `[UxmlAttribute]` ile enum, `NavigationSubmitEvent`) | Derleme hatası | PC'de ilk iş: paketi kopyala, Console'u temizle, hataları düzelt |
| 2 | Reputation, Fans ve Team alanları projede görülmedi | HUD'da "—" görünür | IFGame/S modelini incele. Alan yoksa domain işi olarak planla, uydurma değer gösterme |
| 3 | Energy kodu (`S.energy`, `D.UseEnergy`, dinlenme/yüzme) çalışıyor | Ürün kararı §4 ile çelişki | UI'ı kaldır, `UseEnergy=false`. Save alanını tut. Mekaniği kaldırmak ayrı bir oyun tasarımı işi |
| 4 | Mevcut `FounderOS.uss` ile yeni `IFTheme.uss` çakışabilir (aynı sınıf adları, farklı renkler) | Görsel tutarsızlık | Yeni sınıflar `if-` önekli. Geçişte FounderOS.uss renklerini `var(--if-color-*)`'a taşı |
| 5 | Backdrop blur ve box-shadow UI Toolkit'te yok | Referans görsellerdeki cam/gölge birebir olmaz | Yarı saydam panel kullanıldı. Gölge için 9-slice sprite veya URP blur (performans ölçümüyle) |
| 6 | Fontlar WOFF→TTF çevrildi; IBM Plex'in "Reserved Font Name" maddesi var | Lisans | Glifler değişmedi ve font adı korundu. OFL FAQ'e göre format dönüşümü genelde değişiklik sayılmaz. İstenirse resmi TTF'lerle değiştirin |
| 7 | `IFSafeArea.Update` her karede `Screen.safeArea` okuyor (yalnızca değişiklikte uyguluyor) | İhmal edilebilir maliyet | Gerekirse orientation olayına bağlayın |
| 8 | Eski/çakışan iki Claude oturumu aynı projeyi değiştirebilir | Merge çakışması | UI-01'i ayrı bir branch'te (`ui-01-design-system`) entegre edin |
| 9 | Performans hedefi (30/60 FPS) ölçülmedi | — | Cihazda Profiler ölçümü yapılmadan başarılı raporlanmamalı |
| 10 | iOS build 442 uyarı veriyor (mevcut durum) | UI-01 yeni uyarı ekleyebilir | Entegrasyon sonrası uyarı sayısını karşılaştırın |

## Doğrulanmamış işler

Unity derlemesi, 9 Unity EditMode testi, gallery sahnesi, üç çözünürlükte layout, safe area'nın cihazda kontrolü, save/load, tutorial, ilk proje/yayınlama regression'ı, console error kontrolü, before/after görüntüleri, gerçek render üzerinde kontrast.
