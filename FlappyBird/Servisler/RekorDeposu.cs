using System.Text.Json;
using FlappyBird.Motor;

namespace FlappyBird.Servisler;

/// <summary>
/// Her zorluk seviyesinin en yüksek skorunu JSON dosyasında saklar
/// (%AppData%\FlappyKus\rekorlar.json). Dosya yoksa veya bozuksa oyun
/// kesilmez, rekorlar 0 kabul edilir.
/// </summary>
public class RekorDeposu : IRekorDeposu
{
    private readonly string _dosyaYolu;
    private Dictionary<string, int> _rekorlar = new();

    /// <summary>Son dosya işleminde oluşan hatanın açıklaması (hata yoksa null).</summary>
    public string? SonHata { get; private set; }

    public RekorDeposu(string dosyaYolu)
    {
        _dosyaYolu = dosyaYolu;
        Yukle();
    }

    public static string VarsayilanDosyaYolu()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(appData, "FlappyKus", "rekorlar.json");
    }

    public int Oku(Zorluk zorluk)
    {
        return _rekorlar.TryGetValue(zorluk.ToString(), out int skor) ? skor : 0;
    }

    public bool Yaz(Zorluk zorluk, int skor)
    {
        _rekorlar[zorluk.ToString()] = skor;

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_dosyaYolu)!);
            string json = JsonSerializer.Serialize(_rekorlar, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_dosyaYolu, json);
            SonHata = null;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SonHata = $"Rekor kaydedilemedi: {ex.Message}";
            return false;
        }
    }

    private void Yukle()
    {
        if (!File.Exists(_dosyaYolu))
        {
            return;
        }

        try
        {
            string json = File.ReadAllText(_dosyaYolu);
            _rekorlar = JsonSerializer.Deserialize<Dictionary<string, int>>(json) ?? new Dictionary<string, int>();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            SonHata = $"Rekor dosyası okunamadı, rekorlar sıfırdan başlıyor: {ex.Message}";
            _rekorlar = new Dictionary<string, int>();
        }
    }
}
