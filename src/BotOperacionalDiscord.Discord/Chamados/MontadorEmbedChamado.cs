using BotOperacionalDiscord.Domain.Chamados;
using Discord;

namespace BotOperacionalDiscord.Discord.Chamados;

internal static class MontadorEmbedChamado
{
    private const string EspacadorVisual = "\u200b";

    public static Embed Criar(Chamado chamado, string mencaoSolicitante)
    {
        var dataLocal = chamado.CriadoEmUtc.ToLocalTime();

        return new EmbedBuilder()
            .WithTitle($"{ObterEmojiPrioridade(chamado.Prioridade)} {chamado.Titulo}")
            .WithColor(ObterCorPrioridade(chamado.Prioridade))
            .AddField("Solicitante", mencaoSolicitante, true)
            .AddField("Setor", ObterNomeSetor(chamado.Setor), true)
            .AddField(EspacadorVisual, EspacadorVisual)
            .AddField("Prioridade", ObterNomePrioridade(chamado.Prioridade), true)
            .AddField("Status", ObterTextoStatus(chamado.Status), true)
            .AddField(EspacadorVisual, EspacadorVisual)
            .AddField("Descrição da solicitação", chamado.Descricao)
            .WithFooter($"Aberto em {dataLocal:dd/MM/yyyy HH:mm} | ID: {chamado.Id}")
            .Build();
    }

    public static Embed CriarPrevia(string setor, PrioridadeChamado prioridade, string titulo, string descricao)
    {
        return new EmbedBuilder()
            .WithTitle("📝 Confira o chamado")
            .WithColor(ObterCorPrioridade(prioridade))
            .AddField("Setor", ObterNomeSetor(setor), true)
            .AddField("Prioridade", ObterNomePrioridade(prioridade), true)
            .AddField(EspacadorVisual, EspacadorVisual)
            .AddField("Título", titulo)
            .AddField(EspacadorVisual, EspacadorVisual)
            .AddField("Descrição", LimitarTexto(descricao, 1000))
            .Build();
    }

    public static Embed AtualizarStatus(Embed embedOriginal, Chamado chamado, string? encerradoPor = null)
    {
        var builder = new EmbedBuilder()
            .WithTitle(chamado.EncerradoEmUtc.HasValue ? "✅ CHAMADO ENCERRADO" : embedOriginal.Title)
            .WithColor(chamado.EncerradoEmUtc.HasValue ? new Color(46, 204, 113) : ObterCorPrioridade(chamado.Prioridade));

        foreach (var campo in embedOriginal.Fields)
        {
            builder.AddField(
                campo.Name,
                campo.Name == "Status" ? ObterTextoStatus(chamado.Status) : campo.Value,
                campo.Inline);
        }

        var rodape = encerradoPor is null
            ? embedOriginal.Footer?.Text
            : $"Encerrado por {encerradoPor} | ID: {chamado.Id}";

        if (!string.IsNullOrWhiteSpace(rodape))
        {
            builder.WithFooter(rodape);
        }

        if (embedOriginal.Timestamp.HasValue)
        {
            builder.WithTimestamp(embedOriginal.Timestamp.Value);
        }

        return builder.Build();
    }

    public static MessageComponent CriarComponentes(Guid chamadoId, bool encerrado)
    {
        if (encerrado)
        {
            return new ComponentBuilder().Build();
        }

        var opcoesStatus = new SelectMenuBuilder()
            .WithCustomId($"chamado:status:{chamadoId}")
            .WithPlaceholder("Atualizar status do chamado")
            .AddOption("Recebido", StatusChamado.Recebido.ToString(), "Aguardando atendimento", new Emoji("📥"))
            .AddOption("Em análise", StatusChamado.EmAnalise.ToString(), "Chamado em análise", new Emoji("🔍"))
            .AddOption("Em andamento", StatusChamado.EmAndamento.ToString(), "Trabalho em andamento", new Emoji("⚙️"))
            .AddOption("Aguardando retorno", StatusChamado.AguardandoRetorno.ToString(), "Aguardando informações", new Emoji("⏳"))
            .AddOption("Concluído", StatusChamado.Concluido.ToString(), "Chamado concluído", new Emoji("✅"))
            .AddOption("Cancelado", StatusChamado.Cancelado.ToString(), "Chamado cancelado", new Emoji("❌"));

        var botaoEncerrar = new ButtonBuilder()
            .WithCustomId($"chamado:encerrar:{chamadoId}")
            .WithLabel("Encerrar chamado")
            .WithEmote(new Emoji("🔒"))
            .WithStyle(ButtonStyle.Danger);

        return new ComponentBuilder()
            .WithSelectMenu(opcoesStatus)
            .WithButton(botaoEncerrar)
            .Build();
    }

    public static string ObterTextoStatus(StatusChamado status) => status switch
    {
        StatusChamado.Recebido => "📥 Recebido",
        StatusChamado.EmAnalise => "🔍 Em análise",
        StatusChamado.EmAndamento => "⚙️ Em andamento",
        StatusChamado.AguardandoRetorno => "⏳ Aguardando retorno",
        StatusChamado.Concluido => "✅ Concluído",
        StatusChamado.Cancelado => "❌ Cancelado",
        _ => throw new ArgumentOutOfRangeException(nameof(status))
    };

    private static string ObterNomeSetor(string setor) => setor switch
    {
        "tecnologia" => "Tecnologia",
        "engenharia" => "Engenharia",
        "operacoes" => "Operações",
        _ => setor
    };

    private static string ObterNomePrioridade(PrioridadeChamado prioridade) => prioridade switch
    {
        PrioridadeChamado.Baixa => "Baixa",
        PrioridadeChamado.Media => "Média",
        PrioridadeChamado.Alta => "Alta",
        _ => throw new ArgumentOutOfRangeException(nameof(prioridade))
    };

    private static string ObterEmojiPrioridade(PrioridadeChamado prioridade) => prioridade switch
    {
        PrioridadeChamado.Baixa => "🟢",
        PrioridadeChamado.Media => "🟡",
        PrioridadeChamado.Alta => "🔴",
        _ => throw new ArgumentOutOfRangeException(nameof(prioridade))
    };

    private static Color ObterCorPrioridade(PrioridadeChamado prioridade) => prioridade switch
    {
        PrioridadeChamado.Baixa => new Color(46, 204, 113),
        PrioridadeChamado.Media => new Color(241, 196, 15),
        PrioridadeChamado.Alta => new Color(231, 76, 60),
        _ => throw new ArgumentOutOfRangeException(nameof(prioridade))
    };

    private static string LimitarTexto(string valor, int tamanhoMaximo) =>
        valor.Length <= tamanhoMaximo ? valor : $"{valor[..tamanhoMaximo]}...";
}
