using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BotOperacionalDiscord.Desktop.Resources.Controles;

internal sealed class IndicadorStatus : Control
{
    private Color _cor = Color.FromArgb(139, 151, 174);

    public IndicadorStatus()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);
        BackColor = Color.Transparent;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal Color Cor
    {
        get => _cor;
        set
        {
            _cor = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        var diametro = Math.Min(Width, Height);
        var x = (Width - diametro) / 2F;
        var y = (Height - diametro) / 2F;
        var halo = RectangleF.Inflate(new RectangleF(x, y, diametro, diametro), -1F, -1F);
        var nucleo = RectangleF.Inflate(halo, -4F, -4F);

        using var pincelHalo = new SolidBrush(Color.FromArgb(42, _cor));
        using var pincelNucleo = new SolidBrush(_cor);
        e.Graphics.FillEllipse(pincelHalo, halo);
        e.Graphics.FillEllipse(pincelNucleo, nucleo);
    }
}
