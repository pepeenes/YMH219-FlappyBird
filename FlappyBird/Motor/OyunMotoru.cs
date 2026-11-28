using System.Drawing.Drawing2D;
using System.Drawing.Text;
using FlappyBird.Nesneler;
using FlappyBird.Servisler;

namespace FlappyBird.Motor;

/// <summary>
/// Oyunun tüm kurallarını yönetir: durum geçişleri, skor, hız/seviye, engellerin
/// yeniden konumlandırılması ve çarpışma kontrolü. Arayüzden bağımsızdır; form sadece
/// <see cref="Guncelle"/> ve <see cref="Ciz"/> metotlarını çağırır.
/// </summary>
public class OyunMotoru
{
    /// <summary>Oyun alanının mantıksal boyutları (çizim bu boyuta göre ölçeklenir).</summary>
    public const float Genislik = 420f;
    public const float Yukseklik = 640f;
    public const float ZeminYuksekligi = 96f;

    private const int BoruSayisi = 3;
    private const float BoruAraligi = 235f;
    private const float IlkBoruUzakligi = 160f;
    private const float KenarPayi = 70f;
    private const float ArdisikBoslukFarki = 130f; // iki boru arasındaki en büyük yükseklik farkı
    private const int SeviyeBasinaPuan = 5;

    private readonly Random _rastgele;
    private readonly IRekorDeposu? _rekorDeposu;
    private readonly List<BoruCifti> _borular = new();
    private readonly List<OyunNesnesi> _nesneler = new();

    public Kus Kus { get; }
    public Zemin Zemin { get; }
    public Arkaplan Arkaplan { get; }
    public IReadOnlyList<BoruCifti> Borular => _borular;

    public OyunDurumu Durum { get; private set; } = OyunDurumu.Hazir;
    public Zorluk Zorluk { get; private set; } = Zorluk.Normal;
    public ZorlukAyarlari Ayarlar => ZorlukAyarlari.Getir(Zorluk);

    public int Skor { get; private set; }
    public int EnYuksekSkor { get; private set; }
    public bool YeniRekor { get; private set; }

    /// <summary>Her <see cref="SeviyeBasinaPuan"/> puanda bir seviye atlanır.</summary>
    public int Seviye => 1 + Skor / SeviyeBasinaPuan;

    /// <summary>Engellerin anlık hızı (piksel/saniye).</summary>
    public float Hiz { get; private set; }

    public static float ZeminY => Yukseklik - ZeminYuksekligi;

    /// <summary>Durum, skor, seviye gibi arayüzde gösterilen bilgiler değişince tetiklenir.</summary>
    public event EventHandler? BilgilerDegisti;

    public event EventHandler? Ziplandi;
    public event EventHandler? PuanAlindi;
    public event EventHandler? SeviyeAtlandi;
    public event EventHandler? OyunBitti;

    /// <param name="rekorDeposu">En yüksek skorların saklanacağı yer (null ise sadece bellekte tutulur).</param>
    /// <param name="rastgele">Testlerde aynı boru dizilimini elde etmek için verilebilir.</param>
    public OyunMotoru(IRekorDeposu? rekorDeposu = null, Random? rastgele = null)
    {
        _rekorDeposu = rekorDeposu;
        _rastgele = rastgele ?? new Random();

        Arkaplan = new Arkaplan(Genislik, ZeminY, ZeminY);
        Zemin = new Zemin(ZeminY, Genislik, ZeminYuksekligi);
        Kus = new Kus(Genislik * 0.25f, ZeminY * 0.42f);

        for (int i = 0; i < BoruSayisi; i++)
        {
            _borular.Add(new BoruCifti(0f, 0f, Ayarlar.BoslukYuksekligi, ZeminY));
        }

        // Çizim sırası: arkadan öne
        _nesneler.Add(Arkaplan);
        _nesneler.AddRange(_borular);
        _nesneler.Add(Zemin);
        _nesneler.Add(Kus);

        YeniOyun();
    }

    /// <summary>Oyunu başlangıç durumuna getirir (Yeni Oyun / Yeniden Başlat).</summary>
    public void YeniOyun()
    {
        Skor = 0;
        YeniRekor = false;
        Hiz = Ayarlar.BaslangicHizi;
        if (_rekorDeposu is not null)
        {
            EnYuksekSkor = _rekorDeposu.Oku(Zorluk);
        }

        Kus.Sifirla();

        float x = Genislik + IlkBoruUzakligi;
        float? oncekiBosluk = null;
        foreach (BoruCifti boru in _borular)
        {
            float boslukY = RastgeleBoslukY(oncekiBosluk);
            boru.YenidenKonumlandir(x, boslukY, Ayarlar.BoslukYuksekligi);
            oncekiBosluk = boslukY;
            x += BoruAraligi;
        }

        HizlariUygula();
        Durum = OyunDurumu.Hazir;
        BilgilerDegistiBildir();
    }

    /// <summary>Zorluk seviyesini değiştirir. Sadece oyun oynanmıyorken değiştirilebilir.</summary>
    public bool ZorlukSec(Zorluk zorluk)
    {
        if (Durum is OyunDurumu.Oynaniyor or OyunDurumu.Duraklatildi)
        {
            return false;
        }

        Zorluk = zorluk;
        YeniOyun();
        return true;
    }

    /// <summary>Zıplama tuşuna basıldığında çağrılır. Hazır durumdaysa oyunu başlatır.</summary>
    public void Zipla()
    {
        switch (Durum)
        {
            case OyunDurumu.Hazir:
                Durum = OyunDurumu.Oynaniyor;
                BilgilerDegistiBildir();
                Kus.Zipla();
                Ziplandi?.Invoke(this, EventArgs.Empty);
                break;

            case OyunDurumu.Oynaniyor:
                Kus.Zipla();
                Ziplandi?.Invoke(this, EventArgs.Empty);
                break;
        }
    }

    public void DuraklatVeyaDevamEt()
    {
        if (Durum == OyunDurumu.Oynaniyor)
        {
            Durum = OyunDurumu.Duraklatildi;
        }
        else if (Durum == OyunDurumu.Duraklatildi)
        {
            Durum = OyunDurumu.Oynaniyor;
        }
        else
        {
            return;
        }

        BilgilerDegistiBildir();
    }

    /// <summary>Oyunun bir karesini hesaplar.</summary>
    /// <param name="dt">Son kareden bu yana geçen süre (saniye).</param>
    public void Guncelle(float dt)
    {
        switch (Durum)
        {
            case OyunDurumu.Hazir:
                Kus.Suzul(dt);
                Zemin.Guncelle(dt);
                Arkaplan.Guncelle(dt);
                break;

            case OyunDurumu.Oynaniyor:
                foreach (OyunNesnesi nesne in _nesneler)
                {
                    nesne.Guncelle(dt); // çok biçimlilik: her nesne kendi hareketini bilir
                }

                BorulariYenidenKonumlandir();
                SkorKontrolu();
                CarpismaKontrolu();
                break;

            case OyunDurumu.Bitti:
                // Çarpan kuş zemine düşene kadar düşmeye devam eder
                if (Kus.Sinirlar.Bottom < ZeminY)
                {
                    Kus.Guncelle(dt);
                }

                if (Kus.Sinirlar.Bottom >= ZeminY)
                {
                    Kus.ZemineOturt(ZeminY);
                }

                break;
        }
    }

    private void BorulariYenidenKonumlandir()
    {
        foreach (BoruCifti boru in _borular)
        {
            if (!boru.EkranDisinda)
            {
                continue;
            }

            // En sağdaki borunun bir aralık arkasına taşı
            BoruCifti enSagdaki = _borular.MaxBy(b => b.X)!;
            float boslukY = RastgeleBoslukY(enSagdaki.BoslukY);
            boru.YenidenKonumlandir(enSagdaki.X + BoruAraligi, boslukY, Ayarlar.BoslukYuksekligi);
        }
    }

    private void SkorKontrolu()
    {
        foreach (BoruCifti boru in _borular)
        {
            if (boru.Gecildi || boru.X + boru.Genislik >= Kus.X)
            {
                continue;
            }

            boru.GecildiOlarakIsaretle();
            int eskiSeviye = Seviye;
            Skor++;
            PuanAlindi?.Invoke(this, EventArgs.Empty);

            if (Seviye > eskiSeviye)
            {
                Hiz = Math.Min(Ayarlar.BaslangicHizi + (Seviye - 1) * Ayarlar.SeviyeHizArtisi, Ayarlar.MaksimumHiz);
                HizlariUygula();
                SeviyeAtlandi?.Invoke(this, EventArgs.Empty);
            }

            BilgilerDegistiBildir();
        }
    }

    private void CarpismaKontrolu()
    {
        RectangleF kutu = Kus.CarpismaKutusu;
        bool carpti = Zemin.TemasEttiMi(kutu) || _borular.Any(b => b.CarpistiMi(kutu));

        if (carpti)
        {
            OyunuBitir();
        }
    }

    private void OyunuBitir()
    {
        Durum = OyunDurumu.Bitti;

        if (Skor > EnYuksekSkor)
        {
            EnYuksekSkor = Skor;
            YeniRekor = true;
            _rekorDeposu?.Yaz(Zorluk, Skor);
        }

        OyunBitti?.Invoke(this, EventArgs.Empty);
        BilgilerDegistiBildir();
    }

    private void HizlariUygula()
    {
        foreach (BoruCifti boru in _borular)
        {
            boru.Hiz = Hiz;
        }

        Zemin.Hiz = Hiz;
        Arkaplan.Hiz = Hiz * 0.15f;
    }

    /// <summary>
    /// Yeni boşluk için rastgele bir yükseklik seçer. Önceki boruya göre çok uzak olursa
    /// kuşun yetişmesi imkânsızlaşacağı için fark <see cref="ArdisikBoslukFarki"/> ile sınırlandırılır.
    /// </summary>
    private float RastgeleBoslukY(float? oncekiBoslukY = null)
    {
        float enAz = KenarPayi;
        float enCok = ZeminY - KenarPayi - Ayarlar.BoslukYuksekligi;

        if (oncekiBoslukY is float onceki)
        {
            enAz = Math.Max(enAz, onceki - ArdisikBoslukFarki);
            enCok = Math.Min(enCok, onceki + ArdisikBoslukFarki);
        }

        return enAz + (float)_rastgele.NextDouble() * (enCok - enAz);
    }

    private void BilgilerDegistiBildir() => BilgilerDegisti?.Invoke(this, EventArgs.Empty);

    #region Çizim

    /// <summary>Tüm oyun nesnelerini ve bilgi yazılarını çizer.</summary>
    public void Ciz(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        foreach (OyunNesnesi nesne in _nesneler)
        {
            nesne.Ciz(g);
        }

        const float orta = Genislik / 2f;
        Color beyaz = Color.White;
        Color siyah = Color.FromArgb(40, 40, 40);

        switch (Durum)
        {
            case OyunDurumu.Hazir:
                CizimYardimcisi.KenarlikliYazi(g, "Flappy Bird", 46f, orta, 70f, Color.FromArgb(255, 232, 80), siyah, 6f);
                CizimYardimcisi.KenarlikliYazi(g, "Başlamak için BOŞLUK tuşuna bas", 19f, orta, 380f, beyaz, siyah);
                CizimYardimcisi.KenarlikliYazi(g, $"Zorluk: {Zorluk}   •   Rekor: {EnYuksekSkor}", 16f, orta, 412f, beyaz, siyah, 3f);
                break;

            case OyunDurumu.Oynaniyor:
                CizimYardimcisi.KenarlikliYazi(g, Skor.ToString(), 54f, orta, 36f, beyaz, siyah, 6f);
                break;

            case OyunDurumu.Duraklatildi:
                CizimYardimcisi.KenarlikliYazi(g, Skor.ToString(), 54f, orta, 36f, beyaz, siyah, 6f);
                using (var karartma = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
                {
                    g.FillRectangle(karartma, 0, 0, Genislik, Yukseklik);
                }

                CizimYardimcisi.KenarlikliYazi(g, "DURAKLATILDI", 38f, orta, 250f, beyaz, siyah, 5f);
                CizimYardimcisi.KenarlikliYazi(g, "Devam etmek için P tuşuna bas", 18f, orta, 305f, beyaz, siyah, 3f);
                break;

            case OyunDurumu.Bitti:
                OyunBittiPaneliCiz(g, orta, siyah);
                break;
        }
    }

    private void OyunBittiPaneliCiz(Graphics g, float orta, Color siyah)
    {
        CizimYardimcisi.KenarlikliYazi(g, "GAME OVER", 50f, orta, 120f, Color.FromArgb(255, 120, 60), siyah, 6f);

        var panel = new RectangleF(orta - 130f, 200f, 260f, 150f);
        CizimYardimcisi.YuvarlakPanel(g, panel, 14f, Color.FromArgb(240, 252, 236, 186), Color.FromArgb(150, 110, 50));

        using (var etiketFont = new Font("Segoe UI", 12f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var degerFont = new Font("Segoe UI", 30f, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var etiketFirca = new SolidBrush(Color.FromArgb(200, 110, 40)))
        using (var degerFirca = new SolidBrush(Color.FromArgb(60, 60, 60)))
        using (var ortala = new StringFormat { Alignment = StringAlignment.Center })
        {
            g.DrawString("SKOR", etiketFont, etiketFirca, orta - 60f, panel.Y + 22f, ortala);
            g.DrawString(Skor.ToString(), degerFont, degerFirca, orta - 60f, panel.Y + 42f, ortala);
            g.DrawString("EN İYİ", etiketFont, etiketFirca, orta + 60f, panel.Y + 22f, ortala);
            g.DrawString(EnYuksekSkor.ToString(), degerFont, degerFirca, orta + 60f, panel.Y + 42f, ortala);
            g.DrawString($"Seviye {Seviye}  •  {Zorluk}", etiketFont, degerFirca, orta, panel.Y + 100f, ortala);
        }

        if (YeniRekor)
        {
            CizimYardimcisi.KenarlikliYazi(g, "YENİ REKOR!", 22f, orta, 362f, Color.FromArgb(255, 222, 60), siyah, 4f);
        }

        CizimYardimcisi.KenarlikliYazi(g, "Yeniden başlamak için R veya Enter", 18f, orta, 405f, Color.White, siyah, 3f);
    }

    #endregion
}
