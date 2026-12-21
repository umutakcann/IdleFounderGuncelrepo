# S19 Mimari — Oda, Envanter, Mağaza, İstasyonlar

## Katmanlar
| Katman | Dosya | Sorumluluk |
|---|---|---|
| Veri / kurallar | `Core/Furniture3D.cs` (`Furn3D`, `FurnGrid`, `RoomRules`, `RoomEditSession`, `Stations`) | Katalog, ızgara, yerleşim doğrulama, oturum, ekonomi, bonus |
| Kayıt | `Core/IFGame.cs` (`SaveData` v4, `LoadSlot`, göç) | `placed3d`, `stored3d`, satın alma opId’leri, bozuk kayıt yedeği |
| Yerleştirme denetleyicisi | `Runtime/FurniturePanel.cs` | Taslaktan/kayıttan sahne senkronu, hayalet (Inventory/Preview/Drag), seçim, Pick |
| Görsel | `Runtime/FurnitureVisual.cs` (`BuildS19`) | Katalogdaki her kimlik için prosedürel model |
| Çalışanlar | `Runtime/StaffPanel.cs`, `FounderVisual.cs` | İstasyona yürüme (`Retarget`), bekleme noktası |
| Orkestrasyon | `Runtime/Foundation.cs` | Giriş (uzun bas, sürükle, kısayollar), kamera, Begin/EndEdit, oda büyüyünce Revalidate |
| Arayüz | `Runtime/OS/RoomBuilder.cs`, `Apps.cs` (Office/Shop), `FounderOS.cs`, `Overlays.cs`, `SettingsPanel.cs` | Oda Düzenleyici çubukları, mağaza, HUD, başlık |
| Yerelleştirme | `Runtime/Loc.cs` | `T(en,tr)`, kategori/katman adları, ret nedenleri |

## Izgara ve kurallar
- Hücre 0,5 m, başlangıç -3. Rezerv: kurucu masası `(2,4,6,11)`, kapı `(0,NZ-4,3,NZ)`.
- `RoomRules.Check(f,cx,cz,rot,list,ignoreUid,parent,slot)` → ret nedeni ya da `null`. Sınır, çakışma (aynı katman), kapı/kurucu rezervi, duvar yönü, yüzey yuvası kontrol edilir.
- `RoomRules.Access(list)` → kapıdan istasyonlara yürüme yolu kapanıyorsa ret.
- Ebeveyn (masa) taşınınca/depolanınca çocukları (monitör, lamba) birlikte gider.

## Düzenleme oturumu
```
BeginEdit → RoomEditSession(taslak = placed3d kopyası)
  Move/Rotate/Store/Style/Place → taslakta, Undo/Redo yığını
  Buy/Sell → GERÇEK ve kalıcı (para + stored3d), opId ile idempotent; Sell geri al geçmişini temizler
EndEdit(commit=true)  → CheckRoom + Access geçerse taslak placed3d olur, Game.Save
EndEdit(commit=false) → taslak atılır (satın alınan eşya envanterde kalır)
```

## Ekonomi
- Çoklu kopya serbest; dekor bonusu kopya başına 0,5^k azalır; tavanlar: Hız %35, XP %25, Ödeme %15.
- Hediye (başlangıç) eşyaları satılamaz ve bonus vermez (S05 dengesi korunur).
- Satış değeri `Furn3D.SellValue`.

## İstasyonlar
- `Stations.Find`: masa + oturak + PC üçlüsü; her istasyon tek kişi.
- `Game.StationMap`: istasyonsuz personel %50 verimle çalışır, kapı yanında bekler.

## Arayüz notları
- Oda Düzenleyici komutları `schedule.Execute` ile bir sonraki panel güncellemesinde çalışır (kendi çubuğunu gizleyen komut tıklama dağıtımı sırasında DOM’u değiştirmez).
- Kamera hareketleri UI üzerindeyken ya da düzenlemede bir eşya sürüklenirken devre dışı.
