using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace BotOperacionalDiscord.Desktop.Resources.Controles;

internal sealed class BotaoArredondado : Button
{
    private bool _cursorSobreBotao;
    private bool _pressionado;
    private int _raioCanto = 12;
    private Color _corNormal = Color.FromArgb(88, 101, 242);
    private Color _corHover = Color.FromArgb(111, 122, 250);
    private Color _corPressionada = Color.FromArgb(72, 83, 211);
    private Color _corBorda = Color.FromArgb(131, 141, 255);

    public BotaoArredondado()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        UseVisualStyleBackColor = false;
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
    internal Color CorNormal
    {
        get => _corNormal;
        set
        {
            _corNormal = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal Color CorHover
    {
        get => _corHover;
        set
        {
            _corHover = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal Color CorPressionada
    {
        get => _corPressionada;
        set
        {
            _corPressionada = value;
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

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _cursorSobreBotao = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _cursorSobreBotao = false;
        _pressionado = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        _pressionado = e.Button == MouseButtons.Left;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _pressionado = false;
        Invalidate();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Invalidate();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        e.Graphics.CompositingQuality = CompositingQuality.HighQuality;
        e.Graphics.Clear(Parent?.BackColor ?? BackColor);
        var limites = ClientRectangle;
        limites.Inflate(-2, -2);
        using var caminho = CaminhoArredondado.Criar(limites, _raioCanto);
        var corFundo = !Enabled
            ? Color.FromArgb(69, 77, 102)
            : _pressionado
                ? _corPressionada
                : _cursorSobreBotao
                    ? _corHover
                    : _corNormal;

        using (var pincel = new SolidBrush(corFundo))
        {
            e.Graphics.FillPath(pincel, caminho);
        }

        using (var caneta = new Pen(_corBorda, 1F))
        {
            e.Graphics.DrawPath(caneta, caminho);
        }

        var corTexto = Enabled ? ForeColor : Color.FromArgb(190, 196, 211);
        var limitesTexto = Rectangle.Inflate(ClientRectangle, -12, -4);
        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            limitesTexto,
            corTexto,
            TextFormatFlags.HorizontalCenter |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine |
            TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPadding);
    }

}
