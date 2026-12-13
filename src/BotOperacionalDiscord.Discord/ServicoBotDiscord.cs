using BotOperacionalDiscord.Discord.Chamados;
using BotOperacionalDiscord.Discord.Listas;
using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BotOperacionalDiscord.Discord;

public sealed class ServicoBotDiscord : IHostedService
{
    private readonly DiscordSocketClient _cliente;
    private readonly ConfiguracaoDiscord _configuracao;
    private readonly PublicadorPainelChamados _publicadorPainel;
    private readonly ManipuladorInteracoesChamados _manipuladorInteracoes;
    private readonly ManipuladorWebhookListas _manipuladorWebhook;
    private readonly ILogger<ServicoBotDiscord> _logger;

    public ServicoBotDiscord(
        DiscordSocketClient cliente,
        IOptions<ConfiguracaoDiscord> configuracao,
        PublicadorPainelChamados publicadorPainel,
        ManipuladorInteracoesChamados manipuladorInteracoes,
        ManipuladorWebhookListas manipuladorWebhook,
        ILogger<ServicoBotDiscord> logger)
    {
        _cliente = cliente;
        _configuracao = configuracao.Value;
        _publicadorPainel = publicadorPainel;
        _manipuladorInteracoes = manipuladorInteracoes;
        _manipuladorWebhook = manipuladorWebhook;
        _logger = logger;
        _cliente.Log += RegistrarLogAsync;
        _cliente.Ready += AoConectarAsync;
        _cliente.InteractionCreated += _manipuladorInteracoes.ManipularAsync;
        _cliente.MessageReceived += _manipuladorWebhook.ManipularAsync;
    }

    public event EventHandler<string>? EstadoAlterado;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _configuracao.Validar();
        EstadoAlterado?.Invoke(this, "Conectando ao Discord...");
        await _cliente.LoginAsync(TokenType.Bot, _configuracao.Token);
        await _cliente.StartAsync();
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_cliente.ConnectionState == ConnectionState.Disconnected)
        {
            EstadoAlterado?.Invoke(this, "Bot desconectado");
            return;
        }

        await _cliente.StopAsync();
        await _cliente.LogoutAsync();
        EstadoAlterado?.Invoke(this, "Bot desconectado");
    }

    private async Task AoConectarAsync()
    {
        try
        {
            await _publicadorPainel.PublicarAsync(CancellationToken.None);
            EstadoAlterado?.Invoke(this, $"Conectado como {_cliente.CurrentUser.Username}");
            _logger.LogInformation("Bot conectado ao servidor {ServidorId}", _configuracao.ServidorId);
        }
        catch (Exception excecao)
        {
            EstadoAlterado?.Invoke(this, "Conectado, mas não foi possível publicar o painel");
            _logger.LogError(excecao, "Falha ao preparar o painel após a conexão do bot");
        }
    }

    private Task RegistrarLogAsync(LogMessage mensagem)
    {
        if (mensagem.Exception is null)
        {
            _logger.LogInformation("Discord {Origem}: {Mensagem}", mensagem.Source, mensagem.Message);
        }
        else
        {
            _logger.LogError(mensagem.Exception, "Discord {Origem}: {Mensagem}", mensagem.Source, mensagem.Message);
        }

        return Task.CompletedTask;
    }
}
