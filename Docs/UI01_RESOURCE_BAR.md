# UI-01 — Resource Bar

Sıra sabit: **Cash · Reputation · Fans · Team** (`HudPresenter.Order`). Bara başka bir değer eklenmez.

| Kaynak | Format | Kural |
|---|---|---|
| Cash | `$12,500`, `-$300`, `$1.25M`, `$3.4B` | 1M altında tam rakam. Kısaltmada aşağı yuvarlar (sahip olunandan fazla göstermez) |
| Reputation | `72` | 0–100 aralığına sıkıştırılır. XP ile karıştırılmaz (XP mor bar) |
| Fans | `14,320`, `1.2M` | sistem yoksa `—` gösterilir ve "unavailable" durumu verilir |
| Team | `3/6` | sayı ≥ 0, kapasite ≥ 1. Dolu olduğunda uyarı rengi |

Erişilebilir etiketler: "Reputation 72 of 100", "Team 3 of 6", "Fans unavailable".

## Veri akışı

```
IFGame (economy) ──NotifyChanged()──► DelegateHudSource (IHudDataSource)
                                          │ Read()
                                    HudBinder (LateUpdate: dirty ise oku; yoksa 0.25 sn'de bir yedek okuma)
                                          │ Push(snapshot)
                                    HudPresenter (değişmeyen değerlerde olay yok)
                                          │ ResourceChanged(resource, text, delta)
                                    IFResourceBar → IFResourceChip (600 ms yukarı/aşağı vurgusu)
```

- View yalnızca bir değer gerçekten değiştiğinde güncellenir, her karede rebuild yapılmaz.
- Aynı karedeki birden fazla ekonomi olayı tek UI güncellemesinde birleştirilir.
- Reduced Motion açıkken vurgu animasyonu kapatılır.

## Oyuna bağlama (PC bağlanınca yapılacak)

```csharp
// IndieFounder.ThreeD tarafında, HUD'u kuran yerde:
var src = new IndieFounder.UI01.DelegateHudSource(
    cash:         () => (long)game.S.cash,   // S.cash kayıtlarda görüldü
    reputation:   null,                      // TODO: alan bulunamadı — null bırak (HUD "—" gösterir)
    fans:         null,                      // TODO: alan bulunamadı
    teamCount:    () => 1,                   // TODO: çalışan sayısı
    teamCapacity: () => 1);                  // TODO: kapasite
var bar = new IndieFounder.UI01.IFResourceBar();
topBarContainer.Add(bar);
hudGameObject.AddComponent<IndieFounder.UI01.HudBinder>().Bind(src, bar);
// Ekonomi değiştiğinde (purchase, payout, hire, release, StartExpand ...):
src.NotifyChanged();
```

Gerçek alanlar bulunana kadar `reputation/fans` **null** kalmalı. Brief'teki örnek sayılar (72, 14,320) yalnızca gallery'de kullanılıyor.

## Kaldırılacaklar (mevcut HUD'da)

- Energy göstergesi/barı: `S.energy` save alanı kalabilir; yalnızca UI kaldırılır. `balance.json`'da `UseEnergy=false` önerilir (oyuncuyu bekleten enerji mekanizması kalmaz).
- Mood göstergesi.
- Görünür gün sayacı ("Day 12"). `S.playSeconds` gibi iç zaman alanları korunur.
- Dock/alt bardaki tekrar eden Cash.

Bu işlemler mevcut koda dokunmayı gerektirdiği için **yapılmadı**. Doğrulama için `ProjectUxml_HasNoEnergyMoodOrDayCounterElements` testi ve `Audit Legacy HUD` menüsü hazır.
