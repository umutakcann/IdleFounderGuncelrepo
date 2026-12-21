# UI-02 — Implementation Log

2026-12-06. PC hâlâ erişilemez durumda. UI-01 ile aynı şekilde, projeye eklenecek paket olarak geliştirildi. Ana proje sprintleri (S12) değiştirilmedi.

## Yeni dosyalar
```
Core/Screens/ScreenModels.cs           UiFormat, StudioProfile, GoalItem/GoalList, ActiveProject,
                                       GamePlanDraft/PlanValidator/IStudioIdeService, ShopItem/ShopCatalog/IShopService,
                                       ReleaseResult/MentorLines
Runtime/Screens/IFMainHud.cs           IFWindow, IFBrandCard, IFGoalsPanel, IFActiveProjectCard, IFMainHud (+ IProfileSource, IGoalsSource, IActiveProjectSource)
Runtime/Screens/IFVectorIcon.cs        dişli/kapat/onay vektör ikonları (Inter'de bu glifler yok)
Runtime/Screens/IFStudioIdeWindow.cs   New Game Planner
Runtime/Screens/IFShopWindow.cs        IFShopItemCard, IFShopWindow
Runtime/Screens/IFReleaseModal.cs      Game Released modalı
Runtime/Demo/UI02DemoServices.cs       DEMO servisleri
Runtime/Demo/UI02DemoScreen.cs         demo sahnesi kurucusu
Resources/UI01/IFScreens.uss           ekran stilleri (yalnızca tema değişkenleri)
Tests/EditMode/UI02ScreenModelTests.cs 28 test (dotnet + Unity)
Tests/EditMode/UI02ScreenTests.cs      5 test (yalnızca Unity)
```
## Değişen dosyalar
- `Runtime/IFRuntime.cs`: `IFTheme.Apply` artık `IFScreens.uss`'i de yüklüyor.
- `Editor/UI01EditorTools.cs`: "UI-02 / Create Screens Demo Scene" menüsü.
- `Tests/EditMode/UI01CoreTests.cs`: `ScreensUss_UsesOnlyThemeVariables` testi.
- `DotnetHarness/UI01.Harness.csproj`: yeni test dosyası eklendi.

## Kararlar
1. Ekran mantığı (doğrulama, filtre, format, metin) Core'da tutuldu ve Unity olmadan test edildi.
2. Her ekran bir servis arayüzüne bağlanıyor. Oyunun gerçek sistemleri (IFGame, Balance, Furniture3D) bu arayüzleri uygulayacak.
3. Uygulanmamış alt bölümler (IDE kenar çubuğu, kayıtsız dock uygulamaları) açıkça Locked/Coming soon olarak gösteriliyor.
4. Satın alma, onay diyaloğu olmadan yapılmıyor. Scrim'e tıklamak yanlışlıkla satın almayı veya kapatmayı tetiklemiyor.
5. Mentor metni sonuçla tutarlı seçiliyor.

## Kodu okurken bulunup düzeltilen hatalar
- `Dictionary<ItemTier?, …>` "All" filtresi için null anahtar kullanıyordu; bu çalışma anında `ArgumentNullException` atardı. `int` anahtara geçildi.
- `TextField.value` panelsiz durumda değişim olayı göndermiyor; test için `SetName` API'si eklendi.
- Inter'de bulunmayan `✕` ve `⚙` glifleri vektör ikonlarla değiştirildi. Kullanılan diğer semboller (✓ ★ ☆ ½ → – — … ·) fontta doğrulandı.
