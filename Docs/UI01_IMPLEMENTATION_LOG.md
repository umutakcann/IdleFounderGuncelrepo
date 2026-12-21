# UI-01 — Implementation Log

Ana proje sprint numaralandırması (S12, v0.12.0) değiştirilmedi. UI-01 bağımsız bir iş paketi.

## Bağlam

- 2026-12-03: UI-01 brief'i alındı. Oturuma proje bağlı değildi.
- 2026-12-06: PC (UmutPC) erişilemez durumda; Remote Control klasörü bulut oturumlarına sunulmuyor. Kullanıcı kararıyla geliştirme burada, projeye eklenecek bağımsız bir paket olarak yapıldı.
- Proje bilgileri diğer Claude Code oturumunun kayıtlarından alındı (bkz. UI01_PROJECT_AUDIT.md).

## Oluşturulan dosyalar

```
Assets/IndieFounder/UI01/
  Core/                         (UnityEngine bağımlılığı yok — noEngineReferences)
    DesignTokens.cs             renk, tipografi, şekil, spacing token'ları
    ColorMath.cs                WCAG kontrast, kompozit, mix
    ButtonStyles.cs             buton rolleri, 9 durum, etkileşim kuralı
    HudModel.cs                 ResourceSnapshot, IHudDataSource, HudFormat, HudPresenter, RemovedHudPolicy
    Navigation.cs               FounderNavigation (tek pencere), SafeAreaMath
    IndieFounder.UI01.Core.asmdef
  Runtime/
    Components/IFControls.cs    IFButton, IFIconButton, IFPanel, IFCard, IFBadge, IFProgressBar, IFTooltip, IFMentorBubble
    Components/IFHud.cs         IFResourceChip, IFResourceBar, IFAppTile, IFDock
    Components/IFOverlays.cs    IFModal, IFConfirmationDialog, IFToast, IFToastHost
    IFRuntime.cs                IFTheme, IFQuality, DelegateHudSource, HudBinder, IFSafeArea
    IFComponentGallery.cs       component gallery
    IndieFounder.UI01.Runtime.asmdef
  Resources/UI01/IFTheme.uss    tema
  Fonts/                        Inter (4 ağırlık), IBM Plex Mono (2 ağırlık), OFL lisansları
  Editor/UI01EditorTools.cs     PanelSettings, gallery sahnesi oluşturma, legacy HUD taraması
  Tests/EditMode/               UI01CoreTests.cs (49), UI01ComponentTests.cs (9, Unity)
DotnetHarness/                  Unity dışı test projesi
Docs/                           UI01_*.md, UI02_HANDOVER.md
```

**Değiştirilen mevcut proje dosyası: yok** (proje erişilebilir değildi).

## Teknik kararlar

1. **UI Toolkit'te kalındı.** Proje zaten UI Toolkit kullanıyor; teknoloji değişikliği gerekçesiz olurdu.
2. **Core katmanı motordan bağımsız.** Format, kontrast, navigasyon ve safe-area mantığı Unity olmadan test edilebiliyor. Bu testler Unity Test Runner'da da aynen çalışır.
3. **Tema USS değişkenleriyle.** UI Toolkit'te ScriptableObject tema yerine USS custom property doğal yöntem. C# token'larıyla eşleşme testle korunuyor.
4. **HUD adapter ile bağlanıyor.** UI01 assembly'si `IFGame`'e referans vermiyor (Assembly-CSharp'a bağımlılık olmuyor). Oyun tarafı `DelegateHudSource` ile bağlanıyor.
5. **Event-driven + yedek okuma.** Oyunda henüz olay yoksa 0.25 sn'de bir okuma yapılıyor (her karede değil). View yalnızca değer değişince güncelleniyor.
6. **Eksik veri = "—".** Reputation/Fans sistemi yoksa sahte değer gösterilmiyor.
7. **Ayarlar PlayerPrefs'te.** LowQuality/ReducedMotion save formatını değiştirmiyor.
8. **Font ağırlıkları ayrı dosyalarla.** Yapay bold kullanılmıyor.
9. **Disabled butonlar** CTA rengini soluklaştırmak yerine neutral yüzey kullanıyor; bu kontrastı koruyor.

## Kurulum (PC'de)

1. `Assets/IndieFounder/UI01` klasörünü projenin `Assets/IndieFounder/` altına kopyalayın. Unity `.meta` dosyalarını üretir.
2. Console'da hata olmadığını kontrol edin.
3. `Indie Founder 3D → UI-01 → Create Component Gallery Scene` → Play.
4. `Window → General → Test Runner → EditMode` → `IndieFounder.UI01.Tests.EditMode` testlerini çalıştırın.
5. `Indie Founder 3D → UI-01 → Audit Legacy HUD` raporunu inceleyin.
6. UI01_RESOURCE_BAR.md'deki bağlama kodunu uygulayın.
