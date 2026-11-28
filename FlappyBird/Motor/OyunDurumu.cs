namespace FlappyBird.Motor;

/// <summary>Oyunun içinde bulunabileceği durumlar.</summary>
public enum OyunDurumu
{
    /// <summary>Oyun başlamadı, kuş havada bekliyor.</summary>
    Hazir,

    Oynaniyor,

    Duraklatildi,

    /// <summary>Kuş çarptı (Game Over).</summary>
    Bitti
}
