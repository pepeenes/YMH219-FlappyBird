using System.Drawing.Drawing2D;

namespace FlappyBird.Motor;

/// <summary>
/// Oyun ekranındaki yazılar ve paneller için ortak çizim metotları.
/// </summary>
internal static class CizimYardimcisi
{
    private static readonly FontFamily YaziAilesi = YaziAilesiBul();

    private static FontFamily YaziAilesiBul()
    {
        try
        {
            return new FontFamily("Segoe UI");
        }
        catch (ArgumentException)
        {
            return FontFamily.GenericSansSerif;
        }
    }

    /// <summary>Kenarlıklı (dış çizgili) ve ortalanmış yazı çizer.</summary>
    public static void KenarlikliYazi(Graphics g, string metin, float boyut, float merkezX, float ustY,
        Color dolgu, Color kenar, float kenarKalinligi = 4f)
    {
        using var yol = new GraphicsPath();
        using var bicim = new StringFormat { Alignment = StringAlignment.Center };
        yol.AddString(metin, YaziAilesi, (int)FontStyle.Bold, boyut, new PointF(merkezX, ustY), bicim);

        using (var kalem = new Pen(kenar, kenarKalinligi) { LineJoin = LineJoin.Round })
        {
            g.DrawPath(kalem, yol);
        }

        using var firca = new SolidBrush(dolgu);
        g.FillPath(firca, yol);
    }

    /// <summary>Köşeleri yuvarlatılmış yarı saydam bilgi paneli çizer.</summary>
    public static void YuvarlakPanel(Graphics g, RectangleF r, float yaricap, Color dolgu, Color kenar)
    {
        using var yol = new GraphicsPath();
        float d = yaricap * 2f;
        yol.AddArc(r.X, r.Y, d, d, 180, 90);
        yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        yol.CloseFigure();

        using (var firca = new SolidBrush(dolgu))
        {
            g.FillPath(firca, yol);
        }

        using var kalem = new Pen(kenar, 3f);
        g.DrawPath(kalem, yol);
    }
}
