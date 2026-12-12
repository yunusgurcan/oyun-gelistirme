# Modül 6 — Savaş, ilerleme ve kayıt

Oynanabilir çalışma sahnesi: `game/scenes/progression_arena.tscn`. Godot .NET'te `game/project.godot` dosyasını açın, **Build → Build Project** seçin; ardından arena sahnesini açıp **F6** ile çalıştırın. Bu arena Modül 5 platform bölümünden ayrı bir eğitim sahnesidir; önceki sahneler korunur.

## Kontroller ve hedef

| Tuş | İşlev |
| --- | --- |
| A/D veya sol/sağ ok, Space | Hareket ve zıplama |
| K veya sol fare, gamepad X | Donanımlı silahla saldırı |
| Tab | Kılıç → yay → asa geçişi |
| Q | Açıldıysa üçlü atış yeteneği |
| I | Envanter: çift tık kullan, sağ tık bırak, slotlar arasında sürükle |
| B, P, U | Mağaza; doğrudan iksir satın alma; silah geliştirme |
| T | Yetenek ağacı ve sunulan geliştirmeler |
| H | İlk iksiri kullan |
| Z/X/C | Kayıt slotu 1/2/3 |
| F5/F9 | Seçili slota kaydet / slotu yükle |
| R | Oyun bitince yeniden başlat |

Üç dalganın tüm düşmanlarını yenin. Her dalgada süre dolduktan ve bütün düşmanlar öldükten sonra sonraki dalga başlar. Son dalgada zafer kazanılır. Can sıfırlanırsa üretim durur ve oyun kaybedilir. Başlangıçta 40 can, iki iksir ve 15 altın vardır.

## Ders 51 — Can ve hasar sistemi

`HealthComponent.cs` bir Godot `Node` bileşenidir. `MaxHealth` Inspector'da değiştirilebilir, `Current` gerçek canı tutar. `TakeDamage`, `Heal`, `IncreaseMaximum` ve `Reset` canı yönetir. `InvulnerabilitySeconds` tekrar eden darbeyi kısa süre engeller; `Changed` ve `Died` olayları HUD ile ölüm akışını günceller. `progression_arena.tscn` içindeki `HealthBar` mevcut/maksimum canı gösterir. Deney: düşmana temas edin, hemen tekrar teması ve bekledikten sonraki teması karşılaştırın; H ile iyileşin.

## Ders 52 — Yakın mesafe savaş

Kılıç saldırısı `ProgressionArena.TryAttack()` içinde kısa ömürlü `AttackHitbox` oluşturur. Düşman sahnesindeki `Hurtbox` yalnızca uygun çarpışma katmanındaki saldırıyı alır. `CombatMath.Roll()` kritik vuruş olasılığını ve geri savurma vektörünü üretir. 0,35 saniye saldırı bekleme süresi vardır; 0,9 saniyelik pencere içinde art arda saldırılar 1–3 kombo hasarı verir. Üçüncü vuruş Modül 3'ün `combo_down` animasyonunu oynatır. Hasar alan düşman `ArenaEnemy` içinde knockback uygular. Deney: vuruşlar arasını kısa ve uzun tutarak hasar değişimini gözleyin.

## Ders 53 — Menzilli saldırı

`arena_projectile.tscn` gerçek `Area2D` mermi sahnesidir. `ArenaProjectile.cs` yön, hız, ömür, çarpışma ve hedefe dönüşü yönetir. Yay tek mermi ve 0,55 saniye atış aralığı kullanır. Asa üç mermi, 0,85 saniye aralık ve takip davranışı kullanır. `NearestEnemy()` mesafeye göre otomatik hedef seçer. Üçlü atış güçlendirmesi açıkken bir saniye boyunca menzilli saldırıya iki mermi eklenir. Deney: yay ve asayla aynı düşmana ateş edin; mermilerin sayısını ve izlemesini karşılaştırın.

## Ders 54 — Silah ve ekipman

`WeaponDefinition` hasar, menzil, hız, kritik oranı, mermi sayısı, takip ve geliştirme fiyatını tutar. `WeaponCatalog` kılıç, yay ve asayı tanımlar. `WeaponLoadout` donanımlı silahı, geliştirme seviyelerini ve tılsım saldırı bonusunu tutar. **Tab** silah değiştirir. **U** veya mağaza düğmesi altın harcayıp seçili silahı geliştirir; envanterde demir varsa fiyat dört altın azalır. Tılsımı envanterde çift tıklayarak kuşanabilirsiniz.

## Ders 55 — Envanter

`ItemDefinition` ve `ItemCatalog` iksir, demir, tılsım, altın verilerini tanımlar. `InventoryModel` sekiz slot, eşya başına üst yığın sınırı, ekleme, tüketme, bırakma ve taşıma/birleştirme işlemlerini yapar. Düşman yenilince iksir veya demir `LootPickup` olarak düşer; oyuncu temas edince çantaya girer. `InventoryPanel` ve `InventorySlotControl` görünür arayüzdür. Bir slota **çift tık** kullanır, **sağ tık** yere bırakır, sürükleyip başka slota taşırsınız. İksir yalnızca eksik can varken tüketilir. Deney: bir iksir satın alıp envanterdeki yığın sayısını inceleyin.

## Ders 56 — Deneyim ve seviye

`ExperienceModel` XP, seviye ve yetenek puanını tutar. Düşman ödülü `12 × dalga` XP'dir. Seviye eşiği `20 × seviye²` olarak artar; eşik geçildiğinde fazla XP sonraki seviyeye taşınır. Her yeni seviye +5 maksimum can, +2 saldırı ve bir yetenek puanı verir. `XpBar` bir sonraki eşiğe kalan ilerlemeyi gösterir. Deney: ilk iki düşmanı yenerek seviye artışını ve can çubuğunu gözleyin.

## Ders 57 — Yetenek ve güçlendirme

`SkillDefinition` aktif/pasif, bekleme süresi ve ön koşulu tanımlar. Başlangıçtaki üç kök yetenekten rastgele ikisi sunulur. **T** ile ağacı açıp sunulan bir yeteneği seçin. `Burst` aktif üçlü atış; `Guard` pasif savunma; `Vitality` +10 maksimum can verir. `Focus` için Burst, `Swift` için Guard gerekir. Burst'ün 5 saniye cooldown'u vardır. Düşman teması 1,5 saniyelik yavaşlama debuff'ı uygular. `SkillTreeModel` buff/debuff sürelerini ve kilitleri tutar. Deney: Burst'ü açıp asayla Q ardından K kullanın; mermi sayısındaki artışı görün.

## Ders 58 — Spawn ve dalgalar

`SpawnManager.cs` iki Godot `Timer` kullanır: biri düşman üretir, biri dalga süresini tutar. Üç spawn noktası ve kademesi rastgele seçilir. Düşman kotası `3 + 2 × dalga` olduğundan ilk üç dalgada 5/7/9 düşman vardır. Üretim aralığı kısalırken düşman canı ve hızı kademe ile artar. Son düşman öldükten sonra dalga süresi de dolmuşsa yeni dalga başlar. Deney: HUD'daki süreyi, dalga numarasını ve düşman hızını takip edin.

## Ders 59 — Puan ve ekonomi

`EconomyModel` puan, altın ve yüksek skoru yönetir. Düşman ödülü dalgaya göre `3 × dalga` altın; puan bunun on katı ve kritik bitirişte +5'tir. Mağazada iksir **12**, tılsım **35** altındır. Silah geliştirme fiyatı silaha ve mevcut geliştirme düzeyine göre artar; demir indirim sağlar. Satın alma önce altın ve envanter yeri kontrol eder. Bu fiyatlar ilk dalgadaki beş düşmanın 15 altın ödülü ve sonraki dalgaların artan getirisiyle karşılaştırılarak ayarlandı.

## Ders 60 — Kayıt sistemi

`ArenaSaveData` sürüm 1, slot, dalga, tamamlanma durumu, can, XP, beceriler, envanter, silah geliştirmeleri, altın, puan ve yüksek skoru taşır. `SaveService` veriyi JSON olarak `user://module6/slot_0.json`–`slot_2.json` dosyalarına yazar ve okur. `AutosaveTimer` her 20 saniyede seçili slota kayıt yapar; dalga sonunda da kayıt alınır. Yükleme sürümü, sayı aralıklarını, slotu, eşya yığınlarını ve yetenek ön koşullarını doğrular. Yüksek skor ayrı `high_score.json` dosyasında saklanır. Testler ayrı `user://module6_*_verifier` klasörlerini kullanır; normal oyun slotlarını değiştirmez.

## Modül sonu değerlendirmesi

1. Arena sahnesinde kılıçla kombo, yayla tek atış ve asayla üç takipli atış yapın.
2. Hasar alın, iksir kullanın ve can çubuğunu karşılaştırın.
3. Düşen eşyayı toplayın; slotlar arasında sürükleyin, kullanın ve bırakın.
4. Seviye atlayıp sunulan yeteneği seçin; mağazadan alışveriş yapıp silah geliştirin.
5. F5 ile slot 1'e kaydedin; altın veya eşya durumunu değiştirip F9 ile geri yükleyin.
6. Üç dalgayı tamamlayın; yüksek skoru ve yeniden başlatmayı kontrol edin.

Otomatik doğrulama için proje klasöründe PowerShell:

```powershell
$godot = "C:\Users\Gürcan\Desktop\oyun\tools\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64_console.exe"
& $godot --headless --path game res://scenes/module6_verifier.tscn
& $godot --headless --path game --script res://tests/module6_arena_smoke.gd
& $godot --headless --path game --script res://tests/module6_inventory_ui_smoke.gd
& $godot --headless --path game --script res://tests/module6_projectile_smoke.gd
& $godot --headless --path game --script res://tests/module6_progression_smoke.gd
& $godot --headless --path game --script res://tests/module6_death_smoke.gd
```

Godot API kaynakları: [Area2D](https://docs.godotengine.org/en/stable/classes/class_area2d.html), [Timer](https://docs.godotengine.org/en/stable/classes/class_timer.html), [Control drag and drop](https://docs.godotengine.org/en/stable/classes/class_control.html), [Saving games](https://docs.godotengine.org/en/stable/tutorials/io/saving_games.html).
