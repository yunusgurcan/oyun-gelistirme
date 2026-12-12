# Modül 8 durumu

**Oynanabilir prototip hazır:** Modül 7 zindanı yeni HUD, piksel arayüz paketi, menü, kaydedilen ayarlar, iki müzik döngüsü, altı ses efekti, parçacık, shader, ışık ve oyun hissi efektleriyle çalışır.

| Ders | Ürün içindeki çıktı | Durum |
| --- | --- | --- |
| 71–74 | Responsive HUD, bitmap font, dokuz dilimli paneller, ana/duraklatma/ayar menüsü, dil ve tuş ayarı | Hazır |
| 75 | Altı özgün WAV, kaynak üretici, 16 bit PCM, normalizasyon; Audacity 4.0.2 | Hazır |
| 76 | Menü ve savaş müziği, MIDI kaynakları, döngü; LMMS 1.2.2 | Hazır |
| 77 | Master/Music/SFX bus, 2D ses, ses yöneticisi, müzik geçişi | Hazır |
| 78 | CPU ateş/duman/vuruş/büyü, GPU boss patlaması | Hazır |
| 79 | Tween, kamera sarsıntısı, kısa yavaşlatma, sayı ve geçiş | Hazır |
| 80 | Üç CanvasItem shader, PointLight2D, occluder gölgeleri | Hazır |

`dotnet build game/YildizToplayici.csproj --no-restore --nologo` sıfır uyarı ve sıfır hatayla geçti. `module8_verifier.tscn` başsız Godot testinde `MODUL8_OK` sonucu verdi. Bu test açılış, ayarlar paneli, başlatma, duraklatma, devam, hasar geri bildirimi ve boss GPU patlamasını da yürütür. Oynanış ve sesin öznel kalitesi editörde F6 ile ayrıca değerlendirilmelidir.

Kullanıcı kurulumları tamamladı. Audacity 4.0.2 için `C:\Program Files\Audacity 4\bin\Audacity4.exe` dosyası ve Windows uygulama kaydı, LMMS 1.2.2 için `C:\Program Files\LMMS\lmms.exe`, uygulama kaydı ve `--version` çıktısı doğrulandı. WAV/MIDI kaynakları projede hazırdır. Audacity'de ses düzenleme ve LMMS arayüzünde MIDI içe aktarma alıştırmaları kullanıcı tarafından ayrıca yapılabilir.

Önceden var olan dört kişisel Godot dosyası değişikliği korunmuştur. Modül 7 ana oyun akışı yerinde kalır; modül 8 ayrı sahne olarak eklenmiştir.
