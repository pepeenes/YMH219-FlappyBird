namespace FlappyBird.Motor;

public enum Zorluk
{
    Kolay,
    Normal,
    Zor
}

/// <summary>
/// Zorluk seviyesine göre değişen oyun parametreleri.
/// </summary>
public sealed class ZorlukAyarlari
{
    /// <summary>Engellerin başlangıç hızı (piksel/saniye).</summary>
    public float BaslangicHizi { get; }

    /// <summary>Her seviye atlandığında hıza eklenen miktar.</summary>
    public float SeviyeHizArtisi { get; }

    public float MaksimumHiz { get; }

    /// <summary>Üst ve alt boru arasındaki boşluğun yüksekliği.</summary>
    public float BoslukYuksekligi { get; }

    private ZorlukAyarlari(float baslangicHizi, float seviyeHizArtisi, float maksimumHiz, float boslukYuksekligi)
    {
        BaslangicHizi = baslangicHizi;
        SeviyeHizArtisi = seviyeHizArtisi;
        MaksimumHiz = maksimumHiz;
        BoslukYuksekligi = boslukYuksekligi;
    }

    private static readonly ZorlukAyarlari KolayAyar = new(150f, 12f, 260f, 175f);
    private static readonly ZorlukAyarlari NormalAyar = new(180f, 15f, 320f, 150f);
    private static readonly ZorlukAyarlari ZorAyar = new(215f, 18f, 380f, 130f);

    public static ZorlukAyarlari Getir(Zorluk zorluk) => zorluk switch
    {
        Zorluk.Kolay => KolayAyar,
        Zorluk.Zor => ZorAyar,
        _ => NormalAyar
    };
}
