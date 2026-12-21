# UI-04 Handover

**Öneri: yeni ekran yazmadan önce PC'de entegrasyon sprinti (UI-INT).** UI-01..03 toplam 29 dosya ve 20 çalıştırılmamış Unity testi biriktirdi. Daha fazla doğrulanmamış kod eklemek riski büyütür.

## UI-INT (PC bağlanınca)
1. Paketi kopyala → derle → `dotnet test` (86) ve Unity Test Runner (86 + 20).
2. Adapter'lar: HUD (`S.cash` …), Studio IDE (proje başlatma), Shop (S12 Shop v2), Talent, Bank (mevcut gelir/gider kayıtları varsa), Inbox (mevcut mesaj/olay sistemi varsa), Company, ana menü (save özeti).
3. Mevcut HUD'u `IFMainHud` ile değiştir; Energy/Mood/gün göstergelerini kaldır.
4. Üç çözünürlükte before/after görüntüleri; Device Simulator ile iPhone 11.
5. Save/load, tutorial, "ilk oyunu başlat → yayınla" regression'ı.

## Sonraki UI adayları
Research ekranı (sistem tasarımı gerekli), tutorial adımlarının `IFMentorBubble` ile bağlanması, dropdown popup teması, ikon seti, gölge sprite'ı, karakter ışıklandırma ve animasyon hazırlığı (UI-01 brief §13).
