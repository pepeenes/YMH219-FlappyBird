# Flappy Bird (YMH219-FlappyBird)

Windows Forms ile geliştirilmiş, Flappy Bird benzeri bir masaüstü oyunu. Kuş klavye veya fare ile zıplar, yer çekimiyle aşağı düşer. Sağdan gelen boruların arasından geçtikçe skor artar. Oyun döngüsü `Timer` ile çalışır. Kuş, borular, zemin ve arka plan ortak bir soyut sınıftan (`OyunNesnesi`) türetilmiştir.

> YMH 219 Nesne Tabanlı Programlama dersi, Ek Uygulama Ödevi 3: Flappy Bird Benzeri Masaüstü Oyunu

## Öğrenci

| Ad Soyad | Öğrenci No |
|---|---|
| Enes Pepe | 250541075 |

## Ekran Görüntüleri

| Başlangıç ekranı | Oyun duraklatıldı | Game Over |
|---|---|---|
| ![Başlangıç](docs/ekran-goruntuleri/01-baslangic-ekrani.png) | ![Duraklatıldı](docs/ekran-goruntuleri/02-oyun-duraklatildi.png) | ![Game Over](docs/ekran-goruntuleri/03-game-over.png) |

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 8 (`net8.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Form, özel çizim kontrolü (`OyunPaneli`), `Timer`, klavye/fare olayları |
| GDI+ (System.Drawing) | Kuş, boru, zemin ve bulutların kodla çizilmesi (resim dosyası yok) |
| System.Text.Json | En yüksek skorların dosyaya kaydedilmesi |
| System.Media.SoundPlayer | Kodla üretilen WAV ses efektleri |

Ek bir **NuGet paketi kullanılmamıştır**.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2022 (17.8+) veya Visual Studio 2026 ve ".NET masaüstü geliştirme" iş yükü (.NET 8 SDK).

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/pepeenes/YMH219-FlappyBird.git
   ```
2. `YMH219-FlappyBird.sln` dosyasını Visual Studio ile açın.
3. **F5** ile derleyip çalıştırın.

Komut satırından:

```bash
cd YMH219-FlappyBird
dotnet run --project FlappyBird
```

## Nasıl Oynanır?

| Tuş | İşlem |
|---|---|
| **Boşluk** / **↑** / **W** / **Sol tık** | Zıpla (ilk basışta oyun başlar) |
| **P** / **Esc** | Duraklat / Devam et |
| **R** | Yeni oyun (her an) |
| **Enter** | Game Over ekranından yeniden başlat |
| **M** | Sesi aç / kapat |

## Özellikler

### Zorunlu gereksinimler
- **Yer çekimi ve zıplama:** Kuş her karede yer çekimi ivmesiyle hızlanarak düşer, zıplayınca yukarı doğru hız kazanır. Burnunun açısı hızına göre değişir.
- **Engeller:** Ekranda aynı anda 3 boru çifti sağdan sola hareket eder. Ekranın solundan çıkan boru silinmez, en sağdaki borunun arkasına **yeniden konumlandırılır** ve boşluk yüksekliği rastgele seçilir.
- **Çarpışma ve Game Over:** Kuş boruya veya zemine çarpınca oyun durur, Game Over paneli skorla birlikte gösterilir.
- **Skor:** Bir boru çiftinin tamamen arkasında kalınca skor 1 artar.
- **Yeni Oyun / Yeniden Başlat:** Buton, R tuşu veya Game Over sonrası Enter ile.
- **Durum yönetimi:** Hız, skor, seviye ve oyun durumu (`Hazir`, `Oynaniyor`, `Duraklatildi`, `Bitti`) `OyunMotoru` sınıfının özelliklerinde tutulur.

### İsteğe bağlı geliştirmeler
- **En yüksek skoru dosyada saklama:** Her zorluk için ayrı rekor `%AppData%\FlappyKus\rekorlar.json` dosyasında tutulur. Dosya bozuksa oyun kesilmez, rekorlar sıfırdan başlar.
- **Seviye ilerledikçe hız artışı:** Her 5 puanda bir seviye atlanır ve engellerin hızı artar (zorluğa göre bir üst sınıra kadar).
- **Zorluk seviyeleri:** Kolay / Normal / Zor. Başlangıç hızı, hız artışı ve borular arası boşluk değişir.
- **Ses efektleri:** Zıplama, puan ve çarpma sesleri. Ses dosyası kullanılmaz, kısa tonlar kodla WAV formatında üretilir.

### Ek özellikler
- Pencere arka plana geçince oyun otomatik duraklar.
- Ardışık iki boru arasındaki yükseklik farkı sınırlandırıldı, böylece geçilmesi imkânsız boru dizilimi oluşmaz.
- Çift tamponlama (double buffering) sayesinde çizim titremez. Oyun, ekran ölçeklendirmesine (DPI) göre büyütülerek çizilir.
- Kare süresi `Stopwatch` ile ölçülür. Oyun hızı bilgisayarın hızından bağımsızdır.

## Proje Yapısı

```
YMH219-FlappyBird/
├── YMH219-FlappyBird.sln
└── FlappyBird/
    ├── Program.cs
    ├── Nesneler/
    │   ├── OyunNesnesi.cs        Soyut temel sınıf: konum, boyut, Guncelle(), Ciz()
    │   ├── Kus.cs                Yer çekimi, zıplama, kanat animasyonu
    │   ├── BoruCifti.cs          Üst/alt boru, çarpışma, yeniden konumlandırma
    │   ├── Zemin.cs              Kayan zemin
    │   └── Arkaplan.cs           Gökyüzü, bulutlar (paralaks), tepeler
    ├── Motor/
    │   ├── OyunMotoru.cs         Oyun kuralları: durum, skor, seviye, çarpışma
    │   ├── OyunDurumu.cs         Hazir / Oynaniyor / Duraklatildi / Bitti
    │   ├── Zorluk.cs             Zorluk seviyeleri ve ayarları
    │   └── CizimYardimcisi.cs    Kenarlıklı yazı, yuvarlak panel çizimi
    ├── Servisler/
    │   ├── IRekorDeposu.cs       Rekor saklama sözleşmesi (interface)
    │   ├── RekorDeposu.cs        Rekorları JSON dosyasında saklar
    │   └── SesEfektleri.cs       Kodla üretilen ses efektleri
    ├── Kontroller/
    │   └── OyunPaneli.cs         Oyunun çizildiği çift tamponlu kontrol
    └── Formlar/
        ├── AnaForm.cs            Timer döngüsü, klavye/fare olayları, bilgi paneli
        └── AnaForm.Designer.cs
```

## Nesne Tabanlı Tasarım

```
                 OyunNesnesi (abstract)
        X, Y, Genislik, Yukseklik, Sinirlar
        abstract Guncelle(dt)   abstract Ciz(g)
                        ▲
     ┌──────────┬───────┴──────┬──────────┐
    Kus     BoruCifti        Zemin     Arkaplan

OyunMotoru ──> List<OyunNesnesi>  (her karede: foreach nesne → nesne.Guncelle(dt))
     │
     └──> IRekorDeposu ◄── RekorDeposu (JSON)

AnaForm ── Timer.Tick ──> OyunMotoru.Guncelle(dt) ──> OyunPaneli.Invalidate() ──> OyunMotoru.Ciz(g)
```

- **Kalıtım ve çok biçimlilik:** Tüm oyun nesneleri `OyunNesnesi`'nden türer. `OyunMotoru` onları tek bir `List<OyunNesnesi>` içinde tutar ve her karede `Guncelle()` ile `Ciz()` metotlarını çağırır. Her nesne kendi hareketini ve çizimini bilir.
- **Kapsülleme:** Konum ve hız gibi alanlar `protected set` / `private set` ile korunur. Skor yalnızca `OyunMotoru` içinde artırılabilir.
- **Olaylar (event):** `OyunMotoru`; `Ziplandi`, `PuanAlindi`, `SeviyeAtlandi`, `OyunBitti` ve `BilgilerDegisti` olaylarını yayınlar. Form bu olayları dinleyerek ses çalar ve yan paneli günceller. Motor arayüzü tanımaz.
- **Arayüz (interface):** Rekorların nereye kaydedileceği `IRekorDeposu` ile soyutlanmıştır.

### Oyun döngüsü (özet)

1. `Timer` (15 ms) her tetiklendiğinde son kareden beri geçen süre (`dt`) hesaplanır.
2. `OyunMotoru.Guncelle(dt)`: kuş ve borular hareket ettirilir, ekrandan çıkan boru sağa taşınır, geçilen boru için skor artırılır, çarpışma kontrol edilir.
3. `OyunPaneli.Invalidate()` ile yeniden çizim istenir. `OnPaint` içinde `OyunMotoru.Ciz()` çağrılır.

## Bilinen Sınırlamalar / Geliştirme Notları

- Windows'un `SoundPlayer` sınıfı aynı anda tek ses çalabildiği için art arda gelen seslerde önceki ses kesilir.
- `System.Windows.Forms.Timer` çözünürlüğü yaklaşık 15 ms olduğundan oyun ~60 FPS civarında çalışır. Çok yüksek tazeleme hızlı ekranlarda fark edilmez.
- Çarpışma kontrolü dikdörtgenlerle yapılır (kuşun çarpışma kutusu çizimden biraz küçüktür).
- İleride eklenebilecekler: farklı kuş karakterleri, gece/gündüz teması, madalya sistemi, en iyi 10 skor listesi.
