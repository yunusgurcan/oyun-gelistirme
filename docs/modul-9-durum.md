# Modül 9 durumu

**Çıktı hazır:** Oynanabilir modüler arena, tür güvenli olay sistemi, dört yeniden kullanılabilir aktör bileşeni, düşman davranışları, Resource/JSON tanımları, servis kökü, kayıt ve üç tür nesne havuzu.

| Ders | Somut çıktı | Durum |
| --- | --- | --- |
| 81 | Ayrı sorumluluklar, arayüzler, politika/decorator/adapter | Tamamlandı |
| 82 | Can, hareket, savaş, envanter bileşenleri | Tamamlandı |
| 83 | Observer, fabrika ailesi, command, sınırlı autoload | Tamamlandı |
| 84 | Durum, strateji, decorator, adapter, template method, bağımlılık verme | Tamamlandı |
| 85 | Generic, düşman, mermi ve efekt havuzu; tahsis karşılaştırması | Tamamlandı |
| 86 | Üç özel Resource türü ve doğrulamalı JSON dengesi | Tamamlandı |
| 87 | Oyun/sahne/kayıt/ses/olay servisleri ve yaşam döngüsü | Tamamlandı |
| 88 | HUD sayaçları, algılama aralığı, mobil sınır, geçici dizi azaltma | Uygulandı; cihaz ölçümü bekliyor |
| 89 | Birim ve entegrasyon denetimleri, modül 6–8 regresyonu, günlük | Tamamlandı |
| 90 | Dosya ayrımı, yeniden kullanılabilir örnek, borç listesi | Tamamlandı |

Yerel doğrulama: `dotnet build` 0 hata / 0 uyarı. `module9_verifier.tscn` çıktısı `MODUL9_OK`; modül 6–8 verifier sahneleri de başarıyla çıktı. Godot başsız çalışmasında Windows sertifika deposu uyarısı görüldü, test sonucunu etkilemedi.

20.000 nesnelik **mikro karşılaştırma**: doğrudan üretim 480.000 B / 1.791 tick; havuz 168 B / 15.536 tick; havuzda 64 nesne önceden oluşturuldu. Tek ölçümde tahsis düştü, işlem süresi arttı. Donanım, JIT ısınması ve gerçek Godot sahnesi farklı sonuç verebilir. FPS veya GPU iyileşmesi iddia edilmez. Ölçüm verisi `modul-9-performans.csv` dosyasındadır.

Oynanış için `game/scenes/module9_modular_arena.tscn` sahnesini F6 ile başlatın. Ayrıntılı mimari ve kontroller `modul-9.md` dosyasındadır. Önceden düzenlenmiş dört kullanıcı dosyasındaki kişisel değişiklikler korunmuştur; yalnızca `project.godot` içindeki yeni autoload bölümü bu modülün parçasıdır.
