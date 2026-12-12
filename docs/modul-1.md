# Modül 1 — Ders notları ve uygulama

Bu notlar listedeki on dersi uygulama dosyalarıyla eşler. Okuyup alıştırmaları yapma kısmı kullanıcı tarafından tamamlanır.

## Ders 1 — Oyun geliştirmeye giriş

**1.1 Temel bileşenler:** Girdi, oyun durumu, kurallar, görsel/işitsel çıktı ve geri bildirim bir oyunu oluşturur. Bu projede girdi yön tuşları; durum oyuncu konumu; kural ekran sınırıdır.

**1.2 Game Loop:** Her turda girdi okunur, oyun durumu güncellenir, yeni durum çizilir. Godot bunu sahne ağacı ve `_Process` / `_PhysicsProcess` çağrılarıyla yönetir. Fizik tabanlı hareket için `_PhysicsProcess` kullanılır.

**1.3 FPS ve Delta Time:** FPS saniyedeki kare sayısıdır. Delta time iki güncelleme arasındaki saniyedir. Serbest güncellemede mesafe `hız × delta` olur; böylece farklı FPS değerlerinde yaklaşık aynı hıza ulaşılır. `examples/GameLoopDemo` bu hesabı gösterir. `CharacterBody2D.MoveAndSlide` fizik adımının süresini kendi uygular; `Player.cs` içinde hız yeniden delta ile çarpılmaz.

**1.4 Motor mantığı:** Motor sahneleri yükler, node ağacını yönetir, girdi ve çizimi işler; scriptler davranışı ekler. Godot'ta dosyaya kaydedilmiş sahne oyun çalışırken örneklenir.

**1.5 Aşamalar:** Fikir → küçük kapsam/MVP → prototip → oyun sistemleri → görsel/ses → test ve iyileştirme → dağıtım. Bu modül fikir ve prototip başlangıcını kapsar.

**1.6 Analiz:** Bir oyunda hedef, eylem, geri bildirim, zorluk artışı ve tekrar oynama sebebini ayrı ayrı inceleyin. Yıldız Toplayıcı için hedef puan, eylem hareket/toplama, geri bildirim puan artışı olarak planlandı.

## Ders 2 — Oyun türleri ve mekanikleri

**2.1 Türler:** Platform oyunu zıplama ve konumlama; bulmaca akıl yürütme; strateji kaynak yönetimi; arcade kısa ve tekrarlı beceri döngüleri kurar. İlk proje, kapsamı küçük tutmak için 2D arcade türünde tasarlandı.

**2.2 Mekanik:** Oyuncunun tekrar edilebilir eylemi ve kuralıdır. Hareket, toplama ve süre bu oyunun temel mekanikleridir.

**2.3 Core loop:** Hareket et → yıldızı bul → topla → puan al → yeni yıldızı ara. Döngü GDD'de tanımlıdır.

**2.4 MVP:** Oynanabilir fikri doğrulayan en küçük sürüm. Yıldız, puan ve süre eklenince MVP oluşacak; menü, düşman ve ses bekleyebilir.

**2.5 İlk fikir:** `docs/GDD.md` içinde Yıldız Toplayıcı fikri ve sınırları yazıldı. Kullanıcının sonraki modüllerde değiştirebileceği bir başlangıçtır.

## Ders 3 — Godot .NET kurulumu

**3.1** Geliştirme klasörleri `game/scenes`, `game/scripts`, `game/assets/characters`, `docs`, `examples` olarak oluşturuldu.

**3.2–3.3** Godot .NET 4.8 x86_64 paketi `tools/` altına kurulmuş ve `--version` ile doğrulanmıştır. Godot taşınabilirdir; mevcut EXE doğrudan çalışır.

**3.4–3.5** `game/project.godot` ve `game/scenes/main.tscn` hazırdır. Godot başsız editör modunda projeyi ve PNG'yi içe aktardı. Sahne başsız modda ve hareket testiyle çalıştı; F6 ile görsel kontrol yapılabilir.

## Ders 4 — .NET SDK ve VS Code

**4.1** .NET SDK 9.0.318 ve 10.0.401 yüklü; `dotnet --info` ile doğrulandı. Godot 4.8'in birlikte gelen C# paketleri .NET 10 hedeflediği için oyun projesi de .NET 10 hedefler.

**4.2** `examples/GameLoopDemo` bir C# konsol uygulamasıdır. `dotnet run --project examples/GameLoopDemo` ile FPS alıştırması çalışır.

**4.3** VS Code kurulu. C# ve Godot Tools eklentileri sistemde doğrulandı; `.vscode/extensions.json` bunları proje için de önerir.

**4.4** `.vscode/settings.json` Godot EXE yolunu VS Code için ayarlar. Godot'ta **Editor Settings → Dotnet → Editor** bölümünden harici editör olarak VS Code seçilmeli. Gerekirse **Text Editor → External** içinde VS Code yürütülebilir dosyası ve `{project} --goto {file}:{line}:{col}` bayrakları ayarlanır.

**4.5–4.6** İlk C# scripti `Player.cs` yazıldı. Godot'un sağladığı yerel NuGet paketleriyle proje .NET 10 için 0 hatayla derlendi. Sahneye bağlı script hareket testinden geçti.

## Ders 5 — LibreSprite

**5.1** LibreSprite 1.3 `tools/LibreSprite` içinde kurulu; `--version` ile doğrulandı.

**5.2** Program açıldığında tuval merkezde, araçlar solda, renk paleti altta ve katman/zaman çizelgesi alt bölgededir. Arayüz sürüme göre değişebilir; kurulum sonrası uygulamada incelenmeli.

**5.3** Kalem tek pikseli, silgi saydamlığı, boya kovası kapalı alanı, damlalık mevcut rengi seçer. Yakınlaştırmada pikselleri tek tek denetleyin.

**5.4** `game/assets/characters/palette.gpl` sınırlı karakter paletini içerir.

**5.5–5.6** 16×16 şeffaf karakter `player.png` olarak oluşturuldu ve sahneye bağlandı. LibreSprite ile düzenlenebilir `player.ase` dosyası da üretildi. PNG üretim kodu aynı klasördedir.

## Ders 6 — Git ve GitHub

**6.1–6.2** Git 2.55.0 kurulu; kullanıcı adı ve e-posta genel ayarlarda mevcut.

**6.3–6.5** Yerel Git deposu, `.gitignore`, ilk commit ve branch ayrıca doğrulama dosyasında kayıtlıdır.

**6.6–6.7** Kullanıcının verdiği GitHub adresi `origin` olarak ayarlandı. Bu ortamdan `github.com:443` bağlantısı kurulamadığı için gönderim yapılmadı; uzak depo içeriği doğrulanamadı.

## Ders 7 — Godot arayüzü

**7.1–7.6** Scene paneli node ağacını, Inspector seçili node özelliklerini, FileSystem proje dosyalarını gösterir. 2D alanı nesneleri yerleştirmek içindir. Output logları, Debugger hata ve çalışma bilgilerini gösterir. Godot'ta `Main → Player → Sprite2D` ağacını bu panellerde inceleyin.

**7.7** Project Settings içinde ana sahne, 320×180 viewport, 960×540 pencere ve uyumluluk renderer'ı `project.godot` dosyasında ayarlı. Piksel filtrasyonu sahne kökünde `Nearest` olarak ayarlandı.

## Ders 8 — Node ve Scene

**8.1–8.4** Node davranış/çizim birimidir; Scene kaydedilmiş node ağacıdır. Parent dönüşümleri child'ı etkiler. Bu projede Main ebeveyn; Player onun çocuğu; Sprite2D Player'ın çocuğudur.

**8.5** `Node2D` 2D konum/dönüşüm tabanı, `Sprite2D` PNG çizimi içindir. Player hareket için `CharacterBody2D` kullanır; o da `Node2D` soyundandır.

**8.6** Scene instancing bir sahneyi başka sahne içine tekrar kullanılabilir şekilde ekler. İleride yıldız ayrı scene olarak kaydedilip birden çok kez örneklenebilir.

**8.7** Signal olay bildirimidir. Yıldız için ileride `Area2D.BodyEntered` sinyaliyle toplama algılanacak.

**8.8** Basit `main.tscn` sahnesi oluşturuldu; başsız çalışma ve hareket testi geçti.

## Ders 9 — Koordinat ve çözünürlük

**9.1–9.2** Godot 2D sahnesinde başlangıç sol üsttür; X sağa, Y aşağı artar.

**9.3–9.4** Position konum, Rotation açı, Scale boyuttur. `Vector2(x, y)` iki ekseni birlikte temsil eder. Oyuncu başlangıcı `(160, 90)` ile ekran ortasıdır.

**9.5–9.6** İç çözünürlük 320×180, pencere 960×540. Viewport ölçeklemesi üç kat büyütme sağlar.

**9.7** Scene kökünde `texture_filter = 1` en yakın komşu filtresidir; karakterin keskin piksellerini korur. Tam sayı ölçek ve aynı en boy oranı piksel görüntüyü temiz tutar.

**9.8** Oyuncu ve yönerge etiketi sahneye konumlandırıldı. Oyuncu kenarlardan 8 piksel içeride tutulur.

## Ders 10 — GDD ve değerlendirme

**10.1–10.8** Konsept, platform, mekanikler, karakter, düşman önerisi, sanat tarzı, kurallar ve klasör mimarisi `docs/GDD.md` içinde.

**10.9** İlk sahne dosyası hazır; Godot içinde başsız çalıştırma ve hareket testi geçti. Editörde görsel kontrol yapılabilir.

**10.10** Modül sonu kontrol listesi ve eksikler `docs/modul-1-durum.md` içinde tutulur.
