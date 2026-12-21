# Indie Founder

Mighthawk Studios'un stüdyo yönetimi ve oyun geliştirme simülasyonu.

**[Tarayıcıda oyna](https://indie-founder-studio-play.cgaler803.chatgpt.site/)** · [Unity ZIP](https://github.com/umutakcann/IdleFounderGuncelrepo/archive/refs/heads/main.zip) · [Oynanış ve test rehberi](Docs/CAREER_PLAYTEST_TR.md)

## İlk oyunun

Web sürümünde **Oyun → Bulut Bahçesi → Geliştirmeye başla** yolunu izle. Üretim sürerken hata düzelt veya geliştirici günlüğünü paylaş. Süre dolunca **Oyunu yayınla** ile geliri tahsil et. İlk ekipmanını ücretsiz seç ve stüdyoya yerleştir. Sonraki projende sürenin, puanın ya da hayran tahmininin nasıl değiştiğine bak.

**Ar-Ge** ile yeni türler açılır. İkinci yayından sonra **Ekip** üzerinden Ada'yı işe alabilirsin. Sonraki hedeflerin ofisi büyütmek, yayıncı tekliflerini değerlendirmek ve festivallere katılmak. Geliştirme süresi site kapalıyken de ilerler. Tarayıcıdaki oyun, aynı cihaz ve site adresinde otomatik kaydedilir. Aynı anda tek sekme kullan.

## Windows'ta Unity ile aç

1. ZIP'i **yeni ve boş bir klasöre** çıkar. Eski projene veya `Assets` içine çıkartma. Unity Hub'da **Projects → Add → Add project from disk** ile `BASLA.txt`, `Assets`, `Packages` ve `ProjectSettings` öğelerinin birlikte bulunduğu klasörü seç.
2. Hedef **Unity 6.3 LTS (6000.3.31f1)**. Hub gerekirse sürümü kurmanı ister. Daha yeni bir editörde açılmış eski klasörü bu sürüme düşürme. İlk içe aktarmanın bitmesini bekle.
3. Unity üst menüsünde **Indie Founder 3D → Play Main Menu Demo** komutuna tıkla. Bu komut `Assets/IndieFounder/UI01/Scenes/UI03_MainMenuDemo.unity` sahnesini gerektiğinde oluşturur, açar ve Play'i başlatır. Ayrı ayrı UI-01 ve UI-02 oluşturman gerekmez.
4. **Game** sekmesinde **New Company** ile kariyere gir. **Studio IDE** içinde adını yazdığın ilk oyunu **Start Development** ile başlat. **Contribute** her dokunuşta 3 saniye kazandırır. Hazır olunca yayınla. **Office** ve **Research** alttaki menüde.
5. Sonraki açılışta **Continue** ile devam et. Kayıt yoksa **Try sample career**, devam eden bir projeyle başlar ve örnek kariyeri kaydeder. Mevcut kaydı değiştiren yeni şirket için onay istenir.

İlk yüklemede bağımsız başlatıcı, kayıtlı sahnesi veya dolu derleme listesi olmayan temiz başlangıçta UI03'ü hazırlayıp ilk sahne olarak ekleyebilir. Çalışan oyunu görmek için **Play** gerekir. **Scene** sekmesindeki düzenleme görünümünde ofis bulunmaz. Ofis, menü ve HUD oyun çalışırken üretilir.

- **Untitled** görünüyorsa 3. adımdaki komutu kullan. **UI02_ScreensDemo** geçici bir deneme oturumudur. Ana menü ve kayıt için UI03'ü aç.
- Üst menü eksikse `Assets/IndieFounder/UI01/Editor/UI01EditorTools.cs` dosyasını ve **Window → General → Console** içindeki ilk kırmızı hatayı kontrol et.
- Sadece gökyüzü ve arayüz varsa etkin sahnede tek bir etkin **MainCamera** etiketli kamera ve desteklenen bir ışıklı shader gerektiğini kontrol et. Console'da `[Indie Founder]` uyarılarına bak.
- İlk denemede **Build And Run** gerekmez. Daha sonra PC derlemesi alırken **File → Build Profiles → Scene List** içinde UI03'ü ilk etkin sahne yap. Windows çıktısı için ayrı bir klasör seç. Bu sürümde hazır EXE veya APK yok.

![Genişletilmiş Unity ofisinin geometrik önizlemesi](Docs/Preview/UnityOffice.png)

*Unity ofisinin model verilerinden üretilen önizleme. Editor içindeki ışıklandırma ve son kadraj cihaz testinde kontrol edilecek.*

## Hangi sürümde ne var?

| | [Unity](Assets/IndieFounder/UI01) | [Web](StudioWeb) |
|---|---|---|
| Ofis | İzometrik 3D, 3 renk düzeni, doğu kanadı ve 3 ekipman konumu | Etkileşimli 3D, WebGL yoksa 2D görünüm, 2 genişletme ve dekor |
| Kariyer | Studio IDE, ekip, alışveriş, 6 araştırma, satış ve kasa hareketleri | 6 tür, 162 proje bileşimi, 7 teknoloji, ekip, kredi, anlaşmalar, hedefler ve festivaller |
| Kayıt | UI03 yerel demo kaydı, süre oyun açıkken ilerler | Tarayıcıya özel kayıt ve kapalıyken ilerleyen üretim |
| Dil | İngilizce arayüz | Türkçe arayüz |

İki prototip ayrı kayıt ve ekonomi kullanır. Web sürümü Three.js ile çalışır. Unity için bu depoya **yeni bir bağımsız başlangıç projesi** eklendi. Önceki S05 sahnesi, orijinal karakter ve özgün kayıt altyapısı bu arşivde bulunmuyor. Bu sürümde bunların üzerine yazılmaz. Unity Editor, Play Mode ve Android, iOS, Windows cihaz doğrulamaları bekliyor.

## Kaynaklar ve doğrulama

- [Kariyer ve ekran kontrolleri](Docs/CAREER_PLAYTEST_TR.md) demo kapsamını ve ilk denemede beklenen davranışları listeler.
- [Başka bir Unity projesine ilk kurulum](Tools/Integration/README_TR.md) yalnızca `Assets/IndieFounder/UI01` paketini aktarır. Bağımsız başlangıç betiği paketin dışındadır. Bu işlemi hiç açılmamış ayrı bir ZIP kopyasından yap.
- [Önceki Founder OS WebAssembly demosu](Tools/Web/README_TR.md) eski C# hizmetlerini çalıştırır. [Önceki sürüm belgeleri](Docs) geçmiş test ve tasarım kayıtlarıdır.
- [Indie-Founder](https://github.com/umutakcann/Indie-Founder) geçmişindeki `2ebeb1a` ve `d245369` bu deponun `main` geçmişine alınmıştır. Eski dallar `archive/indie-founder-main` ve `claude/ui-01-03` üzerinde korunur.

Depo kökünde .NET 8 SDK, Python 3.9+ ve Node.js 22.7+ ile çalıştır. `StubCheck`, Unity API'lerinin sadeleştirilmiş tanımlarıyla tür denetimi yapar. Gerçek kamera ve ağ geometrisi için Unity PlayMode testi gerekir.

```sh
dotnet test DotnetHarness/UI01.Harness.csproj
dotnet build DotnetHarness/StubCheck/StubCheck.csproj
python3 -B -m unittest discover -s Tools/Discovery
python3 -B -m unittest discover -s Tools/Integration
dotnet publish Tools/Web/Web.csproj -c Release
node Tools/Web/smoke.mjs Tools/Web/bin/Release/net8.0/publish/wwwroot
node Tools/Web/denge.mjs Tools/Web/bin/Release/net8.0/publish/wwwroot
python3 StudioWeb/build.py --check
npm ci --prefix StudioWeb --ignore-scripts
npm test --prefix StudioWeb
```

Web için `engine.js` oyun kurallarını, `ui.js` etkileşimleri, `room3d.js` ofisi üretir. Kaynak değişikliklerinin ardından `python3 StudioWeb/build.py` ile sayfayı yenile. Statik dağıtım için `StudioWeb/index.html` ve `StudioWeb/media/` birlikte gerekir. Font ve Three.js lisanslarını koru. Yerel deneme için `python3 -m http.server 5173 --bind 127.0.0.1 --directory StudioWeb` ile [yerel oyunu](http://127.0.0.1:5173/) aç.
