# Founder OS web demosu

UI paketindeki Core, UIDataSources ve DemoSession ile örnek servisler aynı C# kaynaklarından WebAssembly olarak derlenir. `Program.cs` yalnız tarayıcı köprüsüdür. Ekranlar `wwwroot` altında HTML/CSS/JS ile çizilir. Unity WebGL çıktısı veya karakter içeren 3B sahne değildir. Unity build ayarlarını değiştirmez.

Paket kökünde .NET 8 SDK ve Node 22.7+ ile çalıştırın. Bu sürüm .NET SDK 8.0.428 ve Node 24.22.3 ile sınandı.

```powershell
dotnet publish .\Tools\Web\Web.csproj -c Release
$Web = '.\Tools\Web\bin\Release\net8.0\publish\wwwroot'
node .\Tools\Web\smoke.mjs "$Web"
py -3 -m http.server 5173 --bind 127.0.0.1 --directory "$Web"
```

`http://127.0.0.1:5173/` adresi yerel test içindir. Modül ve WASM yüklemesi için HTTP gerekir. Yayında yalnız derlemenin `wwwroot` içeriğini kullanın. `.wasm` dosyalarını `application/wasm`, JavaScript dosyalarını JavaScript MIME türüyle sunun. Sunucu sıkıştırma uzantılarını kendisi yönetiyorsa .br ve .gz ön kopyaları gerekmeyebilir. Font ve .NET lisans metinlerini koruyun.

Tarayıcı depolamasında `if.mighthawk.preview.v1` olay geçmişi ve `if.mighthawk.prefs.v1` tercihler tutulur. Kayıt aynı tarayıcı ve aynı site adresine bağlıdır. Kullanıcı hesabı, cihazlar arası eşitleme ve gerçek oyuncu kayıtları yoktur. Güvenlik ya da ekonomi otoritesi sağlamaz. Yeni oyun kararları değişirse geçmişi yeniden oynatmadan önce şema sürümünü yükseltin ve göç testi ekleyin. 2.000’den uzun olay dizileri bu kısa demoda geri yüklenmez. Bu sınırı üretimde taşımayın.

Ofis görseli bu sprintte üretilen sabit bir sahne referansıdır. Özgün karakter bulunmadığı için yeni bir karakter konulmadı. Mor şahin işareti arayüz önerisidir. Gerçek karakter ve marka varlıkları elde edildiğinde bunları ayrı değerlendirip doğrulayın.
