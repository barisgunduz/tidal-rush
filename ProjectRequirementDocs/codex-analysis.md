> **Arşiv.** İlk inceleme ve tamamlanan 1 ile 5. aşamalar burada korunuyor. Bu dosyadaki eski durum tespitleri, 6. aşamadan sonraki öneriler ve açık görevler tarihsel kayıttır. Güncel sırayı [yol haritasından](ROADMAP.md), oyun kararlarını [seyir tasarımından](VOYAGE.md), uygulanan işleri [görev listesinden](BACKLOG.md) takip edin. Sıradaki görev 6.1, mevcut zorluk seviyesinin ölçülmesi.

Projeyi detaylı olarak inceledim. PRD, BRAND, BACKLOG ve README belgelerini, C# kodlarını, 15 bölümün verilerini, prefab yapısını, tasarım referanslarını ve Unity MCP üzerinden aktif sahneyi kontrol ettim.

**Genel değerlendirmem, oyunun temelinin oldukça iyi durumda olduğu.** Eşleştirme mekaniği, bölüm sistemi, kayıt sistemi ve yıldız kazanma altyapısı büyük ölçüde hazır. Şu anda en büyük eksik, oyuncunun ilerlediğini hissetmesini sağlayacak bölüm haritası ve bunun oyun akışına bağlanması.

Projeyi sıfırdan tasarlamaya gerek görmüyorum. Mevcut yapının üzerine devam edebiliriz.

# 1. Projenin mevcut durumu

Aşağıdaki yüzdeler kod ve proje yapısı üzerinden yaptığım yaklaşık tamamlanma değerlendirmesidir.

| Alan | İlerleme | Durum |
|---|---:|---|
| Temel eşleştirme mekaniği | %95 | 🟢 Hazır |
| Bölüm altyapısı | %90 | 🟢 Hazır |
| Kayıt sistemi | %75 | 🟡 Geliştirilmeli |
| Yıldız sistemi | %90 | 🟢 Hazır |
| Ana menü | %85 | 🟢 Büyük ölçüde hazır |
| Oyun ekranı | %80 | 🟡 Görsel kontrol gerekli |
| Kazanma ve kaybetme ekranları | %85 | 🟢 Büyük ölçüde hazır |
| Ayarlar | %90 | 🟢 Hazır |
| Duraklatma ve ipucu | %85 | 🟢 Büyük ölçüde hazır |
| Bölüm haritası | %10 | 🔴 Eksik |
| Oyun sonu akışı | %20 | 🔴 Eksik |
| Ses efektleri ve müzik | %10 | 🔴 Eksik |
| Zorluk dengesi | %40 | 🟡 Test gerekli |
| Mobil cihaz uyumluluğu | %35 | 🟡 Test gerekli |
| Mağaza ve yayın hazırlığı | %10 | 🔴 Eksik |

**Genel olarak oynanabilir ilk sürüm için yaklaşık %70, yayınlanabilir bir mobil oyun için yaklaşık %50 seviyesinde olduğumuzu düşünüyorum.**

Bu oranlar tahminidir. Gerçek cihaz ve oynanış testleri henüz bu incelemeye dahil değil.

---

# 2. Projenin teknik yapısı

## Unity altyapısı

| Özellik | Mevcut durum |
|---|---|
| Unity | 6000.5.9f1 |
| Render Pipeline | URP 2D |
| Input | New Input System |
| Dil | C# |
| Aktif Build Target | StandaloneWindows64 |
| Hedef platform | iOS |
| Referans çözünürlük | 941 × 1672 |
| Kayıt sistemi | PlayerPrefs |
| Font sistemi | TextMeshPro |
| Font ailesi | Manrope |
| Sürüm kontrolü | Git ve Git LFS |
| Unity MCP | Bağlı |

## Klasör yapısı

```text
TidalRush
├── Assets
│   ├── Art
│   │   ├── Backgrounds
│   │   └── Logos
│   ├── Fonts
│   │   └── Manrope
│   ├── Prefabs
│   │   ├── Card.prefab
│   │   └── UI
│   ├── Scenes
│   │   ├── MainMenu
│   │   ├── MainGame
│   │   └── Settings
│   ├── ScriptableObjects
│   │   ├── Level_01
│   │   ├── ...
│   │   └── Level_15
│   ├── Scripts
│   ├── Sprites
│   └── UI
│       └── Generated
├── ProjectRequirementDocs
│   ├── Screenshots
│   ├── PRD.md
│   ├── BRAND.md
│   └── BACKLOG.md
└── README.md
```

Klasörlerin ayrımı mevcut proje büyüklüğü için yeterli ve anlaşılır.

## Script yapısı

| Dosya | Sorumluluğu | Değerlendirmem |
|---|---|---|
| [GameManager.cs](../Assets/Scripts/GameManager.cs) | Oyun yönetimi, sayaç, kartlar, sonuçlar, ipuçları, yıldızlar | Fazla sorumluluk üstlenmiş |
| [CardIdentity.cs](../Assets/Scripts/CardIdentity.cs) | Kart kimliği, çevirme ve eşleşme animasyonu | İyi |
| [LevelData.cs](../Assets/Scripts/LevelData.cs) | Bölüm verileri | İyi, genişletilebilir |
| [ProgressData.cs](../Assets/Scripts/ProgressData.cs) | Bölüm ve yıldız kayıtları | Geliştirilmeli |
| [MainMenuController.cs](../Assets/Scripts/MainMenuController.cs) | Ana menü yönetimi | İyi |
| [SettingsController.cs](../Assets/Scripts/SettingsController.cs) | Ayarlar ve ilerleme sıfırlama | İyi |
| [SoundSettings.cs](../Assets/Scripts/SoundSettings.cs) | Ses tercihlerinin kaydedilmesi | Hazır |
| [ButtonContent.cs](../Assets/Scripts/UI/ButtonContent.cs) | Ortak buton içerikleri | İyi |

### Mimari açıdan dikkatimi çeken konu

`GameManager.cs` yaklaşık 1.160 satıra ulaşmış. Şu anda birçok sistemi tek başına yönetiyor.

- Kart oluşturma
- Kart eşleştirme
- Bölüm yükleme
- Zaman yönetimi
- Oyuncu girdileri
- İpucu
- Duraklatma
- Ses ayarları
- Yıldız hesaplama
- Kazanma ve kaybetme ekranları
- Arayüz güncellemeleri

Şimdilik çalışabilecek bir yapı. Ancak harita, yeni mekanikler ve daha fazla bölüm eklendikçe bakım maliyeti artacaktır.

İleride sorumlulukları aşağıdaki gibi ayırmayı öneriyorum.

```text
GameManager
├── BoardController
├── TimerController
├── GameplayHUDController
├── LevelProgression
├── StarRatingCalculator
├── HintController
└── AudioManager
```

Bu düzenlemeyi kontrollü ve ihtiyaç oldukça yapmak daha mantıklı.

---

# 3. Mevcut oyun mekanikleri

## Tamamlanmış özellikler

- ✅ Rastgele kart dağıtımı
- ✅ Dokunmatik ekran ve fare desteği
- ✅ Kart çevirme animasyonu
- ✅ Eşleşen kartların açık kalması
- ✅ Yanlış kartların kapanması
- ✅ Eşleşme animasyonu
- ✅ Hamle sayacı
- ✅ Eşleşme sayacı
- ✅ Geri sayım
- ✅ Son 5 saniyede turuncu uyarı ve animasyon
- ✅ Bölüm kazanma
- ✅ Bölüm kaybetme
- ✅ Yeniden deneme
- ✅ Sonraki bölümün kilidini açma
- ✅ Yerel ilerleme kaydı
- ✅ Bölüm bazlı yıldız kazanma
- ✅ En yüksek yıldızın kaydedilmesi
- ✅ İpucu sistemi
- ✅ Duraklatma
- ✅ Ses ve müzik tercihleri
- ✅ İlerlemeyi sıfırlama
- ✅ Çıkış onayı

Bunların kod ve sahne karşılıklarını inceledim. Bu oturumda Play Mode üzerinden tek tek çalıştırmadım.

## Eksik özellikler

- ❌ Bölüm haritası
- ❌ Açılmış bölümleri seçebilme
- ❌ Önceki bölümleri tekrar oynayabilme
- ❌ Haritada kazanılan yıldızları gösterme
- ❌ Bölüm geçiş animasyonu
- ❌ Bölüm bazlı en iyi süre kaydı
- ❌ Son bölüm tamamlandığında oyun sonu
- ❌ Gerçek ses efektleri
- ❌ Arka plan müziği
- ❌ İlk oyun öğreticisi
- ❌ Gerçek cihaz doğrulaması

---

# 4. Bölüm sistemi ve zorluk analizi

Unity MCP üzerinden 15 bölümün tamamının GameManager'a bağlı olduğunu doğruladım.

| Bölüm | Kart düzeni | Çift | Süre | İpucu | Rotasyon |
|---:|---:|---:|---:|---:|---|
| 1 | 4×4 | 8 | 60 sn | 3 | Yok |
| 2 | 4×4 | 8 | 50 sn | 3 | Yok |
| 3 | 4×4 | 8 | 45 sn | 3 | Yok |
| 4 | 4×4 | 8 | 38 sn | 2 | Yok |
| 5 | 4×4 | 8 | 32 sn | 2 | Yok |
| 6 | 4×4 | 8 | 27 sn | 2 | Yok |
| 7 | 4×4 | 8 | 23 sn | 1 | Yok |
| 8 | 4×4 | 8 | 20 sn | 1 | Yok |
| 9 | 4×4 | 8 | 17 sn | 1 | Yok |
| 10 | 4×4 | 8 | 15 sn | 0 | Yok |
| 11 | 4×5 | 10 | 15 sn | 0 | 180° |
| 12 | 4×6 | 12 | 15 sn | 0 | 180° |
| 13 | 5×6 | 15 | 15 sn | 0 | 90°, 180°, 270° |
| 14 | 6×6 | 18 | 15 sn | 0 | 90°, 180°, 270° |
| 15 | 6×7 | 21 | 15 sn | 0 | 90°, 180°, 270° |

## Burada önemli bir problem görüyorum

Özellikle son bölümlerin zorluğu çok hızlı artıyor.

| Bölüm | Hatasız bitirmek için gereken minimum dokunuş | Saniyede minimum dokunuş |
|---:|---:|---:|
| 1 | 16 | 0,27 |
| 5 | 16 | 0,50 |
| 10 | 16 | 1,07 |
| 11 | 20 | 1,33 |
| 12 | 24 | 1,60 |
| 13 | 30 | 2,00 |
| 14 | 36 | 2,40 |
| 15 | 42 | 2,80 |

15. bölümde oyuncunun hiç hata yapmadan bile 15 saniyede 42 karta dokunması gerekiyor. Üstelik kartların yerlerini başlangıçta bilmiyor.

Mevcut kodda yanlış eşleşme başına 0,7 saniye bekleme bulunuyor. Beş yanlış eşleşme bile 3,5 saniyelik bekleme oluşturuyor.

Bu nedenle son bölümlerin aşırı zor olma ihtimali yüksek.

**15 saniyelik alt sınırı koruyarak kart sayısı arttığında süreyi yeniden değerlendirmeyi öneriyorum.** Kesin değerleri oynanış testlerinden sonra belirlemeliyiz.

## Rotasyon problemi

Kartların eşleşmesi hem ikon hem de dönüş açısına bağlı.

Pusula ikonunun piksel yapısını da kontrol ettim. 180 derece çevrildiğinde örneklenen şeklin yaklaşık %96'sı örtüşüyor.

Oyuncu birbirine neredeyse tamamen benzeyen iki pusulayı seçtiğinde oyun bunları farklı kartlar olarak değerlendirebilir.

Bu durum özellikle 11. bölümden itibaren oyuncuda hatalı eşleşme algısı oluşturabilir.

Önerilerim:

- Simetrik ikonlarda rotasyonu sınırlandırmak.
- Daha fazla deniz temalı ikon eklemek.
- Rotasyon mekaniğini yalnızca yönü kolay anlaşılabilen ikonlarda kullanmak.
- Yeni mekanik geldiğinde oyuncuya kısa bir açıklama göstermek.

---

# 5. İlerleme sistemi nasıl olmalı?

Bence projenin şu anda en önemli geliştirme alanı burası.

## Mevcut akış

```text
Ana Menü
    │
    ▼
Son Açılan Bölüm
    │
    ▼
Oyun
    │
    ├── Kazandı → Continue → Sonraki Bölüm
    │
    └── Kaybetti → Retry → Aynı Bölüm
```

Oyuncu ilerliyor ama ilerlediği yolu göremiyor.

## Önerdiğim akış

```text
                   ANA MENÜ
                      │
                      ▼
                BÖLÜM HARİTASI
                      │
                      ▼
                 BÖLÜM SEÇİMİ
                      │
                      ▼
                     OYUN
                      │
             ┌────────┴────────┐
             ▼                 ▼
          KAZANDI           KAYBETTİ
             │                 │
       Yıldız Kazanımı     Sonuç Bilgisi
             │                 │
             └────────┬────────┘
                      ▼
                BÖLÜM HARİTASI
                      │
           İlerlemenin Gösterilmesi
                      │
                      ▼
             Oyna / Tekrar Dene
```

Her oyun sonrasında haritada ilerlemenin gösterilmesini istediğin için kazanma ve kaybetme sonuçlarının ikisini de haritaya bağlamayı öneriyorum.

### Oyuncu kazandığında

- Kazandığı yıldızları görür.
- İlerlemesi kaydedilir.
- Harita açılır.
- Tamamladığı bölümde yıldızlar belirir.
- Sonraki bölüme giden yol aydınlanır.
- Kilit açılma animasyonu oynar.
- Harita yeni bölüme odaklanır.
- Oyuncu Play butonuyla devam eder.

### Oyuncu kaybettiğinde

- Kaç çifti eşleştirdiğini görür.
- Harita mevcut bölümüne odaklanır.
- Yeni bölüm açılmaz.
- Önceki başarıları korunur.
- Retry butonuyla hızlıca yeniden deneyebilir.

### Oyuncu eski bir bölümü oynadığında

Örneğin 10. bölüme ulaşmış bir oyuncu 3. bölüme geri dönebilir.

- Daha yüksek yıldız kazanabilir.
- Süre rekorunu geliştirebilir.
- İlerlemesi 10. bölümde kalır.
- Daha önce açtığı bölümler kilitlenmez.

Bu özellik tekrar oynanabilirlik açısından önemli.

---

# 6. Bölüm haritası tasarımı

Elimizde bunun için hâlihazırda onaylanmış bir referans var.

[SS7 - Level Map tasarımını aç](Screenshots/SS7%20-%20Level%20Map.png)

Bu tasarımın genel yönünü beğendim. Deniz feneri, denizin üzerinde kıvrılarak ilerleyen yol ve parlak bölüm noktaları oyunun kimliğiyle uyumlu.

## Önerdiğim harita özellikleri

| Özellik | Açıklama |
|---|---|
| Dikey kaydırma | 15 ve daha fazla bölüm desteklenir |
| Tamamlanmış bölüm | Turkuaz çerçeve ve kazanılmış yıldızlar |
| Aktif bölüm | Belirgin işaretçi ve hafif parlama |
| Kilitli bölüm | Soluk renk ve kilit simgesi |
| İlerleme yolu | Tamamlanan yollar aydınlanır |
| Otomatik odaklanma | Son açılan bölüme kaydırılır |
| Bölüm seçimi | Açılmış bölümler tekrar oynanabilir |
| Toplam yıldız | Örneğin 27/45 |
| İlerleme bilgisi | Örneğin 9/15 |
| Ayarlar | Haritadan erişilebilir |
| Geri dönüş | Ana menüye dönülebilir |

Haritayı ayrı bir `LevelMap` sahnesi olarak oluşturmayı öneriyorum.

```text
Assets
├── Scenes
│   └── LevelMap.unity
├── Prefabs
│   └── UI
│       └── LevelNode.prefab
└── Scripts
    ├── LevelMapController.cs
    ├── LevelNodeUI.cs
    └── LevelProgression.cs
```

Bölümler verilerden otomatik oluşturulmalı. Böylece sonraki aşamada 16. veya 50. bölümü eklediğimizde haritayı yeniden tasarlamak zorunda kalmayız.

### Referans tasarımda dikkat edilmesi gerekenler

- SS7'de 2. bölüm numarası atlanmış.
- Üst bölümde enerji göstergesi bulunuyor ancak projede enerji sistemi yok.
- Aktif bölüm turuncu gösterilmiş fakat BRAND belgesi turuncuyu süre baskısı ve uyarılara ayırıyor.

İlk sürümde enerji sistemi eklemeyi düşünmüyorum. Oyuncunun istediği kadar tekrar deneyebilmesi daha iyi olur. Aktif bölüm rengi konusunda da mevcut marka kurallarını koruyarak tasarım kararını netleştirebiliriz.

---

# 7. Yıldız ve kayıt sistemi

Backlog'da yıldız sistemi yapılmamış görünüyor. Fakat kodda uygulanmış.

## Mevcut yıldız hesaplaması

| Kriter | Ağırlık |
|---|---:|
| Kalan sürenin toplam süreye oranı | %40 |
| Minimum hamlenin yapılan hamleye oranı | %60 |

| Hesaplanan puan | Kazanılan yıldız |
|---|---|
| %75 ve üzeri | ⭐⭐⭐ |
| %45 ile %75 arası | ⭐⭐ |
| %45 altı | ⭐ |

Kazanılan en yüksek yıldız `PlayerPrefs` ile saklanıyor.

Bu sistemi haritada doğrudan kullanabiliriz.

## Kayıt sisteminde geliştirilmesi gerekenler

| Veri | Şu anda | Önerilen |
|---|---|---|
| En ileri açılan bölüm | ✅ | Korunsun |
| Bölüm başına en iyi yıldız | ✅ | Korunsun |
| En iyi tamamlanma süresi | ❌ | Eklensin |
| En az hamle | ❌ | Eklensin |
| Seçilen bölüm | ❌ | Oturum içinde tutulsun |
| Toplam yıldız | ❌ | Mevcut yıldızlardan hesaplansın |
| Tamamlanan bölüm sayısı | ❌ | Kayıtlardan hesaplansın |
| Tüm bölümlerin tamamlanması | ❌ | Son bölüm başarısından belirlensin |
| Ses tercihleri | ✅ | Korunsun |
| Müzik tercihleri | ✅ | Korunsun |

Burada kritik nokta, **oyuncunun ulaştığı en ileri bölüm ile oynamak için seçtiği bölümün ayrılması.**

Şu anda [GameManager.cs](../Assets/Scripts/GameManager.cs) açılış sırasında doğrudan en ileri bölümü yüklüyor. Harita sisteminin çalışması için bu davranışı düzenlememiz gerekiyor.

---

# 8. Tespit ettiğim teknik eksikler

## 🔴 Yüksek öncelikli

### 8.1. Son bölüm sonsuz şekilde tekrarlanıyor

[GameManager.cs](../Assets/Scripts/GameManager.cs) içerisinde 15. bölüm kazanıldığında Continue butonu tekrar 15. bölümü açıyor.

Bunun yerine tüm bölümlerin tamamlandığını gösteren bir ekran hazırlanmalı.

Örneğin:

```text
       ALL LEVELS COMPLETE

           ★ 38 / 45

          15 / 15 Levels

          LEVEL MAP
          MAIN MENU
```

Oyuncu eksik yıldızlarını tamamlamaya devam edebilir.

### 8.2. Harita bağlantısı görsel olarak mevcut ama işlevsiz

Unity MCP üzerinden kazanma panelinde `LevelMapLink` nesnesini buldum.

İçerisinde ikon ve yazı mevcut. Ancak nesne üzerinde Button bileşeni yok ve haritaya yönlendiren bir kod bulunmuyor.

Yani bu özellik için önceden görsel hazırlık yapılmış.

### 8.3. Mobil ekran oranlarında kartların taşma riski

Oyun kamerası sabit 9:16 referansına göre hesaplanıyor.

Güncel uzun ekranlı telefonlarda kullanılabilir kamera genişliği daralabilir. Kartların ekran kenarlarına fazla yaklaşması veya kesilmesi mümkün.

Şunları doğrulamalıyız.

- 9:16
- 9:19.5
- 9:20
- Tablet ekranları
- Çentikli ekranlar
- Safe Area sınırları

### 8.4. Bölüm sayısı iki farklı yerde sabit tanımlanmış

Hem `GameManager` hem de `ProgressData` içerisinde `MaxLevel = 15` bulunuyor.

Yeni bölüm eklerken birinin unutulması hataya yol açabilir. Bölüm sayısını tek kaynaktan yönetmek daha sağlıklı olacaktır.

## 🟠 Orta öncelikli

### 8.5. Duraklatma sırasında animasyonlar devam edebilir

Duraklatma mantığı sayacı ve oyuncu girişini durduruyor. Ancak ipucu ve yanlış eşleşme beklemelerini yöneten coroutine'ler duraklatma durumunu kontrol etmiyor.

İpucu görüntülenirken oyun duraklatılırsa oyuncu ipucunu kaybedebilir.

### 8.6. Hızlı Retry sırasında eski işlemler devam edebilir

Süre yanlış eşleşme veya ipucu gösterimi sırasında biterse eski coroutine'ler yeni bölüm oluşturulduktan sonra çalışmaya devam edebilir.

Bu durumda eski kart referanslarına erişim veya yeni turun giriş kilidinin etkilenmesi riski bulunuyor. Play Mode'da özellikle test edilmeli.

### 8.7. Kaybetme ekranındaki istatistikler

Şu anda kaybetme panelinde:

- `BEST THIS LEVEL` mevcut denemedeki eşleşme sayısını gösteriyor.
- `TIME REACHED` kalan süreyi gösterdiği için süre dolduğunda 00:00 oluyor.

Bu bilgiler oyuncuya yeterince anlamlı geri bildirim sağlamıyor.

Yerine şu değerleri öneriyorum.

- Matches Found
- Best Matches
- Moves
- Pairs Remaining

### 8.8. İpucunun yıldız puanına etkisi

Mevcut ipucu sistemi eşleşen iki kartı 1,5 saniye gösteriyor ve hamle sayısını artırmıyor.

Bu nedenle oyuncu ipucu kullanarak yüksek yıldız elde edebilir. Bunun bilinçli bir oyun tasarımı kararı olarak değerlendirilmesi gerekiyor.

---

# 9. Görsel tasarım değerlendirmesi

Mevcut tasarımın korunmaya değer bir kimliği var.

- Koyu lacivert deniz teması
- Deniz feneri
- Turkuaz vurgular
- Krem renkli açık kartlar
- Denizcilik ikonları
- Manrope yazı ailesi

Bence tasarımın tamamını değiştirmeye gerek yok. Öncelikle mevcut kimliği daha tutarlı ve canlı hale getirebiliriz.

## Ekran bazında önerilerim

| Ekran | Yapılabilecek iyileştirmeler |
|---|---|
| Ana Menü | Logo ve başlık dengesi, buton derinliği, hafif arka plan hareketleri |
| Gameplay | Kart kenarları, eşleşme parlaması, sayaç okunabilirliği |
| Level Complete | Sıralı yıldız animasyonu, kişisel rekor bildirimi |
| Level Failed | Daha anlamlı istatistikler, hızlı tekrar deneme |
| Settings | Mevcut tasarım büyük ölçüde korunabilir |
| Pause | Ses kontrolleri ve arka plan geçişi |
| Level Map | Hareketli ilerleme yolu, yıldızlar, kilit açılma animasyonu |

## Oyun hissini iyileştirecek küçük dokunuşlar

- Başarılı eşleşmede kısa turkuaz parlama
- Hatalı eşleşmede hafif görsel tepki
- Yıldızların sırayla dolması
- Yeni bölüm açılma animasyonu
- Butonlara basıldığında hafif ölçek değişimi
- Deniz fenerinde yavaş ışık hareketi
- Hafif dalga animasyonu
- İsteğe bağlı titreşim geri bildirimi

Bunların tamamı mevcut sade tasarım dilini koruyarak uygulanabilir.

---

# 10. Mevcut BACKLOG'daki yanlış ve eski bilgiler

[BACKLOG.md](BACKLOG.md) güncel kodun gerisinde kalmış.

| Madde | Belgede görünen durum | Gerçek durum |
|---|---|---|
| 4 | New Game ve Continue tamamlandı | Tek dinamik Play/Continue butonu var |
| 9 | README yapılacak | Mevcut, güncellenmeli |
| 10 | .gitignore yapılacak | Mevcut |
| 11 | Git LFS değerlendirilecek | Aktif, 58 dosya takip ediliyor |
| 21 | Gameplay tasarımı yapılacak | Pusula deseni ve HUD'un önemli kısmı uygulanmış |
| 22 | Back to Menu bağlı değil | Kodda ve sahnede bağlı |
| 26 | İpucu sistemi tamamlandı | Uygulanmış, sınır durumları test edilmeli |
| 27 | Yıldız sistemi yapılacak | Uygulanmış ve kayıt sistemi hazır |
| 28 | Bölüm haritası yapılacak | Hâlâ eksik |
| 29 | Ses tercihleri tamamlandı | Uygulanmış |
| 33 | TextMeshPro geçişi acil | Tamamlanmış |

Üç sahne ve iki ortak buton prefabında toplam 62 TextMeshPro bileşeni tespit ettim. Legacy UI.Text bileşeni bulunmuyor.

README'de ayrıca kart rotasyonunun 13. bölümde başladığı yazıyor. Gerçekte 11. bölümde başlıyor.

Bu nedenle tekrar aynı işleri yapmamak için önce dokümantasyonu güncellemek mantıklı.

---

# 11. Önerdiğim yeni yapılacaklar listesi

Aşağıdaki sıralamayı senin istediğin ilerlemeli oyun deneyimini önceliklendirerek hazırladım.

## Aşama 1. Proje durumunu güncelleme

- [ ] 1.1 BACKLOG.md güncellemesi
- [ ] 1.2 README.md güncellemesi
- [ ] 1.3 PRD.md bölüm tablosunun güncellenmesi
- [ ] 1.4 BRAND.md font bilgilerinin güncellenmesi
- [ ] 1.5 Eski ve tamamlanmış maddelerin temizlenmesi
- [ ] 1.6 Yeni ilerleme akışının belgelenmesi

Bu aşamada yalnızca proje dokümanlarını güncelleyeceğiz. Mevcut kod, sahneler, prefablar ve çalışan oyun mekanikleri korunacak. Böylece bundan sonraki çalışmalarımız için güvenilir bir yapılacaklar listemiz olacak.

## Aşama 2. İlerleme altyapısı

- [ ] 2.1 Merkezi bölüm verisi yönetimi
- [ ] 2.2 Seçilen bölüm ve açılan bölüm ayrımı
- [ ] 2.3 Bölüm bazlı en iyi süre kaydı
- [ ] 2.4 Bölüm bazlı en az hamle kaydı
- [ ] 2.5 Toplam yıldız hesaplama
- [ ] 2.6 Eski kayıtlarla uyumluluk

## Aşama 3. Bölüm haritası

- [x] 3.1 LevelMap sahnesi
- [x] 3.2 LevelNode prefabı
- [x] 3.3 Dikey kaydırılabilir harita
- [x] 3.4 Dinamik bölüm oluşturma
- [x] 3.5 Kilitli bölüm görünümü
- [x] 3.6 Tamamlanmış bölüm görünümü
- [x] 3.7 Aktif bölüm göstergesi
- [x] 3.8 Yıldız gösterimi
- [x] 3.9 Bölüm bağlantı yolları
- [x] 3.10 Otomatik odaklanma

## Aşama 4. Oyun akışı

- [x] 4.1 Ana menüden haritaya geçiş
- [x] 4.2 Haritadan seçilen bölümü başlatma
- [x] 4.3 Kazanma sonrasında haritaya dönüş
- [x] 4.4 Kaybetme sonrasında haritaya dönüş
- [x] 4.5 Yeni bölüm kilidi açılma animasyonu
- [x] 4.6 Önceki bölümleri yeniden oynama
- [x] 4.7 Son bölüm tamamlanma ekranı
- [x] 4.8 Ayarlardan doğru ekrana geri dönüş

## Aşama 5. Teknik düzeltmeler

- [x] 5.1 Pause ve coroutine uyumluluğu
- [x] 5.2 Hızlı Retry kontrolü
- [x] 5.3 Ekran oranına göre kart ölçeklendirme
- [x] 5.4 Safe Area desteği
- [x] 5.5 Simetrik ikon rotasyonları
- [x] 5.6 Kaybetme ekranı istatistikleri
- [x] 5.7 GameManager sorumluluklarının sadeleştirilmesi

## Eski planın açık maddeleri

Güncel 6. aşama ve devamı [ROADMAP.md](ROADMAP.md) dosyasındadır.

### Aşama 6. Görsel iyileştirme

- [ ] 6.1 Gameplay tasarım kontrolü
- [ ] 6.2 Kart görünümü ve eşleşme efektleri
- [ ] 6.3 Timer font kararı
- [ ] 6.4 Ana menü iyileştirmesi
- [ ] 6.5 Sonuç ekranı animasyonları
- [ ] 6.6 Harita animasyonları
- [ ] 6.7 Ekran geçişleri
- [ ] 6.8 Arka plan hareketleri

## Aşama 7. Ses ve geri bildirim

- [ ] 7.1 Kart çevirme sesi
- [ ] 7.2 Doğru eşleşme sesi
- [ ] 7.3 Yanlış eşleşme sesi
- [ ] 7.4 Bölüm kazanma sesi
- [ ] 7.5 Bölüm kaybetme sesi
- [ ] 7.6 Buton sesleri
- [ ] 7.7 Kilit açılma sesi
- [ ] 7.8 Arka plan müziği
- [ ] 7.9 Titreşim desteği

## Aşama 8. Oyun dengesi ve test

- [ ] 8.1 İlk bölüm öğreticisi
- [ ] 8.2 İlk 10 bölüm oynanış testi
- [ ] 8.3 Son 5 bölüm oynanış testi
- [ ] 8.4 Süre dengesi
- [ ] 8.5 Yıldız eşikleri
- [ ] 8.6 İpucu dengesi
- [ ] 8.7 Farklı ekran boyutları
- [ ] 8.8 Kayıt ve sıfırlama testleri
- [ ] 8.9 Gerçek cihaz performans testi

## Aşama 9. Yayın hazırlığı

- [ ] 9.1 Uygulama adı
- [ ] 9.2 Bundle Identifier
- [ ] 9.3 Uygulama ikonu
- [ ] 9.4 Splash screen
- [ ] 9.5 iOS build altyapısı
- [ ] 9.6 TestFlight
- [ ] 9.7 Mağaza görselleri
- [ ] 9.8 Gizlilik ve mağaza bilgileri
- [ ] 9.9 App Store yayını

---

# 12. İleride oyunu nasıl büyütebiliriz?

İlk sürümde 15 bölüm yeterli olabilir. Ancak ilerlemeli bir mobil oyun olarak uzun vadede bölüm sayısını artırmayı düşünürdüm.

Örneğin denizcilik temasına uygun bölgeler oluşturabiliriz.

| Bölge | Bölümler | Tema |
|---|---|---|
| 🌊 Calm Waters | 1 ile 15 | Başlangıç kıyıları |
| ⚓ Hidden Harbor | 16 ile 30 | Liman |
| 🪸 Coral Reef | 31 ile 45 | Mercan resifleri |
| 🌪️ Storm Passage | 46 ile 60 | Fırtınalı deniz |
| 🌙 Midnight Ocean | 61 ile 75 | Gece okyanusu |
| 🗺️ Lost Island | 76 ile 90 | Kayıp ada |

Her bölgede yeni bir görsel atmosfer ve küçük bir mekanik eklenebilir.

- Belirli süre açık kalan kartlar
- Bölüm başında kısa kart ön izlemesi
- Yer değiştiren kartlar
- Bonus süre kartları
- Özel ipuçları
- Farklı sembol grupları
- Bölge sonu özel bölümleri

Bunları ilk sürüm sonrasına bırakmayı öneriyorum. Harita altyapısını ise şimdiden bu genişlemeye uygun kurabiliriz.

---

# 13. Benim önerdiğim geliştirme sırası

| Sıra | İş | Öncelik |
|---:|---|---|
| 1 | Dokümantasyonu güncelleme | 🔴 Kritik |
| 2 | İlerleme ve kayıt altyapısı | 🔴 Kritik |
| 3 | Bölüm haritası | 🔴 Kritik |
| 4 | Oyun sonrası ilerleme akışı | 🔴 Kritik |
| 5 | Son bölüm ve teknik düzeltmeler | 🔴 Kritik |
| 6 | Görsel iyileştirmeler | 🟠 Yüksek |
| 7 | Ses ve müzik | 🟠 Yüksek |
| 8 | Zorluk dengesi ve test | 🟠 Yüksek |
| 9 | Yayın hazırlığı | 🟡 Son aşama |
| 10 | Yeni bölgeler ve mekanikler | 🔵 Gelecek sürüm |

**Benim önceliğim mevcut oyunu koruyarak önce bölüm haritasını ve ilerleme hissini tamamlamak olurdu.** Ardından bütün ekranları birlikte değerlendirip görsel kaliteyi yükseltirdim.

## İnceleme sonucu

- Unity MCP bağlantısı doğrulandı.
- 15 bölümün sahne bağlantıları doğrulandı.
- Kod, prefab ve proje belgeleri incelendi.
- Tasarım referansları incelendi.
- Play Mode ve gerçek cihaz testleri yapılmadı.
- Hiçbir dosya, sahne, prefab veya proje ayarı değiştirilmedi.
- Commit yapılmadı.

İlk olarak **Aşama 1 ile mevcut dokümantasyonu güncelleyerek yeni yol haritamızı proje içerisine kaydetmeyi** öneriyorum. Onayından sonra her aşamayı ayrı ayrı ilerletebiliriz.
