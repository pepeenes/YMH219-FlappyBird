using System.Drawing.Drawing2D;

namespace FlappyBird.Nesneler;

/// <summary>
/// Üst ve alt borudan oluşan engel. Aradaki boşluktan kuşun geçmesi gerekir.
/// Ekranın solundan çıkan boru silinmez; <see cref="YenidenKonumlandir"/> ile sağa taşınıp tekrar kullanılır.
/// </summary>
public class BoruCifti : OyunNesnesi
{
    public const float VarsayilanGenislik = 72f;
    private const float AgizYuksekligi = 26f;
    private const float AgizTasmasi = 5f;

    private static readonly Color AcikYesil = Color.FromArgb(158, 226, 92);
    private static readonly Color Yesil = Color.FromArgb(96, 178, 44);
    private static readonly Color KoyuYesil = Color.FromArgb(52, 112, 24);
    private static readonly Color Kontur = Color.FromArgb(40, 70, 20);

    /// <summary>Boşluğun üst kenarının Y koordinatı.</summary>
    public float BoslukY { get; private set; }

    public float BoslukYuksekligi { get; private set; }

    /// <summary>Alt borunun dayandığı zemin çizgisi.</summary>
    public float ZeminY { get; }

    /// <summary>Engellerin sola kayma hızı (piksel/saniye).</summary>
    public float Hiz { get; set; }

    /// <summary>Kuş bu engeli geçti ve puanı alındı mı?</summary>
    public bool Gecildi { get; private set; }

    public BoruCifti(float x, float boslukY, float boslukYuksekligi, float zeminY)
        : base(x, 0f, VarsayilanGenislik, zeminY)
    {
        ZeminY = zeminY;
        BoslukY = boslukY;
        BoslukYuksekligi = boslukYuksekligi;
    }

    public RectangleF UstBoru => new(X, 0f, Genislik, BoslukY);

    public RectangleF AltBoru => new(X, BoslukY + BoslukYuksekligi, Genislik, ZeminY - (BoslukY + BoslukYuksekligi));

    private RectangleF UstAgiz => new(X - AgizTasmasi, BoslukY - AgizYuksekligi, Genislik + 2 * AgizTasmasi, AgizYuksekligi);

    private RectangleF AltAgiz => new(X - AgizTasmasi, BoslukY + BoslukYuksekligi, Genislik + 2 * AgizTasmasi, AgizYuksekligi);

    /// <summary>Boru ekranın sol kenarından tamamen çıktı mı?</summary>
    public bool EkranDisinda => X + Genislik + AgizTasmasi < 0f;

    public override void Guncelle(float dt)
    {
        X -= Hiz * dt;
    }

    /// <summary>Boruyu yeni bir konuma ve boşluk yüksekliğine taşır (nesne yeniden kullanılır).</summary>
    public void YenidenKonumlandir(float yeniX, float boslukY, float boslukYuksekligi)
    {
        X = yeniX;
        BoslukY = boslukY;
        BoslukYuksekligi = boslukYuksekligi;
        Gecildi = false;
    }

    public void GecildiOlarakIsaretle() => Gecildi = true;

    public bool CarpistiMi(RectangleF kutu)
    {
        return kutu.IntersectsWith(UstBoru) || kutu.IntersectsWith(AltBoru)
               || kutu.IntersectsWith(UstAgiz) || kutu.IntersectsWith(AltAgiz);
    }

    public override void Ciz(Graphics g)
    {
        BoruParcasiCiz(g, UstBoru);
        BoruParcasiCiz(g, AltBoru);
        BoruParcasiCiz(g, UstAgiz);
        BoruParcasiCiz(g, AltAgiz);
    }

    private static void BoruParcasiCiz(Graphics g, RectangleF r)
    {
        if (r.Width <= 0f || r.Height <= 0f)
        {
            return;
        }

        // Soldan sağa: koyu - açık - orta - koyu tonlarla silindir görünümü
        using (var firca = new LinearGradientBrush(r, Yesil, KoyuYesil, LinearGradientMode.Horizontal))
        {
            firca.InterpolationColors = new ColorBlend
            {
                Colors = new[] { Yesil, AcikYesil, Yesil, KoyuYesil },
                Positions = new[] { 0f, 0.3f, 0.65f, 1f }
            };
            g.FillRectangle(firca, r);
        }

        using var kalem = new Pen(Kontur, 2f);
        g.DrawRectangle(kalem, r.X, r.Y, r.Width, r.Height);
    }
}
