# Modül 8 — Arayüz, ses ve oyun hissi

## Çalıştırma

Godot .NET 4.8 ile `game/project.godot` dosyasını aç, C# projesini derle, `game/scenes/module8_polished_dungeon.tscn` sahnesini F6 ile çalıştır. Açılış menüsünden oyunu başlat. Ayarlar ve duraklatma için **Esc** kullan.

| Varsayılan tuş | İşlev |
| --- | --- |
| WASD | Hareket |
| Boşluk | Yakın saldırı |
| Q | 35 mana tüketen alan büyüsü |
| E | NPC etkileşimi |
| J | Görev günlüğü |
| R / N | Aynı tohumla tekrar / yeni tohum |
| 1 / 2 | NPC diyalog seçimi |
| Esc | Duraklat / devam et / ayarlardan dön |

Hareket, saldırı, büyü, etkileşim, günlük ve yeniden başlatma tuşları ayarlardan değiştirilebilir. Esc menü için ayrılmıştır. Ayarlar `user://module8_settings.json` dosyasında saklanır. `module7_dungeon.tscn` eski bağımsız sahne olarak kalır.

## Ders 71 — UI/UX

Can ve mana en üstte, boss canı hemen altında, görev durumu en altta yer alır. Kırmızı can, turkuaz mana, sarı altın ve pembe boss renkleri işlevleri ayırır. Hasar sayıları, vuruş parlaması, kısa sarsıntı ve ses oyuncuya anlık geri bildirim verir. Tuşlarla çalışan menü, yüksek kontrast ve azaltılmış hareket seçenekleri erişilebilirliği artırır. HUD'da büyük boşluklar ve 5×7 piksel harfler kullanılır.

## Ders 72 — Godot Control sistemi

`PolishedDungeon` bir `CanvasLayer` altında `Control` kökü oluşturur. Üst HUD ve alt görev paneli `NinePatchRect`, `HBoxContainer`, `VBoxContainer`, `Label`, `Button` ve `ProgressBar` kullanır. Arayüz kökünün ve panellerin anchor/offset değerleri farklı pencere boyutlarında yerleşimi korur. Ortak `Theme` bitmap fontu sağlar; kontrollerin renk ve çerçeveleri tema geçersiz kılmalarıyla ayarlanır. Ayarlar `ScrollContainer` içinde kalır.

## Ders 73 — Piksel arayüz paketi

`game/assets/module8/ui/` içinde panel, buton, slot, kalp, mana, altın, kılıç, ses ve parçacık görselleri ile 5×7 bitmap font vardır. Üç 16×16 çerçeve dokusu dokuz dilimli panellerde köşeleri bozmadan büyür. Font atlası ve `.fnt` dosyası `UiArtGenerator` tarafından yeniden üretilebilir; PNG dosyaları da depoda tutulur. Slot görselleri sağ alt köşedeki saldırı ve büyü kısayollarında kullanılır. Font Türkçe karakterleri içerir.

## Ders 74 — Menü ve ayarlar

Ana menü, duraklatma, yeniden başlatma ve çıkış akışı vardır. Ana, müzik ve efekt ses düzeyi üç ayrı kaydırıcıdır. Tam ekran, üç pencere çözünürlüğü, yüksek kontrast, hareket azaltma, retro ekran filtresi, Türkçe/İngilizce ve tuş atama ayarları kaydedilir. Tuş çakışmasında iki eylemin tuşları yer değiştirir. Ayar dosyası sürümlüdür ve okurken değerler doğrulanır. İngilizce seçimi menü, HUD, görev özeti ve temel bildirimleri çevirir.

## Ders 75 — Ses efektleri

`game/assets/module8/audio/` içinde vuruş, altın toplama, görev, ölüm, menü tıklaması ve boss için altı özgün 22.050 Hz, 16 bit mono WAV vardır. `examples/AudioForge` dalga biçimlerini oluşturur, baş/son geçişi uygular ve örnekleri en yüksek 0,86 genliğe normalize eder. Vuruşta gürültü ve alçalan kare dalga; toplamada yükselen kare dalga; görevde üç nota kullanılır. Dosyalar Audacity'de açılıp kesme, normalize etme ve yeniden dışa aktarma için uygundur.

**Araç kurulumu:** Bu bilgisayarda Audacity algılanmadı. [Resmî Windows indirme sayfasından](https://www.audacityteam.org/download/windows/) x86_64 sürümü kurulabilir. Kurulum dosyası yerel olarak sağlandığında kurulum ve doğrulama tamamlanabilir.

## Ders 76 — Oyun müziği

Menü için 120 BPM, savaş için 150 BPM özgün chiptune döngüleri vardır. Her biri melodi, üçgen bas, kick ve hi-hat katmanlarından oluşur. Melodiler `menu_source.mid` ve `battle_source.mid` kaynaklarında da bulunur; LMMS'e alınarak nota ve enstrüman değiştirilebilir. Oyun WAV döngülerini kullanır, müzik geçişlerinde kısa çapraz geçiş uygular.

**Araç kurulumu:** Bu bilgisayarda LMMS algılanmadı. [Resmî indirme sayfasından](https://www.lmms.io/download) Windows sürümü kurulabilir. Yerel kurulum dosyası sağlandığında program ve MIDI içe aktarma doğrulanabilir.

## Ders 77 — Godot ses yönetimi

`Module8Audio` `Master`, `Music`, `SFX` bus'larını oluşturur. Müzik ve menü sesi `AudioStreamPlayer`, dünyadaki vuruş ve ganimet sesleri `AudioStreamPlayer2D` kullanır. Ayar kaydırıcıları bus ses düzeyini ve sessizleştirmeyi günceller. Menü ile savaş müziği `Tween` aracılığıyla geçer. WAV kaynakları ileri yönde döngüye alınır.

## Ders 78 — Parçacıklar

`Module8Effects` sürekli boss ateşi, ölüm dumanı, hasar kıvılcımı, altın ve büyü efektlerini `CpuParticles2D` ile üretir. Boss ölümü için `GpuParticles2D` patlaması kullanır. Geçici düğümler süre sonunda serbest bırakılır; bu, art arda efektlerin sahnede birikmesini önler. Parçacık sayıları 9–55 aralığındadır. Azaltılmış hareket seçeneği sarsıntıyı ve zaman durdurmayı kapatır.

## Ders 79 — Game Feel

`Tween` bildirim, sayı ve ekran geçişlerini animasyonlaştırır. Hasar kısa kamera sarsıntısı, oyuncu parlaması ve 55 ms yavaşlatma ile vurgulanır. Dünya konumunda ses ve kayan hasar sayısı saldırının yerini belli eder. Menüden oyuna geçiş kısa siyah solmayla yapılır. Azaltılmış hareket seçeneği bu yoğun hareketleri devre dışı bırakır.

## Ders 80 — Shader ve ışık

Üç `canvas_item` shader bulunur: oyuncuda hasar parlaması, boss'ta bir piksel kontur, ekranda ayarlanabilir retro çizgiler. Oyuncuya `PointLight2D`, boss odasına `LightOccluder2D` gölge örnekleri eklenir. Retro filtre ayarlardan kapatılabilir; yüksek kontrastta otomatik kapanır. Bu efektler 2D piksel görüntünün okunabilirliğini korumak için düşük yoğunlukta tutulur.

## Modül sonu kontrolü

`game/scenes/module8_verifier.tscn` sahnesi ayar doğrulaması ve kaydı, arayüz/müzik/görsel kaynakları, ana menü, ayarlar, duraklatma, can ve boss efektlerini başsız Godot'ta sınar. Sonuç [durum belgesinde](modul-8-durum.md) kayıtlıdır. Godot API ayrıntıları için [NinePatchRect](https://docs.godotengine.org/en/stable/classes/class_ninepatchrect.html), [ses kanalları](https://docs.godotengine.org/en/stable/tutorials/audio/audio_buses.html) ve [CPUParticles2D](https://docs.godotengine.org/en/stable/classes/class_cpuparticles2d.html) belgelerine bakılabilir.
