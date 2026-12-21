# UI-03 — Ekranlar

Dosyalar: `Runtime/Screens/IFUi03Windows.cs`, mantık: `Core/Screens/Ui03Models.cs`.
Yeni bir oyun mekaniği eklenmedi: kredi, ücretli hızlandırma veya enerji yok.

| Ekran | Servis | İçerik |
|---|---|---|
| **Talent** | `ITalentService` | Adaylar (beceriye göre sıralı, beceri barı, maaş). **Hire for $X** (turuncu) → onay → `Hire()`. Takım doluysa "Team is full. Expand your office…", nakit yetmiyorsa "Need $X more" yazar. Sağda takım listesi ve "Team 3/6" |
| **Bank** | `IBankSource` (salt okunur) | Cash, gelir, gider, net; kategoriye göre (en büyük gider önce); son işlemler (en yenisi önce) |
| **Inbox** | `IInboxService` | Önce okunmamışlar, sonra en yeniler. Tür etiketi (Info/Offer/Review/Warning) ve "New" yazısı, yani durum renkle birlikte metinle de belirtilir. Açılan mesaj okundu olarak işaretlenir. Dock rozeti okunmamış sayısını izler (`BindInboxBadge`), pencere kapalıyken de |
| **Company** | `ICompanySource` | Seviye, yayınlanan oyun sayısı, en iyi puan, toplam gelir ve dört HUD kaynağı. HUD ile aynı formatlama; eksik veri "—" |
| **Settings** | — | Low graphics ve Reduced motion. Cihazda saklanır, save'e dokunmaz. Dock'ta değil, dişli ikonundan açılır |
| **Ana menü** | `IMainMenuService` | Continue kartı (mor çerçeve: stüdyo adı, "Lv. 3 · $12,500"), **+ New Company** (turuncu), Settings (neutral). **Referans görseldeki "Day 12" gösterilmiyor** |

**Research** için tasarım ve sistem olmadığından dock'ta "Coming soon" olarak kaldı.

**Talent sözleşmesi:** `Employees` ve `TeamCapacity`, HUD'daki Team çipiyle aynı şekilde sayılmalı (kurucu dahil). Böylece iki ekran asla farklı sayı göstermez.

## Demo
- `Indie Founder 3D → UI-02 → Create Screens Demo Scene`: artık Talent, Bank, Inbox, Company ve Settings de çalışıyor.
- `Indie Founder 3D → UI-03 → Create Main Menu Demo Scene`: Continue veya New Company HUD demosunu açar.
- Demo servisleri (`Runtime/Demo/UI03DemoServices.cs`) yalnızca önizleme içindir.
