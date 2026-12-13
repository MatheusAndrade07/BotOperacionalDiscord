using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BotOperacionalDiscord.Discord.Chamados;

public sealed class PublicadorPainelChamados(
    DiscordSocketClient cliente,
    IOptions<ConfiguracaoDiscord> configuracao,
    ILogger<PublicadorPainelChamados> logger)
{
    private const int TamanhoPaginaHistorico = 100;
    private const string TituloPainel = "📩 Abertura de Chamados";

    public async Task PublicarAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var servidor = cliente.GetGuild(configuracao.Value.ServidorId)
            ?? throw new InvalidOperationException("O servidor configurado não foi encontrado.");
        var canal = servidor.GetTextChannel(configuracao.Value.CanalPainelChamadosId)
            ?? throw new InvalidOperationException("O canal do painel de chamados não foi encontrado.");

        await ExcluirPaineisAnterioresAsync(canal);

        var painel = new EmbedBuilder()
            .WithTitle(TituloPainel)
            .WithDescription("Abra um chamado pelo botão abaixo. Escolha o setor, descreva a solicitação e indique a prioridade.")
            .WithColor(new Color(88, 101, 242))
            .WithFooter("Central de atendimento")
            .Build();

        var botaoAbrirChamado = new ButtonBuilder()
            .WithCustomId("chamado:abrir")
            .WithLabel("Abrir chamado")
            .WithEmote(new Emoji("📩"))
            .WithStyle(ButtonStyle.Primary);

        await canal.SendMessageAsync(
            embed: painel,
            components: new ComponentBuilder().WithButton(botaoAbrirChamado).Build());

        logger.LogInformation("Painel de chamados publicado no canal {CanalId}", canal.Id);
    }

    private async Task ExcluirPaineisAnterioresAsync(IMessageChannel canal)
    {
        var mensagens = (await canal.GetMessagesAsync(limit: TamanhoPaginaHistorico).FlattenAsync()).ToArray();

        while (mensagens.Length > 0)
        {
            var paineisAnteriores = mensagens
                .Where(mensagem => mensagem.Author.Id == cliente.CurrentUser.Id &&
                                   mensagem.Embeds.Any(embed => embed.Title == TituloPainel))
                .ToArray();

            foreach (var painelAnterior in paineisAnteriores)
            {
                await painelAnterior.DeleteAsync();
            }

            if (mensagens.Length < TamanhoPaginaHistorico)
            {
                return;
            }

            var mensagemMaisAntigaId = mensagens.Min(mensagem => mensagem.Id);
            mensagens = (await canal.GetMessagesAsync(
                mensagemMaisAntigaId,
                Direction.Before,
                TamanhoPaginaHistorico).FlattenAsync()).ToArray();
        }
    }
}
