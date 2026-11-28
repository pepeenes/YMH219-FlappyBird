using System.Diagnostics;
using FlappyBird.Motor;
using FlappyBird.Servisler;

namespace FlappyBird.Formlar;

/// <summary>
/// Oyun penceresi. Timer ile oyun döngüsünü çalıştırır, klavye/fare olaylarını
/// <see cref="OyunMotoru"/>'na iletir ve yan paneldeki bilgileri günceller.
/// </summary>
public partial class AnaForm : Form
{
    private readonly OyunMotoru _motor;
    private readonly RekorDeposu _rekorDeposu;
    private readonly SesEfektleri _sesler = new();
    private readonly Stopwatch _kronometre = new();
    private TimeSpan _sonKareZamani;

    /// <summary>Tuş basılı tutulduğunda sürekli zıplamayı engellemek için (KeyUp'ta sıfırlanır).</summary>
    private bool _ziplamaTusuBasili;

    /// <summary>
    /// Son zıplamadan bu yana geçen süre. KeyUp olayı herhangi bir sebeple gelmezse
    /// (ör. tuş bırakılırken odak değişirse) tuşun kilitli kalmaması için kullanılır.
    /// </summary>
    private readonly Stopwatch _ziplamaSayaci = Stopwatch.StartNew();
    private const int TusKilidiSuresiMs = 300;

    private bool _zorlukListesiDolduruluyor;

    public AnaForm()
    {
        InitializeComponent();

        _rekorDeposu = new RekorDeposu(RekorDeposu.VarsayilanDosyaYolu());
        _motor = new OyunMotoru(_rekorDeposu);
        _motor.BilgilerDegisti += (_, _) => BilgileriGuncelle();
        _motor.Ziplandi += (_, _) => _sesler.ZiplamaSesi();
        _motor.PuanAlindi += (_, _) => _sesler.PuanSesi();
        _motor.OyunBitti += Motor_OyunBitti;
        oyunPaneli.Motor = _motor;

        // Kaynakları (ses oynatıcıları) form kapanınca serbest bırak
        FormClosed += (_, _) => _sesler.Dispose();

        _zorlukListesiDolduruluyor = true;
        cmbZorluk.Items.AddRange(new object[] { Zorluk.Kolay, Zorluk.Normal, Zorluk.Zor });
        cmbZorluk.SelectedItem = _motor.Zorluk;
        _zorlukListesiDolduruluyor = false;
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        BilgileriGuncelle();
        _kronometre.Start();
        tmrOyun.Start();
        oyunPaneli.Focus();
    }

    /// <summary>Oyun döngüsü: her tikte oyunu ilerletir ve yeniden çizer.</summary>
    private void TmrOyun_Tick(object? sender, EventArgs e)
    {
        TimeSpan simdi = _kronometre.Elapsed;
        float dt = (float)(simdi - _sonKareZamani).TotalSeconds;
        _sonKareZamani = simdi;

        // Pencere sürüklenirken vb. uzun bir takılma olursa kuş engellerin içinden geçmesin
        dt = Math.Min(dt, 0.05f);

        _motor.Guncelle(dt);
        oyunPaneli.Invalidate();
    }

    #region Klavye ve fare

    private void AnaForm_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
            case Keys.Up:
            case Keys.W:
                if (!_ziplamaTusuBasili || _ziplamaSayaci.ElapsedMilliseconds > TusKilidiSuresiMs)
                {
                    _ziplamaTusuBasili = true;
                    _ziplamaSayaci.Restart();
                    _motor.Zipla();
                }

                break;

            case Keys.P:
            case Keys.Escape:
                _motor.DuraklatVeyaDevamEt();
                break;

            case Keys.R:
                _motor.YeniOyun();
                break;

            case Keys.Enter:
                if (_motor.Durum == OyunDurumu.Bitti)
                {
                    _motor.YeniOyun();
                }

                break;

            case Keys.M:
                chkSes.Checked = !chkSes.Checked;
                break;

            default:
                return;
        }

        // Tuş başka bir kontrole (ör. buton) gitmesin
        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void AnaForm_KeyUp(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Up or Keys.W)
        {
            _ziplamaTusuBasili = false;
            e.Handled = true;
        }
    }

    /// <summary>Ok tuşları ve boşluk normalde odak değiştirmek için kullanılır; oyun paneli için bunları "girdi tuşu" yapıyoruz.</summary>
    private void OyunPaneli_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
    {
        if (e.KeyCode is Keys.Up or Keys.Down or Keys.Left or Keys.Right or Keys.Space)
        {
            e.IsInputKey = true;
        }
    }

    private void OyunPaneli_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _motor.Zipla();
        }
    }

    #endregion

    #region Butonlar ve ayarlar

    private void BtnYeniOyun_Click(object? sender, EventArgs e)
    {
        _motor.YeniOyun();
        oyunPaneli.Focus();
    }

    private void BtnDuraklat_Click(object? sender, EventArgs e)
    {
        _motor.DuraklatVeyaDevamEt();
        oyunPaneli.Focus();
    }

    private void CmbZorluk_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_zorlukListesiDolduruluyor || cmbZorluk.SelectedItem is not Zorluk secilen)
        {
            return;
        }

        if (!_motor.ZorlukSec(secilen))
        {
            // Oyun sürerken zorluk değiştirilemez: eski seçime dön
            _zorlukListesiDolduruluyor = true;
            cmbZorluk.SelectedItem = _motor.Zorluk;
            _zorlukListesiDolduruluyor = false;
        }

        oyunPaneli.Focus();
    }

    private void ChkSes_CheckedChanged(object? sender, EventArgs e)
    {
        _sesler.Acik = chkSes.Checked;
        oyunPaneli.Focus();
    }

    private void Motor_OyunBitti(object? sender, EventArgs e)
    {
        _sesler.CarpmaSesi();

        // Rekor dosyaya yazılamadıysa kullanıcıyı bilgilendir (oyun durmaz)
        if (_rekorDeposu.SonHata is string hata)
        {
            lblRekor.Text = "Rekor kaydedilemedi!";
            toolTip.SetToolTip(lblRekor, hata);
        }
    }

    /// <summary>Pencere arka plana geçerse oyunu otomatik duraklat.</summary>
    private void AnaForm_Deactivate(object? sender, EventArgs e)
    {
        _ziplamaTusuBasili = false;
        if (_motor.Durum == OyunDurumu.Oynaniyor)
        {
            _motor.DuraklatVeyaDevamEt();
        }
    }

    #endregion

    private void BilgileriGuncelle()
    {
        lblSkor.Text = _motor.Skor.ToString();
        lblRekor.Text = $"En yüksek ({_motor.Zorluk}): {_motor.EnYuksekSkor}";
        lblSeviye.Text = $"Seviye: {_motor.Seviye}";
        lblHiz.Text = $"Hız: {_motor.Hiz:0} px/sn";

        (string metin, Color renk) = _motor.Durum switch
        {
            OyunDurumu.Hazir => ("Hazır", Color.SteelBlue),
            OyunDurumu.Oynaniyor => ("Oynanıyor", Color.SeaGreen),
            OyunDurumu.Duraklatildi => ("Duraklatıldı", Color.DarkOrange),
            _ => ("GAME OVER", Color.Firebrick)
        };
        lblDurum.Text = $"Durum: {metin}";
        lblDurum.ForeColor = renk;

        bool oyunSuruyor = _motor.Durum is OyunDurumu.Oynaniyor or OyunDurumu.Duraklatildi;
        btnDuraklat.Enabled = oyunSuruyor;
        btnDuraklat.Text = _motor.Durum == OyunDurumu.Duraklatildi ? "Devam Et (P)" : "Duraklat (P)";
        cmbZorluk.Enabled = !oyunSuruyor;
    }
}
