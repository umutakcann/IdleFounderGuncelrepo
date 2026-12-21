# UI-02 Handover

UI-02 başlamadan önce UI-01'in kapanması gerekiyor. Otomatik geçiş yapılmadı.

## UI-01'i kapatmak için (PC bağlantısı gerekli)

1. Paketi projeye kopyala ve Unity'de derle (risk #1).
2. Mevcut testlerin baseline'ını al, ardından UI01 testleri dahil hepsini çalıştır.
3. `Audit Legacy HUD` raporuna göre mevcut HUD'dan Energy, Mood, Day sayacı ve tekrar eden Cash'i kaldır. Bunun için yeni `IFResourceBar`'ı top bar'a yerleştir ve `HudBinder` ile bağla.
4. `FounderOS.uss` içindeki sabit renkleri `var(--if-color-*)`'a taşı. Mevcut dock'u `IFDock` + `FounderNavigation` ile değiştir veya stillendir.
5. Butonları rollerine göre (Primary/Secondary/Tertiary) eşle.
6. 2532×1170, 1920×1080 ve 1792×828'de Game view ekran görüntülerini al (before/after). Safe area'yı Device Simulator'da iPhone 11 ile kontrol et.
7. Save/load, tutorial ve "ilk oyunu başlat → yayınla" akışını elle ve testle doğrula.

## UI-02 bağımlılıkları

| Bağımlılık | Sahibi | Not |
|---|---|---|
| Reputation (0–100) ve Fans domain verisi | Gameplay | yoksa tasarlanmalı; HUD hazır |
| Team sayısı ve kapasitesi | Gameplay (Talent) | Office genişlemesiyle kapasite bağlantısı |
| Energy mekaniğinin oyundan kaldırılması | Game design | UI'dan kaldırma UI-01'de, mekanik kararı ayrı iş |
| İkon seti (cash, star, people, code, chair, cart, flask, chart, mail, building, gear) | Art | Şu an renkli yer tutucular kullanılıyor; `SetIcon(Texture2D)` hazır |
| Gölge sprite'ı (0/8/24 %35) | Tech art | UI Toolkit box-shadow desteklemiyor |
| Blur kararı | Tech art + perf | URP render feature, cihazda ölçümle |
| Mentor avatarı | Art | Oyunun kendi karakteri; referanstaki başka karakterler kullanılmaz |

## Karakter (brief §13) — ihtiyaç listesi

Kahverengi stilize saç, lacivert hoodie, koyu kot, beyaz spor ayakkabı ve mevcut oranlar korunacak.
Model/rig/animasyon dosyaları UI-01'de envantere alınamadı.
Hazırlık listesi: warm key + amber rim + soft fill, contact shadow, AO, kontrollü bloom, cilt/saç/kumaş materyalleri, idle breathing, blink, typing, walking, achievement celebration.
Önce mevcut rig'in humanoid olup olmadığı ve blendshape (blink) olup olmadığı tespit edilmeli.

## UI-02'de önerilen ekranlar

Studio IDE (New Game Planner), Shop/Office Store, Game Released modalı. Hepsi UI-01 bileşenleriyle kurulmalı: `IFPanel`, `IFCard`, `IFButton(Primary)` (Start Development / Buy / Continue), `IFProgressBar`.
