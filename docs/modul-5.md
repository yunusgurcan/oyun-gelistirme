# Modül 5 — Godot C# ile platform oyunu

Bu modül iki Godot sahnesi ekler:

- `game/scenes/platform_level.tscn`: yıldız toplama, düşman, engel, hareketli platform ve bölüm sonu olan oynanabilir platform bölümü.
- `game/scenes/movement_lab.tscn`: 4 ve 8 yönlü `CharacterBody2D` hareketlerini karşılaştırma alanı.

Godot .NET içinde `game/project.godot` dosyasını açın, **Build → Build Project** seçin. İstediğiniz sahneyi açıp **F6** ile çalıştırın. Ana sahne (`main.tscn`) önceki üstten görünümlü örnek olarak durur. Platform bölümünde **A/D veya sol/sağ ok** hareket, **Space veya yukarı ok** zıplama, **K veya sol fare tuşu** saldırıdır. Gamepad sol çubuk hareket, **A** zıplama, **X** saldırıdır. Havada ikinci kez zıplanabilir. Üç yıldız toplayıp en sağdaki kapıya varınca kazanılır. Can sıfırlanınca kaybedilir; sonuç ekranında **R/Enter** yeniden başlatır.

## Ders 41 — Godot C# script yapısı

`PlatformLevel.cs`, `PlatformPlayer.cs` ve diğer `game/scripts/module5/` dosyaları `Node2D`, `CharacterBody2D`, `Area2D` gibi Godot sınıflarından türeyen `partial` scriptlerdir. `[Export]` ile oyuncu hızı, ivme, zıplama kuvveti, coyote ve buffer süreleri Inspector'da görünür. `PlatformLevel` içindeki `PlayerPath` ve `TerrainPath` NodePath alanları, `_Ready()` içinde `GetNode<T>()` ile gerçek düğümlere çevrilir. Deney: `PlatformPlayer.MaxSpeed` değerini Inspector'da değiştirip hareket farkını gözleyin.

## Ders 42 — Node yaşam döngüsü

`PlatformPlayer` altı callback'i de gösterir: `_EnterTree()` gruba katılır; `_Ready()` sprite, kamera ve animasyon referanslarını alır; `_Process(delta)` kamera yakınlaştırmasını yumuşatır; `_PhysicsProcess(delta)` fizik hareketini yapar; `_Input()` fare konumundan nişan yönü hesaplar; `_ExitTree()` animasyon olay aboneliğini kaldırır. Bunlar farklı zamanlarda çağrılır; fizik hareketi `_PhysicsProcess` içindedir.

## Ders 43 — Input sistemi

`PlatformLevel.ConfigureInput()` çalışma anında Input Map'e `platform_left`, `platform_right`, `platform_jump`, `platform_attack` eylemlerini ekler. Eylemler klavye, fare ve gamepad olaylarıyla eşlenir. `Input.GetAxis()` yatay ekseni; `Input.IsActionJustPressed()` zıplama ve saldırı anını okur. `_Input()` fare hareketini alır. Giriş eşlemeleri bu modülde kodla kuruludur; kaynak proje ayarına kalıcı bir değişiklik yapılmaz. Deney: aynı zıplamayı Space ve gamepad A ile yapın.

## Ders 44 — Hareket matematiği

`PlatformPlayer` `Vector2` ile yön ve hızı tutar. `Normalized()` yönü birim uzunluğa getirir. `Acceleration * delta` ile hız kare hızından bağımsız değişir; yer çekimi `Gravity * delta` olarak eklenir. `Mathf.Lerp` yatay hız ve kamera zoom geçişinde kullanılır. `PlatformLevel.OnAttack()` `DistanceTo` ile düşmana yakınlığı ölçer. Deney: MaxSpeed ve Acceleration değerlerini ayrı ayrı değiştirip hızlanma süresini karşılaştırın.

## Ders 45 — CharacterBody2D

`platform_level.tscn` içindeki Player, `CharacterBody2D` ve `CollisionShape2D` içerir. Kod `Velocity` hesaplar ve `MoveAndSlide()` çağırır. `movement_lab.tscn` sahnesinde ok tuşlarıyla çapraz hareket edin; **Tab** 8 yön ile yalnızca 4 ana yön arasında geçiş yapar. Böylece aynı karakter gövdesinde iki kontrol yöntemi karşılaştırılır.

## Ders 46 — Platform mekanikleri

`PlatformPlayer.cs` içinde yer çekimi, ilk/ikinci zıplama, kenardan ayrıldıktan sonraki `CoyoteSeconds`, inişten hemen önce basılan tuş için `BufferSeconds` ve `IsOnWall()` ile duvar zıplaması vardır. `MovingPlatform.cs`, `AnimatableBody2D` konumunu fizik adımında sinüs eğrisiyle değiştirir. Deney: zıplama tuşuna platformdan çıktıktan hemen sonra ve yere inmeden hemen önce basın; ardından iki kez havada basarak çift zıplamayı deneyin.

## Ders 47 — Çarpışma sistemleri

`PlatformLevel.BuildTiles()` 16×16 atlasından `TileSet` oluşturur; zemin karolarına fizik poligonu verir. Zemin fizik katmanı **1**, oyuncu katmanı **2** ve sandık katmanı **4** kullanır. Bölümde ayrıca `StaticBody2D` duvar, `RigidBody2D` sandık, `Area2D` yıldız/tehlike/kapı/düşman bulunur. `StarPickup.BodyEntered` oyuncuyu algılar ve `Collected` olayı puanı artırır. `PatrolEnemy` temasla can azaltır. Deney: uzaktan saldırının düşmanı yenmediğini, yakından saldırının yendiğini görün.

## Ders 48 — Animasyon entegrasyonu

`AnimatedSprite2D` için `AnimationLibrary.Load()` önceki modülün PNG sprite sheet ve JSON sürelerinden `SpriteFrames` oluşturur. Platform oyuncusu idle, yürüyüş, zıplama ve kılıç saldırısını oynatır. Kapıdaki `AnimationPlayer` renk darbesini tanımlar; `AnimationTree` bu animasyonu çalıştırır ve ileri geçiş sistemine giriş sağlar. `AnimationTree` karakterin sprite animasyonlarını henüz yönetmez; bu bölümde kapı efektinde ayrı bir örnektir.

## Ders 49 — Kamera ve harita

Player altındaki `Camera2D` karakteri izler, sınırları 0–768 piksel arasında tutar ve hız değiştikçe 1.15–1.25 aralığında yakınlaşır. `Sky` adlı `Parallax2D` yıldızları daha yavaş kaydırır. `Terrain` adlı `TileMapLayer` Modül 3'te çizilen atlası kullanır; 99 hücreli zemin ve yükseltilmiş platformlar kodda yerleştirilir. TileSet fizik poligonları sayesinde harita karoları oyuncuyu taşır. Harita yerleşimini değiştirmek için `BuildTiles()` içindeki hücre aralıklarını düzenleyin.

## Ders 50 — İlk platform oyunu ve değerlendirme

Ana bölüm `platform_level.tscn` ile açılır. İki çukur, yükseltilmiş platformlar, hareketli platform, duvar, sandık, devriye drone'u ve beş yıldız vardır. Üç yıldız puan hedefidir; çıkış erken açılmaz. Can sıfırlanınca veya hedef tamamlanınca `platform_result.tscn` sahnesine geçilir. `PlatformRunState` sonucu bu geçişte tutar.

Modül sonunda şunları doğrulayın:

1. Movement Lab'de 4 ve 8 yönlü hareketi karşılaştırın.
2. Platform bölümünde yürüyün, iki kez zıplayın ve hareketli platforma çıkın.
3. Bir yıldız alın, drone'a saldırın, kapıya üç yıldızdan önce ve sonra dokunun.
4. Sonuç ekranından bölümü yeniden başlatın.
5. `game/tests/module5_smoke.gd`, `module5_movement_smoke.gd` ve `module5_loss_smoke.gd` testlerini çalıştırın.

PowerShell'de proje klasöründeyken otomatik testleri şu biçimde çalıştırabilirsiniz:

```powershell
$godot = "C:\Users\Gürcan\Desktop\oyun\tools\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64_console.exe"
& $godot --headless --path game --script res://tests/module5_smoke.gd
& $godot --headless --path game --script res://tests/module5_movement_smoke.gd
& $godot --headless --path game --script res://tests/module5_loss_smoke.gd
```

Godot API dayanakları: [2D movement](https://docs.godotengine.org/en/stable/tutorials/2d/2d_movement.html), [TileMapLayer](https://docs.godotengine.org/en/stable/classes/class_tilemaplayer.html), [TileSet](https://docs.godotengine.org/en/stable/classes/class_tileset.html), [AnimationTree](https://docs.godotengine.org/en/stable/classes/class_animationtree.html).
