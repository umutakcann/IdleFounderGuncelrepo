# UI-INT • İlk kurulum ve sonuç denetimi

**GitHub ZIP’ini doğrudan açacaksanız [ana kurulumu](../../README.md) kullanın.** Bu sayfa yalnızca paketi başka bir projeye aktarmak içindir. Kaynak olarak Unity’nin henüz açmadığı, temiz bir ZIP kopyasını kullanın. Unity açılışta pakete yerel dosyalar ekler. Bağımsız başlatıcı ve proje ayarları diğer projeye taşınmaz.

Bu araç Unity'yi çalıştırmadan paketi ve seçtiğiniz proje klasörünü denetler. İlk kurulumda yalnızca `Assets/IndieFounder/UI01/` dosyalarını ekler. Kayıtları, sahneleri, paket bağımlılıklarını ve mevcut `.meta` dosyalarını değiştirmez. Kurulumdan sonra eski HUD çalışmaya devam eder. Yeni HUD'u gerçek verilere bağlamak ayrı bir adımdır.

## 1. Önce salt okunur kontrol

ZIP'i gerçek Unity projesinin **dışında** bir klasöre açın. Projeyi yedekleyin veya ayrı bir çalışma dalı oluşturun. Unity'yi ve klasörü eşitleyen uygulamaları kapatın. PowerShell'i paketin `Assets`, `Docs` ve `Tools` klasörlerinin yanında açın. Python 3.9 veya üstü gerekir. Örnek proje yolunu kendi bilgisayarınıza göre düzenleyin.

```powershell
$Proje = (Resolve-Path 'D:\Oyunlar\IndieFounder3D').Path
$Arac = '.\Tools\Integration'
py -3 -B "$Arac\check_ui.py" --project "$Proje"
```

| JSON alanı `status` | Karar |
|---|---|
| `ready` | Henüz dosya kopyalanmadı. `warnings` listesini inceleyin. |
| `present` | Paket dosyaları zaten var ve içerikleri aynı. Kurulumu atlayın. Ek dosyalar ve GUID'ler korunur. |
| `blocked` | `error` alanını inceleyin. Araç güncelleme ya da birleştirme yapmaz. Mevcut UI01 dosyaları farklıysa kaynak kontrolünde farkları inceleyip değişiklikleri mevcut GUID'leri koruyarak tek tek birleştirin. |
| `copied` | İlk kopyalama başarılı. Bir sonraki adım Unity doğrulamasıdır. |

Araç `ProjectSettings/ProjectVersion.txt` içindeki tam sürümü döndürür. Hedef **Unity 6.3 LTS (6000.3.xfN)**. Eski denetim kaydında geçen 6000.4.5f1 yerelde de görünüyorsa sürüm farkını çözmeden devam etmeyin. Sürüm dosyasını elle değiştirmeyin veya projeyi eski editörle açmayın.

## 2. İsteğe bağlı ilk kurulum

Unity Hub'ın standart yolu kullanılıyorsa aşağıdaki sürüm bilgisini 1. adımdaki `editor_version` ile değiştirin. `--editor` dosyanın varlığını ve Hub klasör adını kontrol eder. Çalıştırılabilir dosyanın ürün sürümünü, imzasını veya lisansını okumaz. Özel dizinde kurulu editörlerde sürümü Hub'dan elle doğrulayıp `--editor "$Editor"` kısmını çıkarabilirsiniz.

```powershell
$Surum = '6000.3.8f1'  # Örnek. Proje sürümüyle bire bir eşleştirin.
$Editor = "C:\Program Files\Unity\Hub\Editor\$Surum\Editor\Unity.exe"
py -3 -B "$Arac\check_ui.py" --project "$Proje" --editor "$Editor" --apply
if ($LASTEXITCODE -ne 0) { throw 'Kurulum engellendi. JSON hata alanını kontrol edin.' }
py -3 -B "$Arac\check_ui.py" --project "$Proje"
```

İkinci komutun `present` döndürdüğünü doğrulayın. Unity ilk açılışta ürettiği `.meta` dosyalarını projede tutmalıdır. Bunları ilgili varlıklarla birlikte sürüm kontrolüne alın. Geri almak için yalnız bu işlemde eklenen dizini, ona ait yeni `.meta` dosyalarını ve sizin eklediğiniz bağlantıları yedekle karşılaştırın. Kullanıcı değişikliklerini veya önceden var olan `Assets/IndieFounder.meta` dosyasını silmeyin.

### Denetimin sınırları

- `ui_manifest.json` dağıtımın SHA-256 içerik listesidir. Yanlış veya eksik dosyaları yakalar. Bu liste bir dijital imza değildir. Alıcı tarafında yeniden üretmeyin. `make_manifest.py` paket hazırlığı içindir.
- Araç dört assembly adını ve içerik listesini kontrol eder. Projenin `Assets` ve `Packages` klasörlerinde aynı adlı assembly tanımı, DLL ve UI tema kaynaklarını arar. Bağlantı, junction ve Windows reparse point gördüğünde durur. Paket önbelleğini, harici bağımlılıkları ve C# sınıf çakışmalarını taramaz.
- `--apply` mevcut UI01 klasörünü veya ona ait sahipsiz bir `.meta` dosyasını değiştirmez. Geçici kopyayı proje kökünde hazırlayıp özetini doğrular ve tek dizin taşımasıyla yerleştirir. Unity kilidi varsa kopyalamayı engeller. Kurulum sırasında projede başka işlem çalıştırmayın.
- Çıkış kodları başarı için 0, denetim hatası için 1, komut biçimi hatası için 2'dir.

## 3. Unity EditMode doğrulaması

Önce ana projenin mevcut testlerini ayrı bir raporla kaydedin. Kurulum sonrasında aynı editör sürümüyle açın. Package Manager'da Unity Test Framework'ün çözüldüğünü, Console'da derleme ve USS hatası olmadığını kontrol edin. Ardından **Window → General → Test Runner → EditMode** içinde `IndieFounder.UI01.Tests.EditMode` grubunu çalıştırın.

Komut satırını tercih ederseniz editörü kapatın. Aşağıdaki adım gerçekten Unity'yi başlatır ve proje içe aktarımını tetikleyebilir. Her koşuda yeni XML ve log dosyası oluşturur. `-quit` eklemeyin. Editör testler bitmeden kapanabilir.

```powershell
$Kanit = Join-Path $env:TEMP ('IndieFounder-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $Kanit | Out-Null
$Xml = Join-Path $Kanit 'UI-EditMode.xml'
$Log = Join-Path $Kanit 'UI-EditMode.log'
$Parametreler = @(
    '-batchmode', '-runTests', '-testPlatform', 'EditMode',
    '-assemblyNames', 'IndieFounder.UI01.Tests.EditMode',
    '-projectPath', ('"' + $Proje + '"'),
    '-testResults', ('"' + $Xml + '"'),
    '-logFile', ('"' + $Log + '"')
)
$Islem = Start-Process -FilePath $Editor -ArgumentList $Parametreler -PassThru -Wait
if ($Islem.ExitCode -ne 0) { throw "Unity hata verdi. Log dosyası $Log" }
py -3 -B "$Arac\verify_editmode.py" "$Xml" --min-count 139
if ($LASTEXITCODE -ne 0) { throw "Test kanıtı geçersiz. Log dosyası $Log" }
Write-Output $Kanit
```

**139**, bu sürüm için beklenen 113 ortak ve 26 Unity’ye özel testin toplamıdır. Yeni sürümün test raporu daha yüksek bir sayı belirtiyorsa `--min-count` değerini ona yükseltin. XML kontrolü yalnız beklenen assembly'nin NUnit 3 çıktısında tüm testlerin geçtiğini, adların benzersiz ve sayaçların tutarlı olduğunu doğrular. Yanlış eski bir raporu, eksik belirli bir testin yerine başka bir testin gelmesini veya cihazdaki görsel sorunları tek başına tespit edemez. Bu raporu Console çıktısı, mevcut oyun testleri ve cihaz kontrolüyle birlikte saklayın.

**Araçların kendi testlerini** paket kökünden `py -3 -B -m unittest discover -s .\Tools\Integration -v` ile çalıştırabilirsiniz. Geçici klasörler ve sentetik XML kullanılır. Bazı Windows kurulumlarında bağlantı oluşturma izni gerektiren iki test atlanabilir.

Komut satırı seçenekleri için [Unity Test Framework komut başvurusu](https://docs.unity3d.com/Packages/com.unity.test-framework@1.4/manual/reference-command-line.html) kullanılabilir. Projenin çözdüğü paket sürümüne göre belge seçicisini ayarlayın.
