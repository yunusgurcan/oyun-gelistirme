# Modül 9 — Modüler 2D oyun altyapısı

Bu modülün çalıştırılabilir örneği `game/scenes/module9_modular_arena.tscn` sahnesidir. Godot .NET editöründe sahneyi açıp F6 ile başlatın. Sahne, önceki modüllerin oynanışına dokunmadan ortak bileşenleri, veri kaynaklarını, servisleri ve nesne havuzlarını birlikte kullanır.

## 81 — SOLID prensipleri

- **Single Responsibility:** `VitalityComponent` yalnızca canı, `BagComponent` yalnızca eşya sayımlarını, `SessionSaveManager` yalnızca kayıt dosyasını yönetir. Bir sınıfa ikinci bir değişim nedeni ekleniyorsa ayrı bileşene çıkarın.
- **Open/Closed:** `IDamagePolicy` ve `ICombatStrategy` yeni hasar veya saldırı davranışı eklemeyi sağlar. `BonusDamageDecorator` mevcut hasar politikasını değiştirmeden bonus ekler.
- **Liskov Substitution:** `ICombatStrategy` uygulamaları aynı `Strike` sözleşmesini izler; menzil dışı veya başarısız saldırı 0 döndürür. Ranged ve melee davranışları `CombatComponent` içinde değiştirilebilir.
- **Interface Segregation:** `IHealth`, `IMovement`, `ICombat`, `IInventory` birbirinden ayrıdır. Bir tüketici yalnızca kullandığı işlemlere bağımlı olabilir.
- **Dependency Inversion:** `ActorFactory` olayları `IEventBus` üzerinden alır, `CombatComponent` davranışları arayüzlerden alır. Somut seçimleri kurulum yeri yapar.

## 82 — Component tabanlı mimari

`ModularActor`, Godot `CharacterBody2D` üstünde can, hareket, savaş ve envanter bileşenlerinden oluşur. Düşman ve oyuncu aynı bileşenleri kullanır; farklılıklar `ActorDefinition`, silah verisi ve strateji ile sağlanır. Bileşenler arası iletişim için tür güvenli `EventBus` ve doğrudan arayüz çağrıları kullanılır. Ölüm, hasar, toplama ve doğma olayları HUD/ödül/ses tarafına aktarılır. Abonelikler sahne çıkışında kapatılır.

## 83 — Tasarım desenleri I

- Observer: `EventBus.Subscribe<T>/Publish<T>` ve `IDisposable` abonelikler.
- Factory ve Abstract Factory: `ActorFactory` oyuncu ve düşman kurar; `IWaveFactory` yakın/uzak düşman ailesini üretir.
- Singleton sınırı: Godot `GameServices` autoload yalnızca sahneler arası servis köküdür; oynanış sınıfları olabildiğince arayüz ile çalışır.
- Command: `MoveCommand`, `AttackCommand` giriş eylemlerini temsil eder.

## 84 — Tasarım desenleri II

`EnemyBrain` durum desenini devriye, takip, saldırı ve geri çekilme durumlarıyla uygular. `Tick` algılama, geçiş ve eylem sırasını sabitler; `RangedBrain` yalnızca seçim kuralını değiştirir (Template Method). Yakın ve menzilli saldırı `ICombatStrategy` ile değiştirilebilir. `BonusDamageDecorator` bir hasar politikasını sarar. `LegacyCombatAdapter`, modül 6 `CombatMath` hesabını yeni sözleşmeye bağlar. Fabrika, olay sistemi, hasar politikası ve mermi üretimini aktöre verir (dependency injection).

## 85 — Object Pooling

`ObjectPool<T>` ön yükleme, alma, geri verme, aktif/boş sayımı ve geçersiz ikinci geri vermeyi denetler. `DungeonWaveFactory` sekiz düşman, arena 24 mermi ve 16 efekt ile başlar. Mobil modda mermi/efekt başlangıç sayısı 12/8 olur, aktif düşman sınırı 12'dir. Havuzun işlem başına tahsisini `B` tuşu ile ölçebilirsiniz. `PoolProfiler` aynı 20.000 veri nesnesini doğrudan üretme ve havuzdan alma yollarını karşılaştırır. Bu mikro ölçüm Godot düğümü oluşturma veya gerçek FPS kazancı anlamına gelmez; ayrıca havuzun `HashSet`/`List` işlemleri daha fazla CPU süresi kullanabilir.

## 86 — Veri odaklı mimari

`game/data/module9` içindeki `ActorDefinition`, `WeaponData`, `AbilityData` Godot özel Resource dosyalarıdır; dalga dengesi `balance.json` dosyasındadır. Her kaynak yüklenirken sınırları denetlenir. Yeni aktör veya silah için kod kopyalamak yerine Resource oluşturup fabrikaya verin. JSON şeması `Version` alanı ve geçerlilik koşulları ile sürümlenir.

## 87 — Autoload ve servis yaşam döngüsü

`project.godot` içindeki `GameServices` autoload; olay, oturum, kayıt, sahne geçişi, ses ve günlük servisi sağlar. `_Ready` sırasında kurulur, `_ExitTree` sırasında statik başvuru boşaltılır. Ses servisi ihtiyaç duyulana kadar modül 8 ses yöneticisini oluşturmaz. Kayıt `user://module9_session.json` konumundadır; verifier kendine ait ayrı kayıt kullanır.

## 88 — Performans

Arena HUD'ında saniyede bir FPS, draw call, statik bellek, aktif düşman ve mermi sayısı görünür. Profiler'da CPU frame süresi, fizik süresi, bellek ve çizim sayaçlarını kayıt altına alın; aynı sahnede mobil seçeneğini açıp karşılaştırın. Yapılan somut düzenlemeler: mermi/efekt/düşman havuzları, her fizik karesinde geçici snapshot dizisi oluşturmayan dolaşım, 0,2 saniyelik düşman algılama aralığı (mobilde 0,36), HUD metninin 0,1 saniyede bir yenilenmesi ve aktif düşman sınırı. Çarpışma katmanları oyuncu/düşman/duvar olarak ayrılır. Bu modülde GPU ve gerçek mobil cihaz ölçümü yapılmadı; bunlar hedef donanımda doğrulanmalıdır.

## 89 — Test ve hata ayıklama

`module9_verifier.tscn` şu durumları otomatik denetler: Observer aboneliği ve temizliği, Resource/JSON doğrulaması, servisler, kayıt turu, havuzun yeniden kullanımı, çift geri verme hatası, aktör bileşenleri, düşman fabrikası, ölüm ödülü, menzilli mermi, reset ve sahne aboneliklerinin temizlenmesi. Bir hata `MODUL9_FAIL` ve çıkış kodu 1 üretir. Beklenen başarı `MODUL9_OK` ve çıkış kodu 0'dır. Modül 6–8 verifier sahneleri regresyon kontrolü için yeniden çalıştırılır. Godot Debugger'da ilgili C# satırına breakpoint koyun; hata için stack trace ve `GameServices.Log.Report(context)` çıktısını rapora ekleyin. Rapor şablonu: sahne, tekrar adımları, beklenen/gerçek sonuç, Godot/.NET sürümü, log/stack trace.

## 90 — Refactoring ve teknik borç

Yeni altyapı `game/scripts/module9/` altında sözleşme, bileşen, desen, servis, havuz ve sahne denetimini ayrı dosyalarda tutar. Önceki modüllerin sınıfları topluca taşınmadı; yalnızca `CombatMath` adaptörle ve ses yönetimi servisle yeniden kullanıldı. Böylece çalışan modül 6–8 akışı korunur. Tekrarlanan aktör kurulumunu fabrika, tekrar eden yaşam döngüsünü bileşenler toplar. Sonraki teknik borçlar: yoğun düşman sayısında sahne tarafı profil, gerçek mobil cihaz testi, oyun içi silah/aktör veri editörü ve oturum kayıtlarının sürüm yükseltme yolu. Şablonu yeni oyuna taşımak için `module9` scriptlerini, `data/module9` örnek kaynaklarını ve `GameServices` autoload kaydını birlikte alın; sahneye özel görsel/ses yollarını projeye uyarlayın.

## Kontroller

WASD veya ok tuşları hareket, Space saldırı, Tab kılıç/yay, Q alan yeteneği, H iksir, F5 kayıt, F9 yükleme, R sıfırlama, B havuz ölçümü, Esc önceki oyun sahnesi.

## Doğrulama

```powershell
dotnet build game/YildizToplayici.csproj --no-restore --nologo
& $godot --headless --import --path game
& $godot --headless --path game res://scenes/module9_verifier.tscn
```

`$godot`, kurulu Godot .NET konsol uygulamasının tam yoludur. Başsız test, pencere/giriş/ses kalitesini öznel olarak değerlendirmez; bunlar F6 ile ayrıca incelenir.
