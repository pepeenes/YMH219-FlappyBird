using FlappyBird.Motor;

namespace FlappyBird.Servisler;

/// <summary>En yüksek skorların saklandığı yerin sözleşmesi.</summary>
public interface IRekorDeposu
{
    /// <summary>Verilen zorluk seviyesindeki en yüksek skoru okur (kayıt yoksa 0).</summary>
    int Oku(Zorluk zorluk);

    /// <summary>Verilen zorluk seviyesi için yeni rekoru kaydeder.</summary>
    /// <returns>Kayıt başarılıysa true.</returns>
    bool Yaz(Zorluk zorluk, int skor);
}
