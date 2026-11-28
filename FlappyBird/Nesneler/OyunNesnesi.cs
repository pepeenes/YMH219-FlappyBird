namespace FlappyBird.Nesneler;

/// <summary>
/// Oyundaki tüm nesnelerin (kuş, borular, zemin, arka plan) ortak atası.
/// Her nesne kendi konumunu tutar, her karede kendini günceller ve kendini çizer.
/// Oyun motoru nesneleri bu ortak tip üzerinden (çok biçimlilik) yönetir.
/// </summary>
public abstract class OyunNesnesi
{
    public float X { get; protected set; }
    public float Y { get; protected set; }
    public float Genislik { get; protected set; }
    public float Yukseklik { get; protected set; }

    protected OyunNesnesi(float x, float y, float genislik, float yukseklik)
    {
        X = x;
        Y = y;
        Genislik = genislik;
        Yukseklik = yukseklik;
    }

    /// <summary>Nesnenin ekranda kapladığı dikdörtgen.</summary>
    public RectangleF Sinirlar => new(X, Y, Genislik, Yukseklik);

    /// <summary>Nesnenin bir karelik hareketini hesaplar.</summary>
    /// <param name="dt">Son kareden bu yana geçen süre (saniye).</param>
    public abstract void Guncelle(float dt);

    /// <summary>Nesneyi verilen grafik yüzeyine çizer.</summary>
    public abstract void Ciz(Graphics g);
}
