using Microsoft.Extensions.DependencyInjection;

namespace BotOperacionalDiscord.Desktop;

internal static class InicializacaoAplicacao
{
    [STAThread]
    private static async Task Main()
    {
        ApplicationConfiguration.Initialize();

        using var host = ComposicaoAplicacao.CriarHost();
        var bot = host.Services.GetRequiredService<BotOperacionalDiscord.Discord.ServicoBotDiscord>();
        using var recursoIcone = typeof(InicializacaoAplicacao).Assembly.GetManifestResourceStream("icone-bot.ico")
            ?? throw new InvalidOperationException("O ícone do aplicativo não foi encontrado.");
        using var icone = new Icon(recursoIcone);
        using var janela = new JanelaPrincipal(host, bot) { Icon = icone };
        System.Windows.Forms.Application.Run(janela);
        await janela.EncerrarAsync();
    }
}
