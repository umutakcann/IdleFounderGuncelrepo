# UI-01 — Project Audit (Phase 0)

**Durum: KISMİ.** Proje bu oturumdan doğrudan okunamadı. Aşağıdaki bulgular, aynı projede çalışan
"Indie Founder Güncel Çalışma alanı" oturumunun kayıtlarından (5 Aralık 2026'ya kadar) çıkarıldı.
PC (UmutPC) 6 Aralık 00:16'dan beri erişilemez durumda olduğu için doğrulanamadı.

## Ortam

| Konu | Bulgu | Kaynak |
|---|---|---|
| Proje klasörü | `C:\Users\Umuy\Desktop\IndieFounder3D_v0.9.1_Guncel(03.12.2026)` (bazı build çıktıları `D:\IndieFounderGame\My project\Builds`) | diğer oturumun shell çıktıları |
| Unity | **6000.4.5f1** (Unity 6) | derleyici referans yolları |
| Render pipeline | URP (`Mobile_RPAsset.asset`, `UniversalRenderPipelineGlobalSettings.asset`) | git status |
| UI teknolojisi | **UI Toolkit** (`Resources/FounderOS/FounderOS.uss`, `Runtime/OS/Apps.cs`) | git status |
| Sprint | S12 tamamlandı (Shop v2 + oda genişletme), build **v0.12.0 (14)**; son commit `dd7994d` (bahçe edit modu) | git log çıktıları |
| Build | Windows: başarılı (0 hata, 16 uyarı). iOS Xcode: başarılı (0 hata, 442 uyarı) | build raporları |
| Testler | `Assets/IndieFounder/Editor/S06Tests.cs` var (EditMode). Baseline sonucu kayıtlarda yok | git status |
| Git | Yerel repo var. Remote/GitHub bağlantısı bu oturumda yok | — |

## Kod yapısı (görülen)

- Namespace: `IndieFounder.ThreeD`
- `Core/IFGame.cs`: oyun durumu `S` (ör. `S.cash`, `S.energy`, `S.room.*`, `S.playSeconds`), `Tick(dt)`, `Save(S)`, `Say(...)`, `GoalEvent(...)`
- `Core/Balance.cs` + `Resources/IF3D/balance.json`: denge verisi `D` (ör. `D.UseEnergy`, `D.MaxEnergy`, `D.FmtDur`)
- `Runtime/Foundation.cs`, `Runtime/OfficeNav.cs`, `Runtime/OS/Apps.cs`, `Runtime/RoomExpander.cs`, `Core/Furniture3D.cs`
- Sahne: `Scenes/S05.unity`
- Unity MCP (`mcpforunity`) ile editör otomasyonu kullanılıyor

## Bulgular (UI-01 açısından)

1. **Energy sistemi kodda hâlâ var.** `IFGame.Tick` her karede `S.energy`'yi yeniliyor. `D.UseEnergy=false` olduğunda enerji MAX'ta sabitleniyor. Ürün kararı §4 gereği UI'dan kaldırılmalı. Kayıt uyumluluğu için `energy` alanı save dosyasında kalabilir.
2. **Reputation ve Fans alanları kayıtlarda görülmedi.** Gerçekte var olup olmadıkları doğrulanmadı. Bu yüzden HUD bu değerleri `null` → "—" olarak gösterecek şekilde tasarlandı (uydurma değer yok).
3. **Team sayısı/kapasitesi** için alan görülmedi.
4. Mevcut HUD/Dock'ta Cash tekrarının olup olmadığı doğrulanmadı. Bunun için `Audit Legacy HUD` menüsü eklendi.
5. Karakter modeli/rig/animasyon dosyaları envantere alınamadı.

## Yapılamayanlar

- Prefab/sahne envanteri, hardcoded renk taraması, mevcut test baseline'ı, save/load incelemesi.
- **PC bağlandığında yapılacak:** `Indie Founder 3D/UI-01/Audit Legacy HUD` menüsünü çalıştırın. Rapor `Docs/UI01_LEGACY_HUD_SCAN.txt` dosyasına yazılır. Ardından mevcut testleri çalıştırıp baseline'ı bu belgeye ekleyin.
