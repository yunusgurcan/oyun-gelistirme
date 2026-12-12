# Modül 7 — Zindan tasarımı ve yapay zekâ

## Oyna ve incele

Godot .NET 4.8 ile `game/project.godot` dosyasını aç, C# projesini derle, `game/scenes/module7_dungeon.tscn` sahnesini açıp **F6** ile çalıştır. Bu sahne önceki modüllerden bağımsızdır.

| Tuş | İşlev |
| --- | --- |
| WASD / oklar | Sekiz yönlü hareket |
| Boşluk | Yakın saldırı |
| E | Bilgeyle konuş / ödül al |
| 1 / 2 | Diyalog seçimi |
| J | Görev günlüğü |
| R | Aynı tohumla yeniden başlat |
| N | Sonraki tohumla yeni zindan |

Bilgeden görev al, üç düşmanı ve muhafızı yen, ödülü bilgeden al ve muhafız odasındaki sarı çıkışa git. Başlangıç tohumu `DungeonGame.Seed` Inspector alanından değiştirilebilir. Sarı eşkenar dörtgenler beş altın verir. Turkuaz işaret bilgeyi, kırmızı zırhlı karakter boss'u gösterir.

## Ders 61 — Level Design

`DungeonGenerator` giriş, keşif odaları ve boss odasını koridorlarla bağlar. Giriş odası güvenli başlangıçtır; sonraki odalarda altın ile düşman riski birlikte bulunur. Altın, NPC ve çıkış renkleri yön verir. Boss odası son hedef olarak ayrılır. Oda başına düşman sayısı ve derinlikle istatistikler artar. `Seed` sabitlenerek aynı prototip tekrar oynanır; `N` farklı bir düzen üretir. `DungeonMap.Reachable` bütün kilit noktaların erişilebilirliğini denetler.

## Ders 62 — İleri TileSet

`DungeonTiles` mevcut 16×16 zindan atlasını kullanır. `Floor`, `Walls`, `Decor` ayrı `TileMapLayer` düğümleridir. Zemin için terrain set, dört kenar bağlantı biti ve `SetCellsTerrainConnect` kullanılır. Alternatif aşınmış zemin, atlasın alternatif karosudur. `move_cost` özel veri katmanı zemin maliyetini saklar. Su animasyonunun dört karesi efekt atlasından döngüsel karo olarak ayarlanır. Köşe ve kapı karoları da atlas kaynağında bulunur. Bu örnek dekorun zeminden bağımsız düzenlenmesini gösterir.

## Ders 63 — Navigasyon

Yürünebilir her hücre `NavigationRegion2D` çokgenine eklenir. Düşmanlardaki `NavigationAgent2D` hedefi oyuncuya göre günceller ve kaçınma hızı üretir. `AStarGrid2D`, duvarları katı hücre yapıp odalar arası kesin karo yolunu hesaplar; ajan yolu uygun olduğunda kullanılır. `NextStep` yolu belli aralıklarla yeniler. Yakın düşmanlar birbirinden uzaklaşarak kalabalık sıkışmasını azaltır. Duvar çarpışmaları yatay bloklar halinde fizik gövdelerine dönüştürülür.

## Ders 64 — Takip

Algılama yarıçapı türün istatistiğidir. Mesafe ve karo temelli görüş hattı birlikte aranır. Görünür hedef için takip, kaybolan hedef için 2,5 saniye arama, sonra devriyeye dönüş vardır. Devriye noktası doğduğu yer çevresinde döner; duvar dışına çıkan nokta merkezle değiştirilir.

## Ders 65 — Sonlu durum makinesi

`DungeonEnemy.State`: `Idle → Patrol → Chase → Attack`; hasar `Hurt`, sıfır can `Death` durumuna geçirir. Saldırı öncesi uyarı, süre sonunda hasar ve bekleme süresi bulunur. Her geçişin zamanı sıfırlanır. `Death` yalnız bir kez ödül verir ve düşmanı kaldırır.

## Ders 66 — Gelişmiş düşmanlar

Yakın, menzilli, hızlı, tank ve destek türleri `DungeonBalance` tablosundan farklı can, hız, menzil, hasar ve ödül alır. Destek saldırırken yakındaki müttefikleri iyileştirir. Grup ayrışması üst üste binmeyi azaltır. Oda derinliği ile can ve hasar artar. Sayısal temel değerler [denge tablosunda](modul-7-denge.csv) yer alır.

## Ders 67 — Boss

Muhafız, önceki modülün 32×32 zırhlı piksel görselini kırmızı renkle kullanır. Saldırıdan önce büyük kırmızı uyarı gösterir. İlk aşama dört, canı yarıya inince ikinci aşama sekiz yöne mermi atar ve bekleme süresi kısalır. HUD'da can çubuğu görünür. Yenilince 75 temel altın, görev ilerlemesi ve çıkış yolu sağlar.

## Ders 68 — Prosedürel harita

`System.Random(seed)` aynı tohum için aynı oda ve koridorları üretir. Odalar boşluk bırakarak yerleştirilir; merkezler L biçimli koridorlarla bağlanır. Giriş, bilge, boss ve ganimet yürünebilir karo üstündedir. Kuyruk tabanlı erişilebilirlik araması ve A* yolu otomatik testte sınanır. `R` aynı tohumu, `N` yeni tohumu kullanır.

## Ders 69 — NPC ve görev

`NpcProfile`, `DialogueNode`, `DialogueChoice` bilgenin kimliğini ve iki kollu konuşmasını tutar. `E` konuşmayı başlatır; `1` kabul, `2` erteleme seçeneğidir. `QuestJournal` kabul, düşman sayısı, boss ve tek seferlik ödülü izler. `J` günlüğü açar. Oyuncu görevi geç alsa da önceki öldürmeler kabul sırasında hesaba katılır. Ödül 50 altın ile 30 can; çıkış ancak ödül alındıktan sonra kazanma koşulunu sağlar.

## Ders 70 — Denge ve değerlendirme

`DungeonBalance.For` oda derinliğiyle düşman istatistiklerini büyütür. Oyuncu her üç öldürmede bir seviye kazanır; maksimum can ve hasar artar. Zırh, gelen hasardan bir puan düşer. Ziyaret edilen oda sayısı zorluğu az artırır, ölüm sayısı azaltır; değer `0,85–1,30` arasında tutulur. `PlayMetrics` oda, öldürme, hasar, altın ve ölüm sayılarını toplar. Test için aynı tohum tekrar oynanıp bu ölçümler karşılaştırılabilir. Denge tablosu temel türleri ve ödülleri içerir. Modül sonu kontrolü [durum belgesindedir](modul-7-durum.md).

## Kod haritası

| Dosya | Görev |
| --- | --- |
| `game/scripts/module7/DungeonGenerator.cs` | Oda, koridor, erişilebilirlik, A* |
| `game/scripts/module7/DungeonTiles.cs` | Terrain, atlas, animasyon, katman |
| `game/scripts/module7/DungeonEnemy.cs` | Algılama, FSM, grup, boss saldırısı |
| `game/scripts/module7/DungeonBalance.cs` | İstatistik, diyalog, görev, ölçüm |
| `game/scripts/module7/DungeonGame.cs` | Oynanış, HUD, NPC, ödül, çıkış |
| `game/scripts/module7/Module7Verifier.cs` | Otomatik modül kontrolü |

Godot API ayrıntıları için [TileMapLayer](https://docs.godotengine.org/en/stable/classes/class_tilemaplayer.html), [TileSetAtlasSource](https://docs.godotengine.org/en/stable/classes/class_tilesetatlassource.html), [AStarGrid2D](https://docs.godotengine.org/en/stable/classes/class_astargrid2d.html), [NavigationAgent2D](https://docs.godotengine.org/en/stable/classes/class_navigationagent2d.html) ve [NavigationPolygon](https://docs.godotengine.org/en/stable/classes/class_navigationpolygon.html) belgelerine bakılabilir.
