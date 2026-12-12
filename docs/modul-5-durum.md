# Modül 5 durumu

**Hazır:** Ders 41–50 örnekleri, iki çalışır sahne, platform bölümü, sonuç sahnesi ve üç otomatik Godot testi.

| Konu | Somut çıktı |
| --- | --- |
| Script, yaşam döngüsü, giriş, vektör | `PlatformPlayer.cs`, `PlatformLevel.cs`, `MovementLab.cs` |
| Platform fiziği | Çift zıplama, coyote time, jump buffer, duvar zıplaması, hareketli platform |
| Çarpışma ve toplama | TileSet fizik poligonları, StaticBody2D, RigidBody2D, Area2D sinyalleri ve yıldız sayacı |
| Animasyon | Karakter SpriteFrames; kapıda AnimationPlayer ve AnimationTree |
| Kamera/harita | Sınırlı Camera2D, zoom, Parallax2D, 99 hücreli TileMapLayer |
| Oyun akışı | Düşman, can, puan, kilitli çıkış, kazanma/kaybetme ve yeniden başlatma |

.NET derlemesi sıfır uyarı ve hatayla geçti. Başsız Godot testleri 4/8 yönü, tile çarpışmasını, yatay hareketi, zıplamayı, saldırıyı, yıldız toplamayı ve kazanma/kaybetme sahnelerini doğruladı. Görsel ve gamepad kontrolleri için sahneler Godot editöründe F6 ile açılabilir.

Önceki sahne ve scriptlerde kullanıcının Godot editörüyle kaydettiği biçim değişiklikleri korunmuştur; Modül 5 dosyaları ayrı eklenmiştir.
