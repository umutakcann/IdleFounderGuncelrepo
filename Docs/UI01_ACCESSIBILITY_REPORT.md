# UI-01 — Accessibility Report (WCAG AA)

Hesaplama: WCAG 2.x relative luminance. Kod: `Core/ColorMath.cs`, testler: `ContrastTests`.
Hedef: normal metin ≥ 4.5:1, büyük metin ve UI kenarlıkları ≥ 3:1.

## Brief'teki düz renk çiftleri (otomatik testle doğrulandı)

| Stil | Arka plan | Metin | Oran | Sonuç |
|---|---|---|---|---|
| Primary | #FFB347 | #0B0F1A | 10.74 | ✅ |
| Secondary | #6C5CE7 | #FFFFFF | 4.86 | ✅ (sınıra yakın) |
| Tertiary | #334155 | #FFFFFF | 10.35 | ✅ |
| Success | #16A34A | #0B0F1A | 5.81 | ✅ |
| Warning | #F59E0B | #0B0F1A | 8.91 | ✅ |
| Danger | #B91C1C | #FFFFFF | 6.47 | ✅ |
| Gold | #FACC15 | #0B0F1A | 12.49 | ✅ |

Brief'teki yedi oran da bağımsız hesaplamayla birebir eşleşti.

## Ek kombinasyonlar

| Kullanım | Oran | Sonuç |
|---|---|---|
| Disabled/Locked buton: Text Secondary / Surface Secondary | 9.61 | ✅ |
| Text Primary / Surface | 16.43 | ✅ |
| Text Secondary / Surface | 11.58 | ✅ |
| Text Primary / Panel | 13.17 | ✅ |
| Text Secondary / Panel | 9.28 | ✅ |
| Seçili dock etiketi: White / Brand Purple | 4.86 | ✅ (Text Primary #F8FAFC olsaydı 4.64 olurdu; bu yüzden saf beyaz kullanıldı) |
| Team dolu: Warning / Surface | 8.01 | ✅ |
| Badge: White / Danger | 6.47 | ✅ |
| Text Secondary / Neutral | 6.97 | ✅ |
| **Error Indicator / Surface** | **4.57** | ⚠️ sınırda. Yalnızca kenarlık ve ikon olarak kullanılıyor (≥3:1 yeterli). Metin rengi olarak kullanılmamalı |
| White / Success (eski yeşil buton) | 3.30 | ❌ kullanılmıyor. Success butonunda koyu metin var (test ediliyor) |
| White / Error Indicator (eski açık kırmızı) | 3.76 | ❌ kullanılmıyor |

## Cam yüzeyler (hesaplanan kompozit)

Panel rengi: rgba(42,51,82,0.82). Arkasındaki en kötü üç fon için:

| Arkadaki fon | Text Primary | Text Secondary |
|---|---|---|
| #0B0F1A (koyu) | 13.05 | 9.20 |
| #FFB347 (sıcak lamba ışığı) | 8.22 | 5.80 |
| #FFFFFF (en kötü durum) | 6.76 | 4.76 |

Panel opaklığı %82'nin altına düşürülürse Text Secondary beyaz fon üzerinde AA'nın altına iner. Bu sınır testle korunuyor.

**Doğrulanmadı:** ofis sahnesinin gerçek render'ı üzerinde, hover/pressed geçişlerinde ve bloom açıkken piksel ölçümü yapılmadı. Bunun için Unity'de ekran görüntüsü gerekiyor (UI-02 / PC bağlantısı).

## Renk dışı ipuçları

- Locked → "· Locked" metni, Loading → "…", Coming soon → "Coming soon" etiketi.
- Toast: "Error:" / "Warning:" öneki.
- Kaynak değişimi: sayı değişir, renkli kenarlık yalnızca ek ipucu.
- Eksik veri: "—" ve "Not available yet" tooltip'i.

## Diğer

- Dokunma alanı: buton ve chip için min 48, ikon butonu için 56, dock tile için 120×88.
- Focus: mor 3px kenarlık (`:focus`). Dock tile'ları `focusable` ve `NavigationSubmitEvent` destekliyor (klavye/gamepad).
- Reduced Motion: `.if-reduced-motion` geçişleri ve ölçek animasyonlarını kapatır.
