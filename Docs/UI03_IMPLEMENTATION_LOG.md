# UI-03 — Implementation Log

2026-12-06. PC hâlâ erişilemez. Ana proje sprintleri (S12) değiştirilmedi.

## Yeni dosyalar
- `Core/Screens/Ui03Models.cs`: Candidate/Employee/ITalentService/TalentRules, LedgerEntry/IBankSource/Ledger, InboxMessage/IInboxService/InboxModel, CompanyOverview, SaveSummary/IMainMenuService
- `Runtime/Screens/IFUi03Windows.cs`: IFTalentWindow, IFBankWindow, IFInboxWindow, ICompanySource + IFCompanyWindow, IFSettingsWindow, IFMainMenu, `BindInboxBadge` uzantısı
- `Runtime/Demo/UI03DemoServices.cs`, `Runtime/Demo/UI03MainMenuDemo.cs`
- `Tests/EditMode/UI03ModelTests.cs` (8 test, dotnet + Unity), `Tests/EditMode/UI03ScreenTests.cs` (6 test, Unity)
- `DotnetHarness/StubCheck/`: Unity API stub'larıyla tüm UI kodunun tip denetimi

## Değişen dosyalar
- `IFMainHud.cs`: dişli ikonu Settings'i açıyor (kayıtlı değilse "coming soon" toast'ı).
- `IFOverlays.cs`: `style.display` karşılaştırması açık `.value` ile yapılıyor (stub denetiminde bulundu).
- `UI02DemoScreen.cs`: UI-03 uygulamaları kaydedildi; yayın sonrası Bank ve Company güncelleniyor.
- `UI01EditorTools.cs`: "UI-03 / Create Main Menu Demo Scene" menüsü.
- `IFScreens.uss`: UI-03 stilleri (yalnızca tema değişkenleri; `margin: auto` kullanılmadı).

## Bulunup düzeltilenler
- Demo'da Talent penceresi kurucuyu saymadığı için "2/5" gösterecekti, HUD ise "3/6". Sözleşme tanımlandı ve demo düzeltildi; bunu bir Unity testi kontrol ediyor.
- Stub tip denetimi: `StyleEnum<DisplayStyle>` ile enum karşılaştırması (2 yer).
