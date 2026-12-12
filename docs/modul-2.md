# Modül 2 — Piksel sanatı ve LibreSprite

Bu modülün çizimleri `game/assets/module2/` klasöründedir. PNG dosyaları oyun için, ASE dosyaları LibreSprite içinde düzenleme için hazırlandı. [Büyük önizlemeyi](modul-2-onizleme.png) açarak görselleri en yakın komşu ölçekle inceleyin. Çizim alıştırmalarını gerçekten yapma ve kavramları öğrenme kısmı kullanıcıya aittir.

## Ders 11 — Piksel sanatının temel prensipleri

**11.1 Çalışma mantığı:** Her piksel bilinçli bir renk ve şekil kararıdır. Büyük fırça yerine tek piksel düzeyinde kenar, hacim ve okunabilirlik denetlenir.

**11.2 Boyut ve çözünürlük:** 8×8 nesne yalnızca silüet ve ana renkleri taşır; 16×16 ikon için az sayıda yüzey detayı, 32×32 karakter için ifade ve ekipman eklenebilir. Oyun içindeki 320×180 çözünürlük tam sayı katlarıyla büyütülür.

**11.3 Pixel clusters:** Tek başına gürültü yaratan pikseller yerine 2–5 piksellik tutarlı kümeler kurun. Envanter ikonlarının gövde renkleri ve gölgeleri kümeler halinde çizildi.

**11.4 Hizalama:** Kenarları piksel ızgarasına oturtun. Simetrik kalkan ve altın ikonunda merkez ekseni iki orta sütun arasındadır.

**11.5 Jaggies:** Düzensiz 1–1–3–1 merdiven kenarları göze takılır. Kılıç ağzında düzenli çapraz basamak, madeni parada dengeli yuvarlatılmış basamak kullanıldı. Görseli 800% büyütüp tek başına kalan pikselleri inceleyin.

**11.6 İlk 8×8 nesne:** `studies/star_8.png` ve `.ase` dosyasında yıldız var. Alıştırma: LibreSprite'ta yeni 8×8 tuval açıp yıldızı bakmadan yeniden çizin; PNG dışa aktarın.

## Ders 12 — LibreSprite araçları

**12.1 Kalem/silgi:** Kalem (B) ile tek piksel çizin; silgi (E) ile saydamlaştırın. 1 piksel fırça kullanın.

**12.2 Seçim:** Dikdörtgen seçim (M) ile ikonun bir bölgesini seçip taşıyın (V). Dönüşümden sonra kenarları elle temizleyin.

**12.3 Kova/damlalık:** Kova (G) kapalı alanı doldurur. Damlalık (I veya Alt) mevcut rengi seçer; `palette.gpl` renklerini kullanın.

**12.4 Geometrik araçlar:** Çizgi, dikdörtgen ve elips silüet taslağını hızlandırır. Sonrasında kenar basamaklarını ve tek pikselleri kalemle düzeltin.

**12.5 Simetri:** Kalkan veya iksir çizerken düşey simetri açıp ana silüeti kurun; ışık tek taraftan geldiği için gölge ve parlaklığı simetri kapalıyken ekleyin.

**12.6 Kısayollar:** B kalem, E silgi, G kova, I damlalık, M seçim, V taşıma, X ön/arka renk değiştirme, Tab zaman çizelgesi, Ctrl+Shift+N yeni katman, Ctrl+E aşağı birleştirme, Ctrl+S kaydetme. Kısayollar [LibreSprite 1.3 rehberinde](https://libresprite.dev/shortcuts/) doğrulandı.

## Ders 13 — Katmanlar ve tuval yönetimi

**13.1 Tuval:** İlk 16×16 RGBA/saydam tuval oluşturun. Boyut değiştirirken nesne oranını yeniden değerlendirin; resampling yerine gerektiğinde yeni tuval açın.

**13.2–13.3 Katman ve sıra:** `inventory/chest_layers.ase` üç ayrı katman içerir: ahşap gövde altta, metal çemberler ortada, altın kilit üstte. Kilit üstte olduğu için çemberlerin altında kalmaz.

**13.4 Görünürlük ve opaklık:** Dosyayı LibreSprite'ta açıp katmanların göz simgesini tek tek kapatın; metal katmanın opaklığını azaltıp sonucu inceleyin. Orijinal dosyayı korumak için farklı adla kaydedin.

**13.5 Birleştirme:** `inventory/chest.png` aynı sandığın düzleştirilmiş oyun görselidir. LibreSprite'ta bir kopyada Ctrl+E ile alt katmana birleştirmeyi deneyin; düzenlenebilir kaynağı koruyun.

**13.6 Çok katmanlı çizim:** Sandığın üç katmanını ayrı ayrı düzenleyin; çıktı PNG ve `.ase` dosyalarını yan yana karşılaştırın.

## Ders 14 — Renk teorisi

**14.1 Renk çemberi:** Yakın renkler uyum, karşıt renkler vurgu sağlar. Mavi karaktere karşı altın yıldız okunaklı odaktır.

**14.2 RGB/HSV:** RGB kanalları dosya rengini tanımlar. HSV'de hue renk ailesi, saturation doygunluk, value açıklıktır; gölgeyi yalnızca RGB'yi eşit azaltarak kurmayın.

**14.3 Sıcak/soğuk:** Altın ve ahşap sıcak; mavi ve çelik soğuktur. Bu ayrım envanter ikonlarını ayırt etmeye yardım eder.

**14.4 Kontrast/uyum:** Koyu kontur ve açık yüzey ayrımı 1:1 boyutta okunmalıdır. `inventory/inventory_sheet.png` dosyasını doğal boyutta da kontrol edin.

**14.5 Sınırlı palet:** `palette.gpl` içinde ortak 19 renk bulunur. Aynı mavi, çelik ve altın tonları farklı nesnelerde tekrar kullanılır.

**14.6 Hue shifting:** Işığa çıkarken mavi daha açık camgöbeğine, altın daha sarıya; gölgede mavi koyu laciverte, altın kızıl kahverengiye kayar. `studies/sphere.png` ve `inventory/gold.png` bunu gösterir.

**14.7 Özgün palet:** LibreSprite'ta `palette.gpl` dosyasını yükleyin; üç ana renk ailesini seçip bir yeni ton ekleyerek `palette-kisisel.gpl` adıyla kendi paletinizi oluşturun.

## Ders 15 — Kontur ve silüet

**15.1 Silüet:** `studies/gold_silhouette.png` yalnızca madeni paranın dış biçimini gösterir. Ne olduğuna karar vermek için önce küçük boyutta bakın.

**15.2 Dış kontur:** `inventory/gold.png` koyu tek piksellik dış çizgi kullanır. Kontur kalınlığı küçük ikonlarda tutarlı tutulur.

**15.3 İç kontur:** Kalkanın arma ayrımı ve sandığın kapak çizgisi iç sınırları tanımlar; her renk geçişine kontur eklenmez.

**15.4 Selective outlining:** Işığa bakan üst/sol kenarda daha açık, gölgedeki alt/sağ kenarda daha koyu sınır kullanın. Kalkan ve iksir örneklerinde bu etki görülebilir.

**15.5 Okunabilirlik:** Görseli 100% boyutta adlandırmaya çalışın. Şekil anlaşılamıyorsa ayrıntı eklemekten önce silüeti düzeltin.

**15.6 Konturlu/kontursuz:** `inventory/gold.png` ile `studies/gold_no_outline.png` dosyalarını aynı arka plan üzerinde karşılaştırın.

## Ders 16 — Işık ve gölge

**16.1–16.4:** Ortak ışık yönü sol üsttür. Üst/sol yüzey açık, alt/sağ yüzey koyudur; yansıyan ışık gölge kenarında küçük bir ara ton olabilir. Hacim için önce 3 değer (ışık, orta, gölge), sonra gerekiyorsa parlama ekleyin.

**16.5 Küre:** `studies/sphere.png` küresel gölgelendirme örneğidir.

**16.6 Küp:** `studies/cube.png` üst, ön ve sağ yüzeyleri ayrı değerlerle gösterir.

**16.7 Metal/ahşap:** `studies/metal.png` keskin, yüksek kontrastlı yansıma; `studies/wood.png` yönlü damar ve daha yumuşak değer değişimi kullanır.

## Ders 17 — Dithering teknikleri

**17.1–17.3:** Dithering iki rengin piksellerini örüntüyle karıştırarak ara ton algısı kurar. `studies/dither.png` içinde kontrollü dama deseni ve düz renk bölgeleri vardır. Her geçişe dither eklemek gerekmez.

**17.4 Yüzey dokusu:** Ahşap için yatay damar, metal için seyrek parlak çizgi kullanıldı. Dokunun nesnenin malzemesini anlatmasına dikkat edin.

**17.5 Anti-aliasing:** Piksel sanatında dış kenarı bulanık filtreyle yumuşatmak yerine, gerekiyorsa elle seçilmiş ara ton pikselleri kullanın. Godot sahnesi `Nearest` filtreyle gösterir.

**17.6 Dokulu nesne:** `studies/wood.png` üzerinde bir ek damar kümesi çizin; 100% boyutta gürültü oluşturuyorsa geri alın.

## Ders 18 — 16×16 nesne tasarımı

**18.1–18.6:** `inventory/` içinde sırasıyla `sword`, `shield`, `key`, `gold`, `potion`, `chest` PNG ve ASE dosyaları vardır. Her biri tam 16×16 saydam tuval kullanır.

**18.7 İkon paketi:** `inventory/inventory_sheet.png` altı ikonu 96×16 düzende birleştirir. Bu varlıklar ders örneğidir; oyunun mevcut sahnesine henüz yerleştirilmedi.

## Ders 19 — 16×16 karakter tasarımı

**19.1 Konsept:** Modül 1'deki uzay kaşifi temel karakterdir. Alternatif yeşil tulumlu sürüm `characters/explorer_16_alt.png` dosyasındadır.

**19.2–19.4 Oranlar ve anatomi:** Baş/vizör görsel odak, gövde alt yarı, ayaklar alt iki satırdadır. Yüz birkaç pikselde okunmalıdır.

**19.5–19.6 Kıyafet ve renk:** Tulum rengi alternatifte değişir; vizör, kontur ve altın göğüs detayı ortak tasarımı korur.

**19.7 Dışa aktarma:** Ana ve alternatif karakter PNG/ASE olarak mevcuttur. LibreSprite'ta şeffaf arka planla yeniden dışa aktarmayı deneyin.

## Ders 20 — 32×32 karakter tasarımı

**20.1 Anatomi:** 16×16 temel figür iki kat piksel ızgarasına taşındı; vizör, göğüs işareti, bot ve omuz alanları ayrıntılandırıldı.

**20.2 Pozlar:** `explorer_32_wave.png` el sallama pozudur; nötr poz `explorer_32_idle.png` dosyasındadır.

**20.3 İfadeler:** `explorer_32_happy.png` vizörde göz ve gülümseme pikselleri taşır.

**20.4 Zırh/kıyafet:** `explorer_32_armor.png` omuz ve gövde plakaları ekler.

**20.5 Işık/gölge:** Sol üst ışık, sağ alt koyu ton tüm varyantlarda korunur.

**20.6–20.7 Alternatifler ve paket:** Dört 32×32 PNG/ASE dosyası ve `characters/explorer_32_sheet.png` (128×32) paket olarak hazırdır.

**20.8 Değerlendirme:** [Modül 2 durum dosyasındaki](modul-2-durum.md) görsel kabul ölçütlerini inceleyin. LibreSprite'ta en az bir ikon ve bir karakter varyantını elle düzenleyip dışa aktardığınızda öğrenme alıştırmasını tamamlandı sayabilirsiniz.
