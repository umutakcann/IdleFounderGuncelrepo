# UI-01 — Acceptance Checklist

Durumlar: ✅ doğrulandı · 🟡 hazırlandı ama Unity/PC'de doğrulanmadı · ❌ yapılmadı

| Kriter | Durum | Kanıt / not |
|---|---|---|
| Unity compilation başarılı | 🟡 | Core .NET 8 ile derlendi (uyarı = hata). Runtime/Editor için yalnızca Roslyn sözdizimi kontrolü yapıldı |
| Mevcut oyun sahneleri açılıyor | ❌ | proje erişilemedi |
| Baseline testlerinde yeni regression yok | ❌ | baseline alınamadı |
| Merkezi renk ve tipografi token'ları | ✅ | DesignTokens.cs + IFTheme.uss, eşleşme testi |
| Resource Bar tam olarak dört kaynak | ✅ / 🟡 | model testi ✅, view testi yazıldı |
| Energy ve Mood görünmüyor | 🟡 | yeni HUD'da yok (test ✅). Mevcut HUD'dan kaldırma yapılmadı |
| Görünür Day Counter yok | 🟡 | aynı durum |
| Cash tekrarlanmıyor | 🟡 | yeni dock'ta Cash yok. Mevcut alt bar kontrol edilmedi |
| Primary CTA turuncu | ✅ | ButtonStateTests |
| Selected navigation mor | ✅ / 🟡 | USS + model testi. Dock view testi yazıldı |
| Düz renk kontrastları ≥ 4.5:1 | ✅ | ContrastTests (7/7 + ekler) |
| Component gallery hazır | 🟡 | kod ve sahne oluşturma menüsü hazır, Unity'de açılmadı |
| Mobil ve PC çözünürlüklerinde layout | ❌ | 2532×1170 / 1920×1080 / 1792×828 ekran kontrolü yapılmadı |
| Save/load regression | ❌ | UI-01 save'e dokunmuyor, ama test koşulmadı |
| Yeni console error yok | ❌ | Unity çalıştırılmadı |
| Before/After ekran görüntüleri | ❌ | Unity çalıştırılmadı |
| Eksikler açıkça raporlandı | ✅ | bu belge, UI01_OPEN_RISKS.md |

**Sonuç: UI-01 TAMAMLANMADI.** Paket ve testler hazır; entegrasyon ve doğrulama PC bağlantısı gerektiriyor.
