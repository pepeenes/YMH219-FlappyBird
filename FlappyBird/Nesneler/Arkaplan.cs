using System.Drawing.Drawing2D;

namespace FlappyBird.Nesneler;

/// <summary>
/// Gökyüzü, yavaş kayan bulutlar ve uzaktaki tepeler. Bulutlar engellerden daha yavaş
/// kaydığı için derinlik (paralaks) hissi oluşur.
/// </summary>
public class Arkaplan : OyunNesnesi
{
    private readonly List<PointF> _bulutlar = new();
    private readonly float _ufukY;

    /// <summary>Bulutların kayma hızı.</summary>
    public float Hiz { get; set; }

    public Arkaplan(float genislik, float yukseklik, float ufukY)
        : base(0f, 0f, genislik, yukseklik)
    {
        _ufukY = ufukY;
        _bulutlar.Add(new PointF(40f, 90f));
        _bulutlar.Add(new PointF(230f, 160f));
        _bulutlar.Add(new PointF(380f, 60f));
        _bulutlar.Add(new PointF(560f, 130f));
    }

    public override void Guncelle(float dt)
    {
        for (int i = 0; i < _bulutlar.Count; i++)
        {
            PointF b = _bulutlar[i];
            float x = b.X - Hiz * dt;
            if (x < -120f)
            {
                x += Genislik + 240f; // soldan çıkan bulut sağdan geri gelir
            }

            _bulutlar[i] = new PointF(x, b.Y);
        }
    }

    public override void Ciz(Graphics g)
    {
        var gok = new RectangleF(X, Y, Genislik, Yukseklik);
        using (var gokFirca = new LinearGradientBrush(gok, Color.FromArgb(94, 196, 224), Color.FromArgb(214, 241, 247), LinearGradientMode.Vertical))
        {
            g.FillRectangle(gokFirca, gok);
        }

        using (var bulutFirca = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
        {
            foreach (PointF b in _bulutlar)
            {
                g.FillEllipse(bulutFirca, b.X, b.Y, 70f, 34f);
                g.FillEllipse(bulutFirca, b.X + 30f, b.Y - 16f, 60f, 42f);
                g.FillEllipse(bulutFirca, b.X + 62f, b.Y, 56f, 32f);
            }
        }

        // Uzaktaki tepeler
        using (var tepeFirca = new SolidBrush(Color.FromArgb(130, 206, 120)))
        {
            for (float x = -40f; x < Genislik + 40f; x += 110f)
            {
                g.FillEllipse(tepeFirca, x, _ufukY - 46f, 150f, 110f);
            }
        }

        using (var calilik = new SolidBrush(Color.FromArgb(104, 186, 96)))
        {
            for (float x = -20f; x < Genislik + 20f; x += 46f)
            {
                g.FillEllipse(calilik, x, _ufukY - 22f, 64f, 50f);
            }
        }
    }
}
