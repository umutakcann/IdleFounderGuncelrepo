# UI-02 — Open Risks

| # | Risk | Önerilen adım |
|---|---|---|
| 1 | UI-01 + UI-02 kodu Unity'de hiç derlenmedi (23 dosya). Kod okunurken 3 gerçek hata bulunup düzeltildi; derlemede başka hata çıkması olası | PC'de ilk iş: derle, 14 Unity testini ve 78 Core testini çalıştır |
| 2 | Gerçek servisler yok: oyunun mağaza verisi (`Furniture3D`, `balance.json`), proje başlatma ve yayın sonucu API'leri bilinmiyor | `IStudioIdeService`, `IShopService` ve sonuç `ReleaseResult` için IFGame tarafında adapter yaz |
| 3 | Mevcut S12 Shop v2 ile yeni `IFShopWindow` çakışır | Hangisinin kalacağına karar verin. Öneri: S12 mantığını `IShopService` olarak sarmak, görünümü IFShopWindow'a taşımak |
| 4 | Layout yalnızca USS yüzdeleri/min-max değerleriyle tasarlandı; 1792×828'de pencere + sol kolon sığmayabilir | Device Simulator'da kontrol. Gerekirse dar ekranda sol kolonu pencere açıkken gizleyin |
| 5 | Dropdown popup'ı (UI Toolkit) temanın dışında kalabilir | `.unity-base-dropdown` stillerini UI-03'te ekleyin |
| 6 | Demo servislerinin yanlışlıkla oyuna eklenmesi | `IndieFounder.UI01.Demo` namespace'i; gerçek sahnede kullanılmamalı |
| 7 | İkonlar renkli yer tutucu (logo, chip, dock, kart görselleri) | Art: ikon seti ve ürün görselleri. `SetIcon`/`SetThumbnail` hazır |
