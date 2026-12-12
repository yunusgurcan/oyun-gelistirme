# Oyun Tasarım Dokümanı — Yıldız Toplayıcı

**Sürüm:** 0.1 · **Durum:** Modül 1 taslağı. Sonraki modüllerde kullanıcı yönlendirmesine göre değiştirilebilir.

## 1. Konsept ve hedef

Oyuncu, küçük bir uzay kaşifini yöneterek sınırlı sürede yıldızları toplar. Her başarılı toplama puan kazandırır. Kısa oturumlarda temel hareket, hedef seçimi ve risk yönetimi sunan, üstten görünümlü 2D bir oyun.

**Hedef platform:** İlk olarak Windows masaüstü ve klavye. Godot .NET ve C# kullanılır. 320×180 iç çözünürlük 3 kat büyütülerek gösterilir.

## 2. Oyuncu ve hedef kitle

Basit kontrollerle 2D oyunlara yeni başlayan oyuncular. Tek oturum yaklaşık 1–3 dakika. Kontrol: yön tuşları; ileride WASD de eklenebilir.

## 3. Core gameplay loop

1. Oyuncu sahnede hareket eder.
2. Yıldızı bulur ve ona ulaşır.
3. Yıldız toplanır, puan artar ve yeni yıldız belirir.
4. Süre bitene kadar döngü tekrarlar; sonuç ekranı puanı gösterir.

**MVP:** Hareket eden karakter, bir yıldız, toplama algılama, puan ve süre. Modül 1 yalnızca hareket eden ilk sahneyi hazırlar.

## 4. Mekanikler ve kurallar

| Öğe | Tasarım |
| --- | --- |
| Hareket | 4 yönlü; çapraz hareket normalize edilir; hız 80 piksel/saniye |
| Sınırlar | Oyuncu ekran dışına çıkamaz |
| Yıldız | Temasla toplanır; puan +1; yeni konuma yerleşir |
| Süre | Öneri: 60 saniye; süre bitince tur durur |
| Kazanma | En yüksek puanı hedefleme; kesin eşik sonraki modülde belirlenecek |
| Kaybetme | Süre sonunda tur biter; ölüm sistemi ilk MVP'de yok |

## 5. Karakter ve düşman

**Oyuncu:** 16×16 piksel mavi tulumlu uzay kaşifi; şeffaf PNG hazırdır. **Düşman:** İlk MVP'de yok. Gelecek modüller isterse yavaş hareket eden, temasta zaman cezası veren bir devriye drone'u eklenebilir; davranışı ve görünümü henüz kesinleşmedi.

## 6. Görsel ve ses yaklaşımı

Sınırlı palet, koyu arka plan, yüksek kontrastlı mavi karakter ve altın yıldız. Piksel grafikler en yakın komşu filtreyle ölçeklenir. Sesler ilk MVP kapsamına alınmamıştır.

Modül 2'de `game/assets/module2/palette.gpl` ortak paleti, 8×8 yıldız, 16×16 ikonlar ve 32×32 karakter varyantları hazırlandı. Envanter ikonları sanat alıştırmasıdır; mevcut oynanış sahnesine bağlanmamıştır.

## 7. Teknik yapı

- Motor: Godot .NET 4.8; dil: C#; hedef framework: .NET 10.
- `game/scenes/main.tscn`: ilk sahne ve sahne ağacı.
- `game/scripts/Player.cs`: hareket ve ekran sınırı.
- `game/assets/characters/player.png`: 16×16 karakter.
- `game/project.godot`: çözünürlük ve proje ayarları.
- `examples/GameLoopDemo`: FPS ve delta time alıştırması.

## 8. Modül 1 kabul ölçütü

Godot .NET editörü sahneyi içe aktardı; C# derlemesi geçti. Sahne başsız modda açıldı ve otomatik test yön girdisiyle karakterin hareket ettiğini doğruladı. Görsel pencere ve editörde elle kontrol, kullanıcı alıştırması olarak kaldı.
