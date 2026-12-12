# Modül 3 — Piksel animasyonu ve dünya grafikleri

Bu modülün çalışma dosyaları `game/assets/module3/` içindedir. `art/generate_module3.ps1` bütün kaynakları yeniden üretir. Her animasyonun ayrı `.ase` dosyasında zaman çizelgesi, değişken kare süresi ve adıyla eşleşen bir tag bulunur. PNG sprite sheet'ler ve JSON verileri Godot içindir.

## Ders 21 — Animasyonun temel prensipleri

Bir **frame** tek bir resimdir; **frame rate** saniyedeki kare sayısıdır. Aynı kareler farklı sürelerle oynatılabilir: `idle_down` 180/180/140/280 ms, `run_down` altı adet 75 ms kare kullanır. `effects/bouncing_ball.ase` içindeki topun yüksekliği kareler boyunca 2→5→9→11→8→4 piksele değişir. Yere yakın karede boyu kısalarak squash, yükselişte uzayarak stretch anlatılır. Saldırı hazırlığı anticipation, kılıç izinin sonradan kaybolması follow through örneğidir. Idle, walk, run ve bazı efektler döngüdür; saldırı/hasar/ölüm bir kez oynar.

## Ders 22 — LibreSprite timeline ve onion skin

`game/assets/module3/character/idle_down.ase` dosyasını LibreSprite'ta açın. **Tab** ile Timeline'ı gösterin; alt sıradaki dört kareyi seçip sürelerini inceleyin. Bir kareyi kopyalayıp nefes pozunu bir piksel değiştirin. Onion Skin'i açarak önceki/sonraki karelerin üst üste görünümünden kaymayı kontrol edin. Timeline'daki `idle_down` etiketine bakın. Diğer `.ase` dosyalarının adları da kendi tag'larıdır. Özgün çalışmalarınızı ayrı adla kaydedin.

## Ders 23–27 — Karakter hareketleri

`character/explorer_sheet.png` 32×32 hücrelerden oluşur; her satır bir animasyon, her sütun bir karedir. `character/animations.json` satır, kare sayısı, süre ve döngü bilgisini taşır.

| Ders | Animasyonlar | Tasarım kararı |
| --- | --- | --- |
| 23 Idle | `idle_down/up/left/right` | Dört karede nefes salınımı, üçüncü karede göz kırpma |
| 24 Walk | `walk_down/up/left/right` | Contact ve passing pozları; sağ/sol, ön/arka yönleri |
| 25 Run/jump | `run_down`, `jump_down` | Altı hızlı koşu karesi; kalkış, tepe, iniş |
| 26 Attack | `sword_down`, `ranged_down`, `magic_down`, `combo_down` | Hazırlık, vuruş, iz, toparlanma; sekiz karelik kombo |
| 27 Damage/death | `hurt_down`, `knockback_down`, `stun_down`, `death_down`, `respawn_down` | Kısa tepki, geri savrulma, sersemleme, çöküş ve belirme |

Sekiz yönlü harekete giriş için çapraz yönde mevcut ön/yan kareleri karşılaştırın. Oyunun mevcut kontrolü dört yöndür. Karakter animasyonlarını Godot'ta görmek için `game/scenes/animation_gallery.tscn` sahnesini çalıştırın; **Tab** sayfa değiştirir. Ana sahne hareket ederken idle/walk animasyonlarını oynatır.

## Ders 28 — Efektler

`effects/effects_sheet.png` 16×16 hücreler ve sekiz satır içerir: `bouncing_ball`, `fire`, `smoke`, `water`, `explosion`, `magic`, `hit`, `particles`. Her efektin kaynak `.ase` ve JSON zamanlama bilgisi bulunur. Galerinin ikinci sayfası bunları oynatır.

## Ders 29 — Tileset

`tiles/world_tileset.png` 4×4 adet 16×16 karodan oluşur. Sıralama `tiles/tiles.json` içindedir: çimen, toprak, taş, duvar, su, yol, ağaç, bitki, dört çimen/toprak geçişi ve zindan zemini, duvarı, köşesi, kapısı. Temel doku karolarının kenarları tek renk tutularak tekrarlandığında dikiş yapmaması sağlanır; geçişler bunun istisnası olarak komşu zeminleri bağlar. Galerinin üçüncü sayfası karoları gösterir.

## Ders 30 — Dışa aktarma ve Godot

Karakter sheet'i 256 piksel genişliğinde, 32 piksel hücrelidir. Efekt sheet'i 96 piksel genişliğinde, 16 piksel hücrelidir. JSON satır ve süre bilgileri `AnimationLibrary.cs` tarafından `SpriteFrames` nesnesine çevrilir; PNG'ler Godot'a en yakın komşu filtreyle yüklenir. Kaynak `.ase` dosyaları LibreSprite'ta düzenlenebilir. Bir animasyonu değiştirince generator scriptini çalıştırmak kaynak çizimi yeniden oluşturur; kendi düzenlediğiniz varyantı ayrı adla saklayın. Oyuna eklenecek kalıcı elle çizimler için sheet/JSON dışa aktarımını ayrıca güncelleyin.

## Modül sonu değerlendirmesi

1. `idle_down.ase` içinde dört kareyi, kare sürelerini ve tag'i bulun; Onion Skin ile aradaki bir piksel farkını görün.
2. `bouncing_ball.ase` animasyonunda zemin temasını ve squash anını gösterin.
3. Galeride karakter, efekt ve tile sayfalarını açın; ana sahnede dört yöne yürüyün.
4. `animations.json` içindeki bir süreyi değiştirip Godot oynatımındaki farkı gözleyin.

Otomatik doğrulama: `art/verify_module3.ps1`; Godot: `game/tests/module3_smoke.gd` ve `game/tests/player_smoke.gd`.
