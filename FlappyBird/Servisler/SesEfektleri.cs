using System.Media;

namespace FlappyBird.Servisler;

/// <summary>
/// Oyun sesleri. Ses dosyası kullanmak yerine kısa tonlar kod ile WAV formatında
/// bellekte üretilir; böylece projeye ek dosya eklemek gerekmez.
/// </summary>
public sealed class SesEfektleri : IDisposable
{
    private const int OrneklemeHizi = 22050;

    private readonly SoundPlayer _ziplama;
    private readonly SoundPlayer _puan;
    private readonly SoundPlayer _carpma;

    public bool Acik { get; set; } = true;

    public SesEfektleri()
    {
        _ziplama = OynaticiOlustur(TonUret((620, 0.04), (840, 0.05)));
        _puan = OynaticiOlustur(TonUret((988, 0.07), (1319, 0.13)));
        _carpma = OynaticiOlustur(TonUret((260, 0.09), (160, 0.10), (110, 0.18)));
    }

    public void ZiplamaSesi() => Cal(_ziplama);

    public void PuanSesi() => Cal(_puan);

    public void CarpmaSesi() => Cal(_carpma);

    private void Cal(SoundPlayer oynatici)
    {
        if (!Acik)
        {
            return;
        }

        try
        {
            oynatici.Play(); // asenkron çalar, oyunu bekletmez
        }
        catch (InvalidOperationException)
        {
            // Ses aygıtı yoksa oyun sessiz devam eder
        }
    }

    private static SoundPlayer OynaticiOlustur(byte[] wav)
    {
        var oynatici = new SoundPlayer(new MemoryStream(wav));
        oynatici.Load();
        return oynatici;
    }

    /// <summary>
    /// Verilen (frekans, süre) parçalarından 16 bit mono PCM bir WAV dosyası üretir.
    /// </summary>
    private static byte[] TonUret(params (double Frekans, double Sure)[] parcalar)
    {
        int toplamOrnek = parcalar.Sum(p => (int)(p.Sure * OrneklemeHizi));
        int veriBoyutu = toplamOrnek * sizeof(short);

        using var bellek = new MemoryStream();
        using (var yazici = new BinaryWriter(bellek, System.Text.Encoding.ASCII, leaveOpen: true))
        {
            // WAV (RIFF) başlığı
            yazici.Write("RIFF"u8);
            yazici.Write(36 + veriBoyutu);
            yazici.Write("WAVE"u8);
            yazici.Write("fmt "u8);
            yazici.Write(16);                          // fmt bölümü boyutu
            yazici.Write((short)1);                    // PCM
            yazici.Write((short)1);                    // mono
            yazici.Write(OrneklemeHizi);
            yazici.Write(OrneklemeHizi * sizeof(short)); // saniyedeki bayt
            yazici.Write((short)sizeof(short));        // blok hizalama
            yazici.Write((short)16);                   // örnek başına bit
            yazici.Write("data"u8);
            yazici.Write(veriBoyutu);

            foreach ((double frekans, double sure) in parcalar)
            {
                int ornekSayisi = (int)(sure * OrneklemeHizi);
                for (int i = 0; i < ornekSayisi; i++)
                {
                    double t = (double)i / OrneklemeHizi;
                    double giris = Math.Min(1.0, i / (OrneklemeHizi * 0.004)); // tık sesini önler
                    double cikis = 1.0 - (double)i / ornekSayisi;              // yavaşça sönümlenir
                    double deger = Math.Sin(2 * Math.PI * frekans * t) * giris * cikis * 0.30;
                    yazici.Write((short)(deger * short.MaxValue));
                }
            }
        }

        return bellek.ToArray();
    }

    public void Dispose()
    {
        _ziplama.Dispose();
        _puan.Dispose();
        _carpma.Dispose();
    }
}
