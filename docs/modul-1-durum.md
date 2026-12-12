# Modül 1 durum ve doğrulama

**Son kontrol:** 12 Aralık 2026. Araçlar ve çalışan ilk sahne doğrulandı. Modül 1'in tamamlanması için VS Code eklentileri, GitHub yüklemesi ve kullanıcı alıştırmaları bekliyor.

## Tamamlanma ölçütleri

- [ ] Oyun geliştirme temellerinin öğrenilmesi — ders notları ve çalışan konsol örneği hazır; öğrenme kullanıcı alıştırmasıyla doğrulanmalı.
- [x] Godot .NET kurulumu — `tools/` içindeki Godot .NET 4.8 çalışıyor.
- [ ] C# geliştirme ortamının hazırlanması — .NET SDK, VS Code, C# derlemesi ve proje ayarları hazır. VS Code eklentisi kurulumu ve Godot'ta harici editör seçimi bekliyor.
- [x] LibreSprite kurulumu — `tools/LibreSprite/libresprite.exe` 1.3 sürümüyle çalışıyor.
- [x] İlk piksel karakterinin çizilmesi — 16×16 şeffaf `player.png` üretildi ve görsel incelendi; LibreSprite `player.ase` dosyasını oluşturdu.
- [ ] Git ve GitHub entegrasyonu — yerel Git deposu, ilk commit ve `modul-1` branch'i hazır; GitHub deposu ve gönderimi yapılmadı.
- [ ] Godot arayüzünün öğrenilmesi — panel rehberi hazır; uygulamada pratik bekliyor.
- [ ] Node ve Scene mimarisinin öğrenilmesi — rehber ve sahne ağacı hazır; uygulamada pratik bekliyor.
- [x] İlk oyun sahnesinin çalıştırılması — Godot 4.8 sahneyi başsız modda açtı; hareket testi karakterin 160,0'dan 161,33 piksele gittiğini doğruladı. Görsel pencere kontrolü ayrıca yapılabilir.
- [x] Oyun tasarım dokümanının hazırlanması — `docs/GDD.md` mevcut.

## Teknik doğrulama

| Kontrol | Sonuç |
| --- | --- |
| Git | 2.55.0.windows.5 kurulu; genel ad ve e-posta ayarlı |
| Yerel repository | `main` üzerinde `0b3574c` ilk commit; `modul-1` branch'i oluşturuldu |
| .NET SDK | 9.0.318 ve 10.0.401 kurulu |
| VS Code | 1.149.0 kurulu; C# eklentisini yükleme denemesi `EACCES` ile başarısız oldu |
| GameLoopDemo | Çalıştı; 30/60/120 FPS için 80,00 piksel sonucu |
| Karakter PNG | 16×16, şeffaf, dosya üretildi ve görsel incelendi |
| Godot .NET | `tools/` içinde 4.8 stable mono; editör içe aktarma geçti |
| LibreSprite | `tools/` içinde 1.3; `player.ase` oluşturuldu |
| Godot C# derlemesi | Godot'un yerel paketleriyle .NET 10 derlemesi: 0 hata, NU1900 ağ denetimi uyarısı |
| İlk sahne ve hareket | Başsız sahne çalıştı; `player_smoke.gd` hareket testi geçti |
| GitHub | GitHub bağlantısı henüz kurulmadı; `gh` yok ve CLI/tarayıcı ağ erişimi yok; uzak depo oluşturulmadı |

## Sonraki doğrulama adımları

1. Godot ile `game/project.godot` dosyasını açın; F6 ile görsel sahneyi çalıştırıp yön tuşlarıyla hareketi gözlemleyin.
2. VS Code'da önerilen C# ve Godot Tools eklentilerini kurup Godot'un harici editör ayarında VS Code'u seçin. Buradaki CLI kurulumu erişim hatası verdi.
3. GitHub bağlantısı sağlanınca uzak repo oluşturup yerel `main` branch'ini gönderin.
4. Ders notlarındaki kavramları uygulamada deneyerek öğrenme ölçütlerini işaretleyin.

**Silme kısıtı:** Bu modülde bilgisayardaki hiçbir mevcut yapı kaldırılmadı veya silinmedi.
