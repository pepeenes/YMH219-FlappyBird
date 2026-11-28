using System.ComponentModel;
using FlappyBird.Motor;

namespace FlappyBird.Kontroller;

/// <summary>
/// Oyunun çizildiği kontrol. Titremeyi önlemek için çift tamponlama (double buffering) kullanır
/// ve oyunu mantıksal boyuttan (420x640) kendi boyutuna ölçekleyerek çizer.
/// </summary>
public class OyunPaneli : Control
{
    public OyunPaneli()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint
                 | ControlStyles.ResizeRedraw
                 | ControlStyles.Selectable, true);
        TabStop = true;
    }

    /// <summary>Çizilecek oyun. Tasarım zamanında null olabilir.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public OyunMotoru? Motor { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (Motor is null)
        {
            e.Graphics.Clear(Color.SkyBlue); // Visual Studio tasarım ekranı için
            return;
        }

        float olcek = Math.Min(Width / OyunMotoru.Genislik, Height / OyunMotoru.Yukseklik);
        e.Graphics.ScaleTransform(olcek, olcek);
        Motor.Ciz(e.Graphics);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Focus();
        base.OnMouseDown(e);
    }
}
