# UI-01 — Test Report

## Çalıştırılan testler

**Ortam:** bulut Linux container, .NET 8 SDK, NUnit 3.14, `DotnetHarness/UI01.Harness.csproj`.
Bu proje, Unity'nin derleyeceği `Core/*.cs` ve `Tests/EditMode/UI01CoreTests.cs` dosyalarını birebir derler (`TreatWarningsAsErrors`).

```
cd DotnetHarness && dotnet test
Passed!  - Failed: 0, Passed: 49, Skipped: 0, Total: 49
```

| Grup | Test sayısı | Doğrulanan davranış |
|---|---|---|
| ContrastTests | 12 | brief'teki 7 çift (oran + AA), tüm buton varyantları, disabled buton, eski yeşil/kırmızı üzerinde beyazın reddedilmesi, cam kompozit, hex parse |
| DesignTokenTests | 3 | USS ↔ C# token eşleşmesi, bileşen kurallarında ham hex olmaması, tipografi/spacing değerleri |
| ResourceFormatTests | 16 | Cash formatı (8 vaka), Fans ve eksik sistem, Reputation 0–100 sınırı (5 vaka), Team gösterimi ve hatalı giriş, Reputation ≠ XP etiketi |
| HudPresenterTests | 6 | tam olarak 4 kaynak ve sıra, değişmeyen değerde olay olmaması, ekonomi değişiminin HUD'a delta ile yansıması, kapasite değişimi, dinleyicinin yeni snapshot'ı görmesi, eksik Fans = "—" |
| RemovedHudPolicyTests | 2 | Energy/Mood/Day sayacının tespiti ("Today", "Daily goal" yanlış pozitif vermiyor) |
| NavigationTests | 4 | tek pencere + seçili durum, toggle ile kapatma, Locked/Coming Soon, 8 dock uygulaması ve etiketleri |
| ButtonStateTests | 3 | disabled/locked/loading tıklanamaz, Primary turuncu / Secondary mor / Tertiary neutral, her durumun USS sınıfı |
| SafeAreaTests | 3 | iPhone 11 yatay notch/home indicator, PC (inset yok) + panel birimi dönüşümü, scale-with-screen-size |

**Testlerin hata yakalayabildiği kontrol edildi:** USS'te Gold rengi kasıtlı olarak `#FACC16` yapıldığında `UssVariables_MatchCSharpTokens` testi başarısız oldu (48'de 1 hata); değer geri alındı.
Çalışma sırasında `HudPresenter`'da gerçek bir hata bulundu: olaylar yeni snapshot kaydedilmeden tetikleniyordu. Hata düzeltildi ve `Listeners_SeeNewSnapshotAsCurrent` testi eklendi.

**Sözdizimi:** Roslyn ile 13 C# dosyasının tamamı ayrıştırıldı, hata çıkmadı. Bu yalnızca sözdizimi kontrolüdür; Unity API'lerine karşı tip denetimi değildir.

## Yazılan ama ÇALIŞTIRILMAMIŞ testler (Unity gerekli)

`Tests/EditMode/UI01ComponentTests.cs`: 9 test.
- ResourceBar_HasExactlyFourChips_InOrder, ResourceBar_ReflectsEconomyChanges
- Gallery_ContainsNoEnergyMoodOrDayElements, Gallery_ShowsCashOnlyInResourceBars
- Dock_SelectedTileIsTheOpenApp, ButtonDisabledState_DisablesAndIsNotInteractable
- ThemeStylesheet_LoadsFromResources, ProjectUxml_HasNoEnergyMoodOrDayCounterElements
- ToastHost_ReusesPooledElements

Ayrıca Unity Test Runner'da yukarıdaki 49 Core testi de tekrar koşmalı (aynı dosya).

## Brief §18 senaryolarına göre durum

| # | Senaryo | Durum |
|---|---|---|
| 1 | Resource formatlama | ✅ çalıştı |
| 2 | Reputation sınırı | ✅ çalıştı |
| 3 | Team kapasite | ✅ çalıştı |
| 4 | Economy → HUD | ✅ presenter seviyesinde çalıştı. View seviyesi yazıldı, çalıştırılmadı. Gerçek IFGame bağlantısı yok |
| 5 | Energy/Mood/Day yok | ✅ policy + gallery. Mevcut proje UXML taraması yazıldı, çalıştırılmadı |
| 6 | Navigation selected | ✅ model çalıştı. Dock view testi çalıştırılmadı |
| 7 | Button disabled | ✅ model çalıştı. View testi çalıştırılmadı |
| 8 | Kontrast | ✅ çalıştı |
| 9 | Safe Area | ✅ matematik çalıştı. Cihazda doğrulanmadı |
| 10 | Save/load uyumu | ❌ yapılmadı. UI-01 save koduna dokunmuyor (yalnızca PlayerPrefs'e 2 UI tercihi yazıyor), ama mevcut projede regression koşulmadı |
| 11 | Tutorial etkileşimi | ❌ yapılmadı (tutorial koduna erişim yok) |
| 12 | İlk proje başlat/yayınla regression | ❌ yapılmadı |

**Unity compilation: ÇALIŞTIRILMADI.**
