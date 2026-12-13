using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BotOperacionalDiscord.Desktop.Resources.Controles;

internal sealed class PainelArredondado : Panel
{
    private int _raioCanto = 18;
    private Color _corBorda = Color.Transparent;

    public PainelArredondado()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
        BorderStyle = BorderStyle.None;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal int RaioCanto
    {
        get => _raioCanto;
        set
        {
            _raioCanto = Math.Max(0, value);
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal Color CorBorda
    {
        get => _corBorda;
        set
        {
            _corBorda = value;
            Invalidate();
        }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? SystemColors.Control);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        e.Graphics.CompositingQuality = CompositingQuality.HighQuality;
        var limites = ClientRectangle;
        limites.Inflate(-1, -1);
        using var caminho = CaminhoArredondado.Criar(limites, _raioCanto);
        using var pincel = new SolidBrush(BackColor);
        e.Graphics.FillPath(pincel, caminho);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_corBorda == Color.Transparent || Width <= 1 || Height <= 1)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        e.Graphics.CompositingQuality = CompositingQuality.HighQuality;
        var limites = ClientRectangle;
        limites.Inflate(-2, -2);
        using var caminho = CaminhoArredondado.Criar(limites, _raioCanto);
        using var caneta = new Pen(_corBorda, 1F);
        e.Graphics.DrawPath(caneta, caminho);
    }

}
