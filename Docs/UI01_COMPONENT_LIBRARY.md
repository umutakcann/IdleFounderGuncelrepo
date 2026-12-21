# UI-01 — Component Library

Konum: `Assets/IndieFounder/UI01/Runtime/Components/`. Tüm bileşenler Unity 6 `[UxmlElement]`, bu yüzden UI Builder'da ve UXML'de kullanılabilir.
Görünüm yalnızca `IFTheme.uss` ile belirlenir. Sınıflar yapı kurar, durum sınıflarını değiştirir ve olay yayar.

| Bileşen | Dosya | Not |
|---|---|---|
| IFButton | IFControls.cs | `Variant` (Primary/Secondary/Tertiary/Success/Warning/Danger/Gold), `State`, `Activated` olayı (disabled/locked/loading iken tetiklenmez) |
| IFIconButton | IFControls.cs | 56×56, erişilebilir adı `tooltip`/`name` içinde |
| IFPanel / IFCard | IFControls.cs | cam panel / opak kart |
| IFBadge | IFControls.cs | sayı, 0 iken gizli, 99+ |
| IFProgressBar | IFControls.cs | 0..1, `Xp=true` → mor |
| IFTooltip | IFControls.cs | `ShowAt(pos, text)` |
| IFMentorBubble | IFControls.cs | avatar + "Mentor" etiketi + mesaj. Kök `PickingMode.Ignore`, ofis etkileşimini kapatmaz |
| IFResourceChip / IFResourceBar | IFHud.cs | bkz. UI01_RESOURCE_BAR.md |
| IFAppTile / IFDock | IFHud.cs | Founder OS dock, seçili = mor |
| IFModal | IFOverlays.cs | scrim + kutu, host başına tek modal |
| IFConfirmationDialog | IFOverlays.cs | Confirm (turuncu) + Cancel (neutral), scrim'e tıklayınca kapanmaz |
| IFToast / IFToastHost | IFOverlays.cs | havuzlu (pooling), en fazla 3 görünür, metin öneki (Error:/Warning:) |

## Durumlar

`ControlState` bayrakları: Default, Hover, Pressed, Selected, Focused, Disabled, Locked, Loading, Error.
USS'te `:hover/:active/:focus/:disabled` sözde sınıfları ve `.is-*` sınıflarıyla karşılanır (gallery'de zorla gösterilir).

- Disabled/Locked: arka plan Surface Secondary, metin Text Secondary (kontrast 9.61:1). CTA rengi soluklaştırılmaz.
- Locked: metne "· Locked" eklenir. Loading: "…" eklenir. Durum renkle birlikte metinle de belirtilir.

## Component Gallery

Menü: **Indie Founder 3D → UI-01 → Create Component Gallery Scene**.
Oluşturulan sahne: `Assets/IndieFounder/UI01/Scenes/UI01_ComponentGallery.unity`. Play'e basınca tüm varyant ve durumlar görünür.
Gallery yalnızca örnek sayılar kullanır, save dosyasına dokunmaz.

## Servisler

- `IFTheme.Apply(root)`: stylesheet ve `.if-root` sınıfını ekler.
- `IFQuality`: LowQuality (opak paneller) ve ReducedMotion. PlayerPrefs'te saklanır, save dosyasını değiştirmez.
- `IFSafeArea`: `Screen.safeArea`'yı panel birimine çevirip `if-safe-area` elemanına padding uygular. Yalnızca değişiklikte çalışır.
- `HudBinder` + `DelegateHudSource`: HUD veri bağlantısı.
