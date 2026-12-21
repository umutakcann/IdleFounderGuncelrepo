# S19 Sprint Yol Haritası (Master Tasarım)

| Sprint | Kapsam | Durum |
|---|---|---|
| A — Analiz | Paket (PDF/MD/görseller) okundu, boşluk analizi `Docs/MASTER_GAP_ANALYSIS.md` | ✅ |
| B — Veri ve kurallar | Kayıt v4, uid’li yerleşim, envanter, ızgara/katman/rezerv kuralları, göç | ✅ |
| C — Oda Düzenleyici | Taslak oturumu, taşı/döndür/depola/stil/sat, geri al/yinele, atomik Bitti/İptal | ✅ |
| D — Mağaza + Envanter | Arama/sıralama, önizleme, envantere al, al ve yerleştir, çoklu kopya, bonus tavanları | ✅ |
| E — İstasyonlar + Çalışanlar | Masa+oturak+PC = istasyon, üretime bağlı, yürüyerek yer değiştirme, mobilyadan geçmeme | ✅ |
| F — Profesyonel UI | `.ifb` düğme kiti, yeni HUD, dock + Daha fazla, başlık ekranı, dil seçimi, ikon üretici | ✅ |
| G — Doğrulama | 134 NUnit testi, Windows build, elle uçtan uca kontrol, dokümanlar | ✅ |

## Definition of Done kontrolü
| Madde | Kanıt |
|---|---|
| Tüm menüler çalışır | Elle: Office, Projects, Team, Store, Finance, Goals, Daha fazla (6 uygulama), Ayarlar, Başarımlar |
| Satın alınan eşya kaybolmaz | `S19Tests` (buy idempotent, cancel keeps purchase, room growth revalidates) |
| Izgara doğrulaması | `S19Tests` sınır/çakışma/döndürme/halı/duvar/yüzey/kapı |
| Ebeveyn-çocuk birlikte | `S19Tests` parent store takes children |
| Çalışanlar mobilyadan geçmez | `RoomRules.Access` + test; istasyona yürüme `Retarget` |
| İstasyon üretime bağlı | `StationMap` testleri, istasyonsuz %50 |
| İptal / kayıt geri yükleme | `S19Tests` session cancel/commit, corrupt-save backup |
| Enerji/ruh hali/takvim yok | `S19Tests.NoEnergyMoodCalendar` |
| Eski kayıtlar korunur | v3→v4 ve 3D öncesi göç testleri, S06 41/41 |
