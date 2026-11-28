namespace FlappyBird.Nesneler;

/// <summary>
/// Kayan zemin. Kuş zemine değerse oyun biter.
/// </summary>
public class Zemin : OyunNesnesi
{
    private const float SeritAraligi = 24f;
    private const float CimYuksekligi = 14f;
    private float _kayma;

    /// <summary>Zeminin kayma hızı (engellerle aynı hızda kayar).</summary>
    public float Hiz { get; set; }

    public Zemin(float y, float genislik, float yukseklik)
        : base(0f, y, genislik, yukseklik)
    {
    }

    public bool TemasEttiMi(RectangleF kutu) => kutu.Bottom >= Y;

    public override void Guncelle(float dt)
    {
        _kayma = (_kayma + Hiz * dt) % SeritAraligi;
    }

    public override void Ciz(Graphics g)
    {
        // Toprak
        using (var toprak = new SolidBrush(Color.FromArgb(222, 214, 150)))
        {
            g.FillRectangle(toprak, X, Y, Genislik, Yukseklik);
        }

        // Çim şeridi ve kayan çizgiler (hareket hissi verir)
        var cim = new RectangleF(X, Y, Genislik, CimYuksekligi);
        using (var acikCim = new SolidBrush(Color.FromArgb(150, 220, 90)))
        using (var koyuCim = new SolidBrush(Color.FromArgb(118, 190, 62)))
        {
            g.FillRectangle(acikCim, cim);
            for (float x = -_kayma - SeritAraligi; x < Genislik + SeritAraligi; x += SeritAraligi)
            {
                PointF[] serit =
                {
                    new(x, Y + CimYuksekligi),
                    new(x + SeritAraligi / 2f, Y + CimYuksekligi),
                    new(x + SeritAraligi, Y),
                    new(x + SeritAraligi / 2f, Y)
                };
                g.FillPolygon(koyuCim, serit);
            }
        }

        using (var kenar = new Pen(Color.FromArgb(84, 120, 40), 2f))
        {
            g.DrawLine(kenar, X, Y, X + Genislik, Y);
            g.DrawLine(kenar, X, Y + CimYuksekligi, X + Genislik, Y + CimYuksekligi);
        }

        using (var golge = new SolidBrush(Color.FromArgb(206, 196, 130)))
        {
            g.FillRectangle(golge, X, Y + CimYuksekligi + 1f, Genislik, 6f);
        }
    }
}
