using System.Drawing;
using System.Drawing.Drawing2D;

namespace BotOperacionalDiscord.Desktop.Resources.Controles;

internal static class CaminhoArredondado
{
    public static GraphicsPath Criar(Rectangle limites, int raio)
    {
        var caminho = new GraphicsPath();
        if (limites.Width <= 0 || limites.Height <= 0)
        {
            return caminho;
        }

        var diametro = Math.Min(raio * 2, Math.Min(limites.Width, limites.Height));
        if (diametro == 0)
        {
            caminho.AddRectangle(limites);
            return caminho;
        }

        caminho.AddArc(limites.X, limites.Y, diametro, diametro, 180, 90);
        caminho.AddArc(limites.Right - diametro, limites.Y, diametro, diametro, 270, 90);
        caminho.AddArc(limites.Right - diametro, limites.Bottom - diametro, diametro, diametro, 0, 90);
        caminho.AddArc(limites.X, limites.Bottom - diametro, diametro, diametro, 90, 90);
        caminho.CloseFigure();
        return caminho;
    }
}
