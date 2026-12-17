# Indie Founder

Mighthawk Studios'un oyun geliştirme ve stüdyo yönetimi simülasyonu. Güncel çalışmalar bu deponun `main` dalında sürüyor.

## Unity arayüzü

[Assets/IndieFounder/UI01](Assets/IndieFounder/UI01) altında Founder OS, ana menü, stüdyo, mağaza, yayın sonuçları ve şirket yönetimi için Unity UI Toolkit bileşenleri bulunur. UI-INT güncellemesi güvenli ekran alanını, kaynak çubuğunun veri bağlantısını ve demoların ortak oturumunu ekler. Demo verileri gerçek oyuncu kayıtlarından ayrıdır.

**Entegrasyon durumu** — Hedef Unity 6.3 LTS. Burada özgün 3B sahne, karakter, `Packages/manifest.json` ve `ProjectSettings/ProjectVersion.txt` bulunmuyor. Bu aşamada depo, var olan Unity projesine eklenebilen bir arayüz paketi içeriyor. Unity Editor ve cihaz testleri bekliyor.

### Unity'de ilk açılış

Play düğmesi açık sahneyi çalıştırır. Boş sahnede arayüz kendiliğinden oluşmaz. UI paketinin kurulu olduğu projede şu adımları izleyin.

1. Play modunu durdurun. Açık sahnelerinizi kaydedin ve derlemenin bitmesini bekleyin.
2. Üst menüden **Indie Founder 3D → Play Main Menu Demo** seçin. Komut ilk çalıştırmada `Assets/IndieFounder/UI01/Scenes/UI03_MainMenuDemo.unity` sahnesini oluşturur. Sonraki çalıştırmalarda kayıtlı sahneyi açar. Başka bir başlangıç sahnesi atanmışsa o tercihi korur ve durur.
3. **Game** sekmesinde **INDIE FOUNDER** başlığını ve **New Company** düğmesini kontrol edin. **New Company** örnek verilerle stüdyo arayüzüne geçer.

Eski pakette **Indie Founder 3D → UI-03 → Create Main Menu Demo Scene** komutunu bir kez çalıştırıp Play'e basın. Sahne zaten varsa Project panelinden çift tıklayarak açın. Üst menü hiç görünmüyorsa projede `Assets/IndieFounder/UI01/Editor/UI01EditorTools.cs` dosyasının bulunduğunu doğrulayın. **Window → General → Console** içindeki ilk kırmızı hatayı kontrol edin.

### Ek bilgiler

- [Kurulum ve EditMode denetimi](Tools/Integration/README_TR.md) ilk kurulumdan önce proje sürümünü ve olası dosya çakışmalarını kontrol eder.
- [Founder OS web demosu](Tools/Web/README_TR.md) örnek servisleri ve C# modellerini WebAssembly ile çalıştırır.
- [Önceki tasarım ve test belgeleri](Docs) UI-01, UI-02 ve UI-03 sürümlerinin tarihsel kayıtlarıdır.

## İlk Stüdyom

[StudioWeb](StudioWeb) bağımsız tarayıcı prototipidir. Bir oyun fikri seçin, geliştirmeye katkı yapın ve oyunu yayınlayın. İlk ekipmanı yerleştirdiğinizde sonraki projenin tahmini değişir. İkinci yayından sonra ekip kurabilirsiniz. İlerleme aynı tarayıcıda ve site adresinde saklanır. Bu sürümün kayıtları ile Founder OS demosunun kayıtları ayrıdır.

Hızlı deneme için depo kökünde `python3 -m http.server 5173 --bind 127.0.0.1 --directory StudioWeb` komutunu çalıştırıp [yerel oyunu](http://127.0.0.1:5173/) açın.

Kurallar `engine.js`, etkileşimler `ui.js`, sayfa ve görünüm `layout.html` ile `ui.css` içindedir. Kaynakları veya SVG çizimlerini değiştirdiğinizde `python3 StudioWeb/build.py` ile `index.html` dosyasını yenileyin. Statik dağıtım için yalnızca bu dosya ve yanındaki `media/` klasörü gerekir. Font lisanslarını koruyun.

## Depo geçmişi

[Indie-Founder](https://github.com/umutakcann/Indie-Founder) deposunun ilk `main` sürümü `archive/indie-founder-main` dalında (`2ebeb1a`), UI-03 sürümü `claude/ui-01-03` dalında (`d245369`) korunur. Güncel `main` tüm bu geçmişi içerir.

## Yerel doğrulama

Depo kökünde .NET 8 SDK, Python 3.9+ ve Node.js 22.7+ ile çalıştırın. `StubCheck`, Unity API'lerini basitleştirilmiş tanımlarla denetler. Sonuçları Unity Editor testlerinden ayrı değerlendirin.

```sh
dotnet test DotnetHarness/UI01.Harness.csproj
dotnet build DotnetHarness/StubCheck/StubCheck.csproj
python3 -B -m unittest discover -s Tools/Discovery
python3 -B -m unittest discover -s Tools/Integration
dotnet publish Tools/Web/Web.csproj -c Release
node Tools/Web/smoke.mjs Tools/Web/bin/Release/net8.0/publish/wwwroot
node Tools/Web/denge.mjs Tools/Web/bin/Release/net8.0/publish/wwwroot
```

İlk Stüdyom için kaynaklarla derlemenin eşleşmesini, oyun kurallarını ve sayfa etkileşimlerini sınayın. Etkileşim testleri jsdom kullanır.

```sh
python3 StudioWeb/build.py --check
npm ci --prefix StudioWeb --ignore-scripts
npm test --prefix StudioWeb
```
