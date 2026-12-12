# Modül 1 durum ve doğrulama

**Son kontrol:** 12 Aralık 2026. Modül 1 henüz tamamlanmadı. Özellikle uygulama kurulumu, editörde çalışma ve GitHub yüklemesi bekliyor.

## Tamamlanma ölçütleri

- [ ] Oyun geliştirme temellerinin öğrenilmesi — ders notları ve çalışan konsol örneği hazır; öğrenme kullanıcı alıştırmasıyla doğrulanmalı.
- [ ] Godot .NET kurulumu — kurulu bulunmadı; resmî indirme adresine komut satırından bağlanılamadı.
- [ ] C# geliştirme ortamının hazırlanması — .NET SDK ve VS Code kurulu; konsol uygulaması çalışıyor. Godot C# eklentisi ve editör entegrasyonu bekliyor.
- [ ] LibreSprite kurulumu — kurulu bulunmadı; indirme için ağ bağlantısı gerekiyor.
- [x] İlk piksel karakterinin çizilmesi — `game/assets/characters/player.png` gerçek 16×16 şeffaf PNG olarak üretildi ve görsel olarak incelendi.
- [ ] Git ve GitHub entegrasyonu — yerel Git deposu, ilk commit ve `modul-1` branch'i hazır; GitHub deposu ve gönderimi yapılmadı.
- [ ] Godot arayüzünün öğrenilmesi — panel rehberi hazır; uygulamada pratik bekliyor.
- [ ] Node ve Scene mimarisinin öğrenilmesi — rehber ve sahne ağacı hazır; uygulamada pratik bekliyor.
- [ ] İlk oyun sahnesinin çalıştırılması — `main.tscn` hazır; Godot .NET olmadan çalıştırılamadı.
- [x] Oyun tasarım dokümanının hazırlanması — `docs/GDD.md` mevcut.

## Teknik doğrulama

| Kontrol | Sonuç |
| --- | --- |
| Git | 2.55.0.windows.5 kurulu; genel ad ve e-posta ayarlı |
| Yerel repository | `main` üzerinde `0b3574c` ilk commit; `modul-1` branch'i oluşturuldu |
| .NET SDK | 9.0.318 ve 10.0.401 kurulu |
| VS Code | 1.149.0 kurulu; eklenti listesi/kurulumu erişim kısıtı nedeniyle doğrulanamadı |
| GameLoopDemo | Çalıştı; 30/60/120 FPS için 80,00 piksel sonucu |
| Karakter PNG | 16×16, şeffaf, dosya üretildi ve görsel incelendi |
| Godot .NET | Kurulu değil; indirme engellendi |
| LibreSprite | Kurulu değil; indirme engellendi |
| Godot C# derlemesi | `Godot.NET.Sdk/4.8.0` paketi bulunmadı; ağ erişimi olmadığı için doğrulanamadı |
| GitHub | `gh` kurulu değil; dış ağa ve tarayıcı erişimi yok; uzak depo oluşturulmadı |

## Sonraki doğrulama adımları

1. Ağ erişimi sağlanınca [Godot .NET](https://godotengine.org/download/windows/) 4.8 x86_64 ve [LibreSprite](https://github.com/LibreSprite/LibreSprite/releases/latest) Windows paketlerini indirip `tools/` altına açın. Var olan kurulumları kaldırmaya gerek yoktur.
2. Godot ile `game/project.godot` dosyasını açın; C# derleyin ve F6 ile sahneyi çalıştırın. Yön tuşlarıyla hareketi gözlemleyin.
3. VS Code'da önerilen C# ve Godot eklentilerini kurup Godot'un harici editör ayarında VS Code'u seçin.
4. GitHub oturumu ve ağ erişimi sağlanınca uzak repo oluşturup yerel `main` branch'ini gönderin.
5. Ders notlarındaki kavramları uygulamada deneyerek öğrenme ölçütlerini işaretleyin.

**Silme kısıtı:** Bu modülde bilgisayardaki hiçbir mevcut yapı kaldırılmadı veya silinmedi.
