# UI-02 — Test Report

## Çalıştırılan (bulut, .NET 8 + NUnit)
```
cd DotnetHarness && dotnet test
Passed!  - Failed: 0, Passed: 78, Skipped: 0, Total: 78
```
UI-01'den gelen 49 test + 1 yeni USS testi + 28 UI-02 ekran mantığı testi:

| Grup | Sayı | Doğrulanan |
|---|---|---|
| UiFormatTests | 8 | süre formatı (7 vaka: s/m/h/d), işaretli sayı/cash, ilerleme, yüzde |
| ProfileAndGoalTests | 3 | XP metni ve sınırı, hedef paneli sırası (açık hedefler önce, en fazla 3), proje CTA'sı ve süre metninde gün sayacı olmaması |
| PlannerTests | 8 | geçerli taslak, her eksik alan, kilitli seçenek, bütçe aralığı, nakit yetersizliği, aktif proje, her hatanın mesajı, bütçenin adıma oturması (4 vaka), sayaç/tahmin metni |
| ShopTests | 3 | kategori+tier filtresi ve 4 sıralama, uygunluk önceliği (sahip → seviye → nakit), CTA/neden/bonus/yıldız metinleri |
| ReleaseTests | 6 | özet metinleri, eksik reputation = "—", puan sınırı, mentor tonunun gerçek puanla eşleşmesi (4 vaka) |
| DesignTokenTests (+1) | 4 | `IFScreens.uss`'te ham renk yok ve kullanılan tüm değişkenler temada tanımlı |

**Testlerin hata yakalayabildiği kontrol edildi:** `IFScreens.uss`'e tanımsız `--if-color-nope` eklendiğinde yeni test başarısız oldu; değişiklik geri alındı.
**Sözdizimi:** 23 C# dosyası Roslyn ile ayrıştırıldı, hata çıkmadı. Bu Unity API'lerine karşı tip denetimi değildir.

## Yazılan ama ÇALIŞTIRILMAMIŞ (Unity gerekli)
UI-01'den 9 test + `UI02ScreenTests` 5 test = **14 Unity EditMode testi**:
- MainHud_HasFourResourcesAndNoEnergyMoodDay
- UnregisteredApps_AreComingSoon_RegisteredOpenLazily
- Planner_StartDisabledUntilValid_ThenStartsAndSpendsBudget
- Shop_TierFilterAndAvailabilityStates
- ReleaseModal_ShowsResultNumbers

**Unity compilation: ÇALIŞTIRILMADI. Ekran görüntüsü yok. Gerçek oyun servislerine bağlanmadı.**
