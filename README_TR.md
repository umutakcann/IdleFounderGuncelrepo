# Indie Founder 3D — Sprint 05 v0.5.0
Unity 6.3 LTS: Hub ile klasörü açın; Indie Founder 3D > Create S05 Scene > Play.
S04 çekirdeğindeki aday, işe alma, işten çıkarma, maaş ve rol bonusları yeni Employees paneline bağlandı. İlk çalışan için sabit masa ve geçici karakter oluşturulur. Seviye 2 ve mevcut işe alım maliyeti korunur. Aday havuzu oyun günü değişince yenilenir. İşten çıkarma onay ister. Kayıt anahtarı ve ekonomi çekirdeği değişmedi. Mevcut oda yalnızca bir yeni çalışanı destekler; eski kayıttaki daha büyük ekip korunur fakat yalnızca ilk kişi çizilir. İşe alma paneli bu sınırı uygular. Serbest görev atama, kişilik, kariyer, NavMesh, gerçek modeller, URP ve mobil testler sonraki aşamalardadır. Görsel çalışma durumu yaklaşık bir temsil, ayrı üretim sistemi değildir.
## Kabul testleri (Unity çalıştırılmadı)
- Temiz test profili: şirket oluştur, seviye 2 olana dek ürün yayınla; öncesinde işe alım kilitli olmalı.
- Yetersiz bakiye ve dolu masa işe alımı engellemeli; başarılı alımda ücret bir kez düşmeli.
- Dört rolün açıklaması, maaşları ve mevcut çekirdek bonusları doğrulanmalı.
- Çalışan masası/karakteri oluşmalı, proje sırasında uygun çalışma pozu ve duraklatma kontrol edilmeli.
- Gün değişiminde maaş bir kez kesilmeli, adaylar yenilenmeli.
- Kaydet/yükle; ekip ve bakiye korunmalı; işten çıkarma iptal/onay akışı test edilmeli.
- S04 kayıt, şirket oluşturma, kamera ve üretim regresyonu; karakter/masa çakışmaları ve mobil UI kontrolü.
