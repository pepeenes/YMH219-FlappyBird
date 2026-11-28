using System.Drawing.Drawing2D;

namespace FlappyBird.Nesneler;

/// <summary>
/// Oyuncunun kontrol ettiği kuş. Yer çekimi ile aşağı düşer, zıplayınca yukarı hız kazanır.
/// </summary>
public class Kus : OyunNesnesi
{
    private readonly float _baslangicY;
    private float _kanatZamani;
    private float _suzulmeZamani;

    /// <summary>Dikey hız (piksel/saniye). Negatif değer yukarı doğru hareket demektir.</summary>
    public float DikeyHiz { get; private set; }

    /// <summary>Yer çekimi ivmesi (piksel/saniye²).</summary>
    public float YerCekimi { get; set; } = 1500f;

    /// <summary>Zıplama anında verilen dikey hız.</summary>
    public float ZiplamaHizi { get; set; } = -430f;

    public float MaksimumDususHizi { get; set; } = 620f;

    /// <summary>Kuşun burnunun yönü (derece). Düşerken aşağı, zıplarken yukarı bakar.</summary>
    public float Aci { get; private set; }

    public Kus(float x, float y)
        : base(x, y, 46f, 34f)
    {
        _baslangicY = y;
    }

    /// <summary>
    /// Çarpışma için kullanılan kutu. Çizimden biraz küçüktür; böylece oyuncu
    /// "değmedi ama öldüm" hissi yaşamaz.
    /// </summary>
    public RectangleF CarpismaKutusu => RectangleF.Inflate(Sinirlar, -5f, -4f);

    public void Zipla()
    {
        DikeyHiz = ZiplamaHizi;
        _kanatZamani = 0f;
    }

    public override void Guncelle(float dt)
    {
        DikeyHiz = Math.Min(DikeyHiz + YerCekimi * dt, MaksimumDususHizi);
        Y += DikeyHiz * dt;

        // Ekranın üstünden çıkmasın (tavan)
        if (Y < 0f)
        {
            Y = 0f;
            DikeyHiz = 0f;
        }

        Aci = Math.Clamp(DikeyHiz / MaksimumDususHizi * 90f, -25f, 90f);
        _kanatZamani += dt;
    }

    /// <summary>Oyun başlamadan önceki "havada bekleme" animasyonu.</summary>
    public void Suzul(float dt)
    {
        _suzulmeZamani += dt;
        _kanatZamani += dt;
        Y = _baslangicY + MathF.Sin(_suzulmeZamani * 4f) * 8f;
        Aci = 0f;
    }

    /// <summary>Oyun bittiğinde kuşu zeminin üstüne yerleştirir.</summary>
    public void ZemineOturt(float zeminY)
    {
        Y = zeminY - Yukseklik;
        DikeyHiz = 0f;
        Aci = 90f;
    }

    public void Sifirla()
    {
        Y = _baslangicY;
        DikeyHiz = 0f;
        Aci = 0f;
        _kanatZamani = 0f;
        _suzulmeZamani = 0f;
    }

    public override void Ciz(Graphics g)
    {
        GraphicsState durum = g.Save();
        g.TranslateTransform(X + Genislik / 2f, Y + Yukseklik / 2f);
        g.RotateTransform(Aci);

        float w = Genislik, h = Yukseklik;
        var govde = new RectangleF(-w / 2f, -h / 2f, w, h);

        // Gövde
        using (var firca = new LinearGradientBrush(govde, Color.FromArgb(255, 226, 80), Color.FromArgb(244, 162, 28), LinearGradientMode.Vertical))
        {
            g.FillEllipse(firca, govde);
        }

        // Karın
        using (var karin = new SolidBrush(Color.FromArgb(255, 244, 196)))
        {
            g.FillEllipse(karin, -w * 0.18f, h * 0.02f, w * 0.52f, h * 0.42f);
        }

        using (var kontur = new Pen(Color.FromArgb(110, 62, 18), 2f))
        {
            g.DrawEllipse(kontur, govde);
        }

        // Kanat: kanat çırpma animasyonu (sinüs ile yukarı-aşağı)
        float kanatAcisi = MathF.Sin(_kanatZamani * 20f) * 30f;
        GraphicsState kanatDurumu = g.Save();
        g.TranslateTransform(-w * 0.12f, h * 0.02f);
        g.RotateTransform(kanatAcisi);
        var kanat = new RectangleF(-w * 0.30f, -h * 0.16f, w * 0.38f, h * 0.30f);
        using (var kanatFirca = new SolidBrush(Color.FromArgb(255, 250, 235)))
        using (var kanatKontur = new Pen(Color.FromArgb(110, 62, 18), 1.6f))
        {
            g.FillEllipse(kanatFirca, kanat);
            g.DrawEllipse(kanatKontur, kanat);
        }

        g.Restore(kanatDurumu);

        // Göz
        var goz = new RectangleF(w * 0.10f, -h * 0.40f, w * 0.30f, h * 0.42f);
        g.FillEllipse(Brushes.White, goz);
        using (var gozKontur = new Pen(Color.FromArgb(60, 40, 20), 1.5f))
        {
            g.DrawEllipse(gozKontur, goz);
        }

        g.FillEllipse(Brushes.Black, w * 0.25f, -h * 0.26f, w * 0.10f, h * 0.18f);

        // Gaga
        PointF[] gaga =
        {
            new(w * 0.28f, -h * 0.02f),
            new(w * 0.62f, h * 0.06f),
            new(w * 0.28f, h * 0.24f)
        };
        using (var gagaFirca = new SolidBrush(Color.FromArgb(242, 96, 46)))
        using (var gagaKontur = new Pen(Color.FromArgb(120, 40, 10), 1.5f))
        {
            g.FillPolygon(gagaFirca, gaga);
            g.DrawPolygon(gagaKontur, gaga);
        }

        g.Restore(durum);
    }
}
