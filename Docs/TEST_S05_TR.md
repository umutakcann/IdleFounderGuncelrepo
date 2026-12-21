# Indie Founder 3D — S05 Kabul Testi (1 Aralık 2026)

Ortam: Unity 6000.3.0f1, Universal 3D (URP 17.3), Windows, editör Game görünümü 16:9.
Proje: D:\IndieFounderGame\My project — sahne Assets/IndieFounder/Scenes/S05.unity

| # | Test | Sonuç | Not |
|---|------|-------|-----|
| 1 | Derleme | GEÇTİ | 0 hata, 1 uyarı (Foundation.company kullanılmıyor) |
| 2 | Şirket kurma (isim, sektör, geçmiş, renk, logo, ten, kıyafet) | GEÇTİ | Game Studio / mor / yeşil kıyafet |
| 3 | Kayıt-yükleme (Play durdur/başlat) | GEÇTİ | Şirket ve para geri geldi |
| 4 | Yere tıklayınca yürüme | GEÇTİ | Input System düzeltmesinden sonra |
| 5 | Level 1'de işe alım kilidi | GEÇTİ | "Reach Level 2 to hire staff", buton pasif |
| 6 | Proje başlat → masaya otur → %100 → yayınla | GEÇTİ | Durum "Working", Published 1, +para, Company Lv 2 |
| 7 | Duraklat | GEÇTİ | 5 sn boyunca %20'de sabit |
| 8 | İşe alım (tek ücret, masa+çalışan 3D'de) | GEÇTİ | Ece $45, maaş $15/gün, ekip 1/1 |
| 9 | Masa dolu → ikinci alım engelli | GEÇTİ | "Physical workstation occupied" |
| 10 | Çıkarma: İptal / Onay | GEÇTİ | İptalde kaldı, onayda masa+çalışan silindi |
| 11 | Kamera açısı + yakınlaştırma | GEÇTİ | |
| 12 | Performans (editör) | 197 FPS | 755 batch — ileride birleştirme gerekir |

## Bulunan ve düzeltilen hatalar
- Fare girişi eski Input API kullanıyordu → her karede InvalidOperationException. Artık Input System (fare + dokunma) ile çalışıyor.
- Panel "Level 1" gösterirken mesaj "Level 2" diyordu (iki ayrı seviye). Panel artık "Founder Lv / XP | Company Lv" gösteriyor.

## Henüz yapılmayanlar
- Gerçek telefonda (Android) test, GTX 1650'de Low profil FPS ölçümü.
- Günlük maaş / aday yenileme testi (oyun günü süresi kadar bekleme gerekiyor).
- 4 rolün bonuslarının tek tek doğrulanması.
- Package Manager "invalid signature" uyarısı (oyunu etkilemiyor).
