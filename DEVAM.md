# DEVAM.md — Nerede kaldık?

**Son sürüm:** v0.20.0 (Build 30) — 21.12.2026: mahalle arka planı (sahnede gerçek objeler), sol duvar, Inspector'dan değişen arayüz teması, Unity 6000.7.1f1; testler 142/142
**Önceki (v0.19.0):** Master tasarım S19 sprinti (A–G) tamamlandı; testler 134/134 yeşil; Windows build kurulu ve elle doğrulandı.

## Bu sürümde biten
- Oda Düzenleyici (Room Builder): taslak oturumu, atomik Bitti / İptal, geri al/yinele, taşı/döndür/depola/stil/sat.
- Serbest ızgara yerleşimi (0,5 m), katmanlar (Zemin/Halı/Duvar/Tavan/Yüzey), kapı ve kurucu masası rezerv alanları, ebeveyn-çocuk birlikte taşınma.
- Mağaza: arama, sıralama, önizleme, envantere al, al ve yerleştir; çoklu kopya; azalan getirili dekor bonusu ve tavanlar.
- Çalışma istasyonu (masa + sandalye + PC) üretime bağlı; istasyonsuz çalışan %50 verim, kapı yanında bekler; çalışanlar yeni koltuğa yürüyerek gider.
- Yeni HUD: sağ yuvarlak düğmeler (ayarlar, kamera sıfırla, yakınlaştır/uzaklaştır), Odayı Düzenle CTA, itibar çipi, 7 sekmeli dock + “Daha fazla” sayfası.
- Başlık ekranı: Devam kartı, Ayarlar + Başarımlar, ses düğmesi; dil seçimi (EN/TR).

Ayrıntı: `Docs/S19_ARCHITECTURE.md`, `Docs/S19_ROADMAP.md`, `Docs/TEST_S19_TR.md`, `Docs/CHANGELOG.md`.

## Sıradaki işler (öneri sırası)
1. Gerçek mobil cihazda dokunmatik test (uzun bas, sürükle, iki parmak kamera).
2. Eski metinlerin tamamını `Loc.T` ile yerelleştirmek (şu an yalnızca S19’da eklenenler iki dilli).
3. Prosedürel S19 eşyalarını gerçek modellerle değiştirmek (`FurnitureVisual.BuildS19`).
4. Düzenleme modunda dünya balonlarını (“Ready!”) gizlemek.
5. `Indie Founder 3D/Forge S19 icons` menüsünü yeniden çalıştırıp döndür oklarının yeni yayını almak.

## Bilinen not
- Uzaktan masaüstü/otomasyon testinde ekranın sağ üstüne Claude uygulamasının kaplama penceresi denk gelirse tıklamalar oyuna ulaşmaz; bu oyun hatası değildir (Win32 `WindowFromPoint` ile doğrulandı).
