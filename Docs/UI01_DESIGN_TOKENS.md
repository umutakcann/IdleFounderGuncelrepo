# UI-01 — Design Tokens (v1.1)

Tek kaynak: `Assets/IndieFounder/UI01/Core/DesignTokens.cs` (C#) ve `Resources/UI01/IFTheme.uss` (USS değişkenleri).
`DesignTokenTests.UssVariables_MatchCSharpTokens` iki dosya ayrıştığında başarısız olur.
`Uss_HasNoRawHexOutsideRoot` testi de bileşen kurallarında ham hex kullanılmasını engeller.

## Renk

| Token | USS değişkeni | HEX |
|---|---|---|
| Background | `--if-color-background` | #0B0F1A |
| Surface | `--if-color-surface` | #141B2B |
| Surface Secondary | `--if-color-surface-secondary` | #1E2A45 |
| Glass | `--if-color-glass` | #2A3352 |
| Panel | `--if-color-panel` | #242C46 |
| Brand Purple | `--if-color-brand-purple` | #6C5CE7 |
| Primary CTA | `--if-color-primary-cta` | #FFB347 |
| Success | `--if-color-success` | #16A34A |
| Warning | `--if-color-warning` | #F59E0B |
| Danger | `--if-color-danger` | #B91C1C |
| Error Indicator | `--if-color-error-indicator` | #EF4444 |
| Gold | `--if-color-gold` | #FACC15 |
| Text Primary | `--if-color-text-primary` | #F8FAFC |
| Text Secondary | `--if-color-text-secondary` | #CBD5E1 |
| Neutral | `--if-color-neutral` | #334155 |

Türetilmiş değerler (yalnızca `:root` içinde): `--if-color-glass-translucent` rgba(42,51,82,.82), `--if-color-scrim`, `--if-color-focus-ring`, hover/pressed overlay.

## Kullanım kuralları

- **Turuncu (Primary)**: Start, New Company, Publish, Hire, Purchase, Confirm Upgrade → `ButtonVariant.Primary`
- **Mor (Secondary)**: marka, seçili sekme/dock, XP bar, focus, ikincil özellik aksiyonları → `ButtonVariant.Secondary`, `.is-selected`, `IFProgressBar.Xp`
- **Neutral (Tertiary)**: Settings, Details, Back, Cancel → `ButtonVariant.Tertiary`
- Her ekranda tek baskın CTA.

## Tipografi (2532×1170 referans)

| Token | Boyut | Ağırlık | Font dosyası |
|---|---|---|---|
| H1 | 48 | 700 | Inter-Bold |
| H2 | 36 | 700 | Inter-Bold |
| H3 | 28 | 600 | Inter-SemiBold |
| Body | 22 | 400 | Inter-Regular |
| Body Small | 20 | 400 | Inter-Regular |
| Caption | 18 | 500 | Inter-Medium |
| Resource Number | 24 | 600 | IBM Plex Mono SemiBold |

Fontlar `Assets/IndieFounder/UI01/Fonts/` klasöründe, SIL OFL 1.1 lisanslarıyla birlikte (`OFL_Inter.txt`, `OFL_IBMPlexMono.txt`).
Kaynak npm paketleri `inter-ui@4.1.1` ve `@ibm/plex-mono@2.5.0`. WOFF/WOFF2 dosyaları fontTools ile glif değiştirilmeden TTF'e çevrildi.
Türkçe karakterler (çğıöşü ÇĞİÖŞÜ) ve `$ € — … ·` glifleri doğrulandı.
Ağırlıklar ayrı dosyalarla sağlanıyor, Unity'nin yapay bold'u kullanılmıyor.

## Şekil, boşluk ve efekt

Radius: chip 12 · button 14 · card 16 · panel 20 · modal 24.
Spacing: `--if-space-1..8` = 4, 8, 12, 16, 20, 24, 32, 40.
Minimum dokunma alanı: `--if-touch-min` 48.

**Blur:** UI Toolkit'te çalışma zamanı backdrop blur yok. Cam görünümü yarı saydam panel (%82) ile veriliyor.
Gerçek blur gerekirse URP render feature ile yapılmalı (UI-02 kararı). Düşük kalitede `.if-quality-low` opak panele geçer.

**Shadow:** UI Toolkit `box-shadow` desteklemiyor. 0/8/24 %35 gölge için 9-slice gölge sprite'ı gerekiyor (UI-02 açık işi).

**PanelSettings:** `Resources/UI01/IFPanelSettings.asset` (menüyle oluşturulur): Scale With Screen Size, 2532×1170, match 0.5.

Light theme kapsam dışı.
