# Modül 7 durumu

**Tamamlandı:** Ders 61–70 için oynanabilir zindan sahnesi, tohumlu üretim, gelişmiş karo katmanları, yol bulma, düşman davranışları, boss, seçimli NPC konuşması, görev, denge tablosu ve otomatik doğrulama hazırlandı.

## Modül sonu değerlendirmesi

| Ölçüt | Sonuç |
| --- | --- |
| Bölüm prototipi, yönlendirme, risk ve ödül | Giriş, altınlı keşif odaları, boss ve çıkış |
| Terrain, alternatif/animasyonlu karo, özel veri ve katman | `DungeonTiles` ve üç `TileMapLayer` |
| Navigasyon ve takip | `NavigationRegion2D`, `NavigationAgent2D`, A*, görüş hattı, devriye |
| FSM ve beş düşman türü | Idle, Patrol, Chase, Attack, Hurt, Death; yakın, menzilli, hızlı, tank, destek |
| Boss | İki aşama, uyarı, çoklu mermi, can çubuğu, ödül |
| Prosedürel üretim | Tohum, odalar, koridorlar, erişilebilirlik kontrolü, ganimet |
| NPC, diyalog ve görev | İki seçenekli konuşma, görev günlüğü, tek seferlik ödül |
| Denge | Derinlik ölçeği, oyuncu seviyesi, dinamik zorluk, CSV ve ölçümler |

## Doğrulama

`dotnet build game/YildizToplayici.csproj --no-restore --nologo` ve Godot ile `game/scenes/module7_verifier.tscn` çalıştırılır. Doğrulayıcı beş farklı tohumda tekrar üretilebilirliği, erişilebilirliği ve A* yollarını; denge ve görev kurallarını; sahne katmanları, boss ve düşman kadrosunu denetler. Godot konsolunda `MODUL7_OK` ve sıfır çıkış kodu başarıyı gösterir. Oynanışın görsel ve klavye deneyimi için `module7_dungeon.tscn` sahnesi F6 ile ayrıca sınanabilir.

Önceki modüllerin ana sahnesi ve kullanıcı tarafından düzenlenmiş dosyalar korunmuştur.
