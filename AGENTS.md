# AGENTS.md — Indie Founder 3D için ajan kuralları

Bu depoda çalışan her yapay zekâ ajanı (Claude Code vb.) için kalıcı kurallar.

## Proje
- Unity **6000.7.1f1**, URP, UI Toolkit (`Resources/FounderOS/FounderOS.uss`; renkler/köşeler `UITheme.asset` temasından gelir: USS'de renk yerine `var(--c-...)` kullan).
- Ana sahne: `Assets/IndieFounder/Scenes/S05.unity` (`sceneIsFinal` açık).
- Kod: `Assets/IndieFounder/Core` (saf mantık), `Runtime` (MonoBehaviour + görseller), `Runtime/OS` (Founder OS arayüzü), `Editor` (testler, build, araçlar).
- Tasarım kaynağı: `Docs/Master/IndieFounder_Master_Tasarim.md` + `Docs/Master/Gorseller` (görseller yalnızca referans).

## Değişmez kurallar
1. Projeyi sıfırdan kurma, çalışan mekaniği mock ile değiştirme.
2. **Enerji, ruh hali, gün takvimi YOK.** Bunlar eklenmez (S19Tests bunu denetler).
3. Satın alınan eşya asla kaybolmaz: yerleştirilemeyen parça `stored`'a gider (`Furn3D.Revalidate`).
4. Para işlemleri (Buy/Sell) idempotenttir (`opId`) ve geri al/yinele ile geri alınamaz.
5. Kayıt sürümü v4. Eski kayıtlar göç eder; gelecek sürüm reddedilir; bozuk kayıt `_corrupt` kopyası olarak saklanır.
6. Yeni metinler `Loc.T(en, tr)` ile iki dilli yazılır; Türkçe karakterler (ç ğ ı İ ö ş ü) bozulmaz. Varsayılan dil İngilizce.
7. Düğmeler `UI.IconButton` + `.ifb` sınıfları ile yapılır (sahte görünen düğme yok).

## Test
- NUnit: Unity Test Runner EditMode (`Assets/IndieFounder/Editor/*Tests.cs`) — hepsi geçmeli (v0.20.0: **142/142**).
- Testlerde `Game.DryRun = true` (PlayerPrefs korunur).
- Çalıştırılmayan ya da kalan testi rapor et; yeşil gibi gösterme.

## Build
- Sürüm: `Editor/BuildMobile.cs` (`Version`, `Build`).
- Menü: **Indie Founder 3D → Build Windows (PC test)** → `Builds/Windows`.
- Kurulum: `Builds/install_windows_app.ps1` → `%LOCALAPPDATA%\Programs\IndieFounder3D`.
- Oyun açıksa önce `CloseMainWindow` ile kapat; ikinci kopya başlatma.

## Commit
- Yalnızca kendi dosyaların. **Commit edilmez:** üçüncü taraf paketler (ADG_Textures, Anime Trees, Grass And Flowers Pack 1, ZNS3D), `Garden/Materials/*.mat`, `Packages/`, `ProjectSettings/` (kasıtlı değişiklik değilse).
- Mesaj biçimi: `vX.Y.Z (build): kısa özet`.

## Devam noktası
Güncel durum ve sıradaki işler: `DEVAM.md`.
