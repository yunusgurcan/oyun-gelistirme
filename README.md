# Yıldız Toplayıcı

Godot .NET ve C# ile geliştirilen küçük bir 2D piksel oyun. Yıldız toplama fikri için üstten görünümlü sahne, piksel sanat paketi, animasyonlar, platform bölümü ve savaş/ilerleme arenası hazırdır. `examples/ConsoleRpg` C# konularını çalışmak için bağımsız bir konsol oyunudur; sonraki modüller kullanıcı tarafından belirlenir.

## Klasörler

- `game/`: Godot proje dosyaları, sahneler, scriptler ve görseller
- `docs/`: oyun tasarım dokümanı ve modül notları
- `tools/`: Godot .NET ve LibreSprite kurulumları (Git deposuna alınmaz)

## Çalıştırma

`tools` altındaki Godot .NET 4.8 ile `game/project.godot` dosyasını açın. C# projesini derleyip F6 ile ilk sahneyi çalıştırın. Otomatik kontrol: `godot --headless --path game --script res://tests/player_smoke.gd` (Godot EXE'sinin tam yolunu kullanın). Godot'un yerel C# paketleri `NuGet.Config` içinde kaynak olarak ayarlıdır.

## Modül durumu

| Modül | Kapsam | Durum |
| --- | --- | --- |
| 1 | Oyun geliştirmeye giriş, araçlar ve ilk sahne | Devam ediyor |
| 2 | Piksel sanatı, LibreSprite, ikon ve karakter paketi | Çıktılar hazır; uygulama alıştırmaları bekliyor |
| 3 | Piksel animasyonu, efektler, tileset ve sprite sheet | Tamamlandı |
| 4 | C# temelleri ve konsol RPG | Tamamlandı |
| 5 | Godot C# ile hareket, fizik, animasyon ve platform oyunu | Tamamlandı |
| 6 | Savaş, envanter, XP, yetenek, dalga, ekonomi ve JSON kayıt | Tamamlandı |
| 7 | Zindan, ileri TileSet, navigasyon, düşman yapay zekâsı, boss, NPC ve denge | Tamamlandı |
| 8 | Arayüz, ses, müzik, parçacık, shader ve oyun hissi | Tamamlandı |
| 9 | SOLID, bileşenler, desenler, havuzlar, veri, servisler, performans ve test | Tamamlandı |
| 10 | Kullanıcı belirleyecek | Bekliyor |

Modül 1 ayrıntıları: [ders notları](docs/modul-1.md), [GDD](docs/GDD.md), [durum ve doğrulama](docs/modul-1-durum.md).

Modül 2 ayrıntıları: [ders notları](docs/modul-2.md), [durum](docs/modul-2-durum.md), [görsel önizleme](docs/modul-2-onizleme.png).

Modül 3 ayrıntıları: [ders notları](docs/modul-3.md), [durum](docs/modul-3-durum.md). Animasyon galerisi: `game/scenes/animation_gallery.tscn` (F6 ile açıp çalıştırın; Tab sayfa değiştirir).

Modül 4 ayrıntıları: [ders notları](docs/modul-4.md), [durum](docs/modul-4-durum.md). Konsol RPG: `dotnet run --project examples/ConsoleRpg/ConsoleRpg.csproj` (`-- --demo` otomatik oynatır, `-- --self-test` kuralları doğrular).

Modül 5 ayrıntıları: [ders notları](docs/modul-5.md), [durum](docs/modul-5-durum.md). Godot'ta `game/scenes/platform_level.tscn` veya `game/scenes/movement_lab.tscn` sahnesini açıp F6 ile çalıştırın.

Modül 6 ayrıntıları: [ders notları](docs/modul-6.md), [durum](docs/modul-6-durum.md). Godot'ta `game/scenes/progression_arena.tscn` sahnesini açıp F6 ile çalıştırın.

Modül 7 ayrıntıları: [ders notları](docs/modul-7.md), [durum](docs/modul-7-durum.md), [denge tablosu](docs/modul-7-denge.csv). Godot'ta `game/scenes/module7_dungeon.tscn` sahnesini açıp F6 ile çalıştırın.

Modül 8 ayrıntıları: [ders notları](docs/modul-8.md), [durum](docs/modul-8-durum.md). Yeni arayüzlü oyunu `game/scenes/module8_polished_dungeon.tscn` sahnesinden F6 ile çalıştırın.

Modül 9 ayrıntıları: [mimari ve ders notları](docs/modul-9.md), [durum](docs/modul-9-durum.md), [performans ölçümü](docs/modul-9-performans.csv). Modüler arenayı `game/scenes/module9_modular_arena.tscn` sahnesinden F6 ile çalıştırın; otomatik test sahnesi `game/scenes/module9_verifier.tscn`.

GitHub deposu: [yunusgurcan/oyun-gelistirme](https://github.com/yunusgurcan/oyun-gelistirme). Yerel `main` branch'i `origin/main` dalını izliyor.

Bu depo sandbox hesabında oluşturulduğu için kullanıcı PowerShell'inde gönderim komutu: `git -c "safe.directory=C:/Users/Gürcan/Desktop/oyun" push -u origin main`. Bu, genel Git ayarlarını değiştirmez.
