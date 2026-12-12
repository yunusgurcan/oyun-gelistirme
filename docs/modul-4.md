# Modül 4 — C# temelleri ve konsol RPG

Bu modülde Godot oyunundan bağımsız, aynı proje deposunda çalışan bir C# alıştırma oyunu vardır: `examples/ConsoleRpg`. Uzay kaşifi üç düşman dalgasını yener; kılıç, yay ve asa kullanır, iksir içer ve altın toplar. Her dosya birden fazla dersteki kavramı gerçek oyun akışında gösterir.

## Çalıştırma

Proje klasöründe PowerShell açın:

```powershell
dotnet run --project examples/ConsoleRpg/ConsoleRpg.csproj
dotnet run --project examples/ConsoleRpg/ConsoleRpg.csproj -- --demo
dotnet run --project examples/ConsoleRpg/ConsoleRpg.csproj -- --self-test
```

İlk komut etkileşimli oyunu açar. `yardım`, `durum`, `saldır`, `yay`, `büyü`, `iyileş`, `al`, `geri`, `envanter`, `sonraki`, `çık` komutları vardır. Türkçe karakter girişi mümkün değilse `yardim`, `saldir`, `buyu`, `iyiles`, `cik` yazılabilir. `--demo` oyunu otomatik tamamlar, `--self-test` kuralları doğrular. `sonraki` komutu ancak mevcut düşman yenilince ilerler. Mana bitince etkileşimli oyunda `yay` komutuyla silah değiştirilebilir.

## Ders 31 — C# temelleri

`BasicsLab.cs` dosyasında `const int MaximumLevel`, `string levelText`, `int level` ve `double healthGrowth` örnekleri bulunur. `int.TryParse` metni sayıya çevirir; `(int)Math.Round(...)` açık dönüşüm yapar. `CharacterStats` sağlık, saldırı, savunma ve manayı tek değer türünde tutar. `CreateStats("1")` başlangıç istatistiklerini üretir. Noktalı virgül, süslü parantez, yöntem ve tür bildirimlerini bu dosyada izleyin.

## Ders 32 — Operatörler ve koşullar

`DamageCalculator.Calculate` çıkarma ve bölme ile hasarı hesaplar, `Math.Max` en az bir hasar kuralını uygular. `DamageType` için `switch` ifadesi fiziksel, delici ve büyü direncini seçer. `BasicsLab.RankByScore` `if / else if / else` akışını gösterir. Karşılaştırma (`>=`, `<`) ve mantıksal (`||`, `&&`) operatörlerini `Domain.cs`, `Inventory.cs` ve `RpgGame.cs` içinde bulabilirsiniz. Deney: Zırhlı Drone'a kılıç ve yay hasarını karşılaştırın.

## Ders 33 — Döngüler

`WaveFactory.Create` `for` ile üç dalga üretir, ikinci dalga için `continue` kullanır. `RpgGame.RunDemo` düşman yaşadığı sürece `while` ile savaşır; oyun bitince `break` kullanır. `RunInteractive` en az bir komut okuyacak `do while` döngüsüdür. `RpgGame.Execute` içindeki `envanter` komutu çanta öğelerini `foreach` ile gezer. Alıştırma: `weapons.Select(...)` satırını bir `foreach` döngüsüyle tekrar yazın.

## Ders 34 — Metotlar

`Character.Heal(int amount = 5)` isteğe bağlı parametre ve `int` geri dönüşü gösterir. `Player.Attack(Enemy)` ile `Player.Attack(Enemy, IWeapon)` aynı ismin farklı parametreli iki sürümüdür. `IWeapon.Use` saldırıyı, `Inventory.UsePotion` iyileşmeyi uygular. Deney: `Heal(3)` ile `Heal()` çağrılarının sonuçlarını öz testte karşılaştırın.

## Ders 35 — Diziler ve koleksiyonlar

| Yapı | Dosya | Görevi |
| --- | --- | --- |
| `IWeapon[]` array | `SelfTest.cs` | Silah türlerini diziyle sınar |
| `List<Item>` | `Inventory.cs` | Çantadaki öğelerin sırası |
| `Dictionary<string,int>` | `Inventory.cs` | Öğe adından miktar bulma |
| `Queue<Item>` | `Inventory.cs` | Kazanılan ganimetin alınma sırası |
| `Stack<Item>` | `Inventory.cs` | Son eklemeyi geri alma |
| `HashSet<string>` | `Inventory.cs` | Keşfedilmiş benzersiz öğe adları |

`envanter`, `al` ve `geri` komutlarını kullanıp liste ve miktar değişimini gözleyin. `geri` yalnızca çantaya son eklenen öğeyi çıkarır; kazanılmış skoru geri almaz.

## Ders 36–37 — Nesneler, kapsülleme ve kalıtım

`Character` soyut temel sınıftır. `Player` ve `Enemy` bu sınıftan `base(...)` ile kurulur. `Health` ve `Mana` için `private set` kullanılır; değişimler `ReceiveAttack`, `Heal` ve `SpendMana` yöntemleri üzerinden gerçekleşir. `Describe` sanal (`virtual`) yöntemdir; iki alt sınıf `override` eder. `DamageCalculator` ve `WaveFactory` durum tutmayan `static` sınıflardır. Deney: `Enemy.Describe()` çıktısındaki ödül bilgisini bulun.

## Ders 38 — Polimorfizm ve arayüzler

`IWeapon` her silahın adını ve `Use` davranışını tanımlar. `Sword`, `Bow`, `Staff` aynı arayüzü farklı hasar türleriyle uygular. `Player`, bir `IWeapon` ve `Inventory` nesnesi içerir; bu, composition örneğidir. `Character` abstract class olduğu için doğrudan oluşturulmaz. `SelfTest` aynı `IWeapon[]` dizisinde üç saldırıyı çalıştırır. Deney: bir `Hammer : IWeapon` ekleyip hasarını test edin.

## Ders 39 — Delegate ve event

`GameMessage` açık delegate tanımıdır. `GameEvents.Message`, `EnemyDefeated` ve `LootFound` event'leri olayları dinleyen koddan ayırır. `Action<Enemy>` ve `Action<Item>` hazır delegate türleridir. `RpgGame` lambda ifadeleriyle düşman yenilince skor ve ganimet ekler. `SelfTest` içindeki `Func<Enemy,bool> armored` bir koşulu veri olarak taşır. Deney: sağlık değişimini `Character.HealthChanged` event'ine bağlayıp ekrana yazdırın.

## Ders 40 — İleri temeller ve değerlendirme

`SelfTest` silahları `Select` ile, dalgaları `Count` ile sorgular: bunlar LINQ örnekleridir. `Program.cs` hataları `try/catch` ile yakalar; `BasicsLab` ve `Domain` geçersiz girdide anlamlı exception üretir. `DamageType` ve `ItemKind` enum, `CharacterStats`, `Item`, `AttackResult` readonly record struct'tır. `SelfTest.Expect<T>` generic yöntemdir. `Enemy?` ve `Item?` nullable türlerdir. Tek sorumluluklu küçük sınıflar, özel alanlar ve açıklayıcı adlar temiz kod yaklaşımını gösterir.

Modül sonu için `--demo` sonucunun `DEMO BAŞARILI` ve skorun 13 olduğunu, `--self-test` sonucunun geçtiğini doğrulayın. Ardından etkileşimli oyunda üç dalgayı tamamlayın; hasar türleri, mana, iksir, ganimet ve `sonraki` komutlarının davranışını açıklayabilin. Godot ana sahnesi bu konsol alıştırmasından bağımsız çalışmaya devam eder.
