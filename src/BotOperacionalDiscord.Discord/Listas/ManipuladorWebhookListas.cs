using BotOperacionalDiscord.Application.Listas;
using BotOperacionalDiscord.Domain.Listas;
using System.Collections.Concurrent;
using System.Text;
using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BotOperacionalDiscord.Discord.Listas;

public sealed class ManipuladorWebhookListas(
    DiscordSocketClient cliente,
    IOptions<ConfiguracaoDiscord> configuracao,
    IServiceScopeFactory escopos,
    ILogger<ManipuladorWebhookListas> logger)
{
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _bloqueiosPorTorre = new(StringComparer.Ordinal);

    public async Task ManipularAsync(SocketMessage mensagem)
    {
        if (!mensagem.Author.IsWebhook || mensagem.Channel.Id != configuracao.Value.CanalEntradaListasId)
        {
            return;
        }

        if (mensagem.Channel is not SocketGuildChannel canalOrigem ||
            canalOrigem.Guild.Id != configuracao.Value.ServidorId)
        {
            return;
        }

        var eventoRecebido = LeitorEventoListaWebhook.Ler(mensagem);
        var sigla = LeitorEventoListaWebhook.NormalizarSigla(eventoRecebido?.SiglaTorre);
        if (eventoRecebido is null || sigla is null)
        {
            logger.LogWarning("Webhook ignorado: sigla de torre ausente ou inválida");
            return;
        }

        var evento = eventoRecebido with { SiglaTorre = sigla };

        var bloqueio = _bloqueiosPorTorre.GetOrAdd(sigla, _ => new SemaphoreSlim(1, 1));
        await bloqueio.WaitAsync();

        try
        {
            await ProcessarEventoAsync(mensagem, evento);
        }
        catch (Exception excecao)
        {
            logger.LogError(excecao, "Falha ao processar webhook da torre {Sigla}", sigla);
        }
        finally
        {
            bloqueio.Release();
        }
    }

    private async Task ProcessarEventoAsync(SocketMessage mensagem, EventoListaWebhook evento)
    {
        var sigla = evento.SiglaTorre;

        if (evento.TipoEvento != TipoEventoLista.Informativo &&
            (string.IsNullOrWhiteSpace(evento.ResponsavelNome) || string.IsNullOrWhiteSpace(evento.NomeComputador)))
        {
            logger.LogWarning("Evento de lista ignorado para a torre {Sigla}: campos de responsável ou computador ausentes", sigla);
            return;
        }

        var servidor = cliente.GetGuild(configuracao.Value.ServidorId);
        if (servidor is null)
        {
            logger.LogWarning("Servidor configurado não está disponível no cliente Discord");
            return;
        }

        var canalTorre = await ObterOuCriarCanalTorreAsync(servidor, sigla);
        if (canalTorre is null)
        {
            return;
        }

        using var escopo = escopos.CreateScope();
        var repositorio = escopo.ServiceProvider.GetRequiredService<IRepositorioSessoesUsoLista>();
        await RestaurarSessaoAtivaAsync(canalTorre, sigla, repositorio);

        var useCase = escopo.ServiceProvider.GetRequiredService<ProcessarEventoListaUseCase>();
        var resultado = await useCase.ExecutarAsync(new ProcessarEventoListaCommand(
            sigla,
            evento.ResponsavelNome ?? "",
            evento.NomeComputador ?? "",
            evento.TipoEvento,
            evento.RecebidoEmUtc));

        await PublicarResultadoAsync(canalTorre, mensagem, evento, resultado, escopo.ServiceProvider);

        if (resultado is ResultadoProcessamentoLista.SessaoIniciada or
            ResultadoProcessamentoLista.SessaoLiberada or
            ResultadoProcessamentoLista.SemSessaoAtiva or
            ResultadoProcessamentoLista.RepassarInformativo)
        {
            await EncaminharAnexosAsync(canalTorre, mensagem);
        }
    }

    private async Task<IMessageChannel?> ObterOuCriarCanalTorreAsync(SocketGuild servidor, string sigla)
    {
        var nomeCanal = $"│🗼︱{sigla.ToLowerInvariant()}";
        var canalExistente = servidor.TextChannels.FirstOrDefault(canal =>
            canal.CategoryId == configuracao.Value.CategoriaTorresId &&
            string.Equals(NormalizarNomeCanal(canal.Name), NormalizarNomeCanal(nomeCanal), StringComparison.Ordinal));

        if (canalExistente is not null)
        {
            return canalExistente;
        }

        if (servidor.GetCategoryChannel(configuracao.Value.CategoriaTorresId) is null)
        {
            logger.LogError("Categoria de torres {CategoriaId} não encontrada", configuracao.Value.CategoriaTorresId);
            return null;
        }

        return await servidor.CreateTextChannelAsync(nomeCanal, propriedades =>
        {
            propriedades.CategoryId = configuracao.Value.CategoriaTorresId;
        });
    }

    private async Task RestaurarSessaoAtivaAsync(
        IMessageChannel canal,
        string sigla,
        IRepositorioSessoesUsoLista repositorio)
    {
        var sessaoAtiva = await repositorio.BuscarUsoAtivoPorSiglaAsync(sigla, CancellationToken.None);
        if (sessaoAtiva is not null)
        {
            return;
        }

        var mensagens = await canal.GetMessagesAsync(limit: 20).FlattenAsync();
        var aberturas = mensagens
            .SelectMany(mensagem => mensagem.Embeds.Select(embed => new { Mensagem = mensagem, Embed = embed }))
            .Where(item => item.Embed.Title is not null &&
                           item.Embed.Title.Contains("ATENÇÃO", StringComparison.OrdinalIgnoreCase) &&
                           item.Embed.Title.Contains("LISTA ABERTA", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(item => item.Mensagem.Timestamp)
            .FirstOrDefault();

        if (aberturas is null)
        {
            return;
        }

        var liberacaoMaisRecente = mensagens
            .Where(mensagem => mensagem.Embeds.Any(embed =>
                embed.Title?.Contains("LIBERADA", StringComparison.OrdinalIgnoreCase) == true))
            .OrderByDescending(mensagem => mensagem.Timestamp)
            .FirstOrDefault();

        if (liberacaoMaisRecente is not null && liberacaoMaisRecente.Timestamp > aberturas.Mensagem.Timestamp)
        {
            return;
        }

        var responsavel = aberturas.Embed.Fields
            .FirstOrDefault(campo => campo.Name.Contains("USU", StringComparison.OrdinalIgnoreCase))
            .Value;
        var computador = aberturas.Embed.Fields
            .FirstOrDefault(campo => campo.Name.Contains("COMPUTADOR", StringComparison.OrdinalIgnoreCase))
            .Value;

        if (string.IsNullOrWhiteSpace(responsavel) || string.IsNullOrWhiteSpace(computador))
        {
            logger.LogWarning("Não foi possível recuperar a sessão ativa da torre {Sigla} pelo histórico do Discord", sigla);
            return;
        }

        var sessao = SessaoUsoLista.Abrir(
            sigla,
            responsavel,
            computador,
            aberturas.Mensagem.Timestamp);

        await repositorio.AdicionarAsync(sessao, CancellationToken.None);
        logger.LogInformation("Sessão ativa recuperada do histórico para a torre {Sigla}", sigla);
    }

    private async Task PublicarResultadoAsync(
        IMessageChannel canal,
        SocketMessage mensagem,
        EventoListaWebhook evento,
        ResultadoProcessamentoLista resultado,
        IServiceProvider servicos)
    {
        switch (resultado)
        {
            case ResultadoProcessamentoLista.AberturaDuplicadaPeloResponsavel:
                return;
            case ResultadoProcessamentoLista.SessaoIniciada:
                await RepassarEmbedsAsync(canal, mensagem, new Color(237, 66, 69), "🚨 ");
                return;
            case ResultadoProcessamentoLista.SessaoLiberada:
                await RepassarEmbedsAsync(canal, mensagem, new Color(87, 242, 135), "✅ ");
                return;
            case ResultadoProcessamentoLista.ConflitoDeUso:
                await PublicarConflitoAsync(canal, evento, servicos);
                return;
            case ResultadoProcessamentoLista.LiberacaoNegada:
                await PublicarLiberacaoNegadaAsync(canal, evento);
                return;
            case ResultadoProcessamentoLista.SemSessaoAtiva:
                await EnviarAvisoAsync(canal, "ℹ️ Liberação sem uso ativo", "Não há uma sessão ativa para liberar nesta torre.", new Color(88, 101, 242));
                return;
            case ResultadoProcessamentoLista.RepassarInformativo:
                await RepassarEmbedsAsync(canal, mensagem, new Color(88, 101, 242), "📡 ");
                return;
            case ResultadoProcessamentoLista.SiglaIgnorada:
                return;
        }
    }

    private async Task PublicarConflitoAsync(
        IMessageChannel canal,
        EventoListaWebhook evento,
        IServiceProvider servicos)
    {
        var repositorio = servicos.GetRequiredService<IRepositorioSessoesUsoLista>();
        var sessaoAtiva = await repositorio.BuscarUsoAtivoPorSiglaAsync(
            evento.SiglaTorre,
            CancellationToken.None);

        var embed = new EmbedBuilder()
            .WithTitle("⚠️ Lista já está em uso")
            .WithColor(new Color(255, 166, 0))
            .WithDescription("A lista não pode ser aberta por outro usuário enquanto a sessão atual não for liberada.")
            .AddField("Responsável atual", sessaoAtiva?.ResponsavelNome ?? "Indisponível", true)
            .AddField("Computador atual", sessaoAtiva?.NomeComputador ?? "Indisponível", true)
            .AddField("Tentativa", evento.ResponsavelNome ?? "-", true)
            .AddField("Computador da tentativa", evento.NomeComputador ?? "-", true)
            .AddField("Torre", evento.SiglaTorre, true)
            .WithFooter("Coordenação automática de listas")
            .Build();

        await canal.SendMessageAsync(embed: embed);
    }

    private static async Task PublicarLiberacaoNegadaAsync(IMessageChannel canal, EventoListaWebhook evento)
    {
        var embed = new EmbedBuilder()
            .WithTitle("ℹ️ Tentativa de liberação cancelada")
            .WithColor(new Color(88, 101, 242))
            .AddField("Usuário", evento.ResponsavelNome ?? "-", true)
            .AddField("Computador", evento.NomeComputador ?? "-", true)
            .AddField("Torre", evento.SiglaTorre, true)
            .WithDescription("Somente quem iniciou a sessão, no mesmo computador, pode liberar a lista.")
            .WithFooter("Coordenação automática de listas")
            .Build();

        await canal.SendMessageAsync(embed: embed);
    }

    private static async Task RepassarEmbedsAsync(
        IMessageChannel canal,
        SocketMessage mensagem,
        Color cor,
        string prefixoTitulo)
    {
        foreach (var embedOrigem in mensagem.Embeds)
        {
            var embed = new EmbedBuilder()
                .WithTitle($"{prefixoTitulo}{embedOrigem.Title ?? "Atualização de lista"}")
                .WithColor(cor)
                .WithFooter("Coordenação automática de listas");

            if (!string.IsNullOrWhiteSpace(embedOrigem.Description))
            {
                embed.WithDescription(embedOrigem.Description);
            }

            foreach (var campo in embedOrigem.Fields)
            {
                if (!string.IsNullOrWhiteSpace(campo.Value))
                {
                    embed.AddField(AdicionarEmojiCampo(campo.Name), campo.Value, campo.Inline);
                }
            }

            await canal.SendMessageAsync(embed: embed.Build());
        }
    }

    private static string AdicionarEmojiCampo(string nomeCampo)
    {
        var normalizado = nomeCampo.ToUpperInvariant();
        var emoji = normalizado.Contains("USUÁRIO") ? "🧑‍💻 " :
            normalizado.Contains("SIGLA") ? "🔖 " :
            normalizado.Contains("COMPUTADOR") ? "💻 " :
            normalizado.Contains("ARQUIVO") ? "📄 " :
            normalizado.Contains("DATA/HORA") ? "🕒 " :
            normalizado.Contains("DURAÇÃO") ? "⏱️ " :
            normalizado.Contains("ALTERAÇÕES") ? "✏️ " :
            string.Empty;

        return $"{emoji}{nomeCampo}";
    }

    private static Task EnviarAvisoAsync(IMessageChannel canal, string titulo, string descricao, Color cor)
    {
        var embed = new EmbedBuilder()
            .WithTitle(titulo)
            .WithDescription(descricao)
            .WithColor(cor)
            .WithFooter("Coordenação automática de listas")
            .Build();

        return canal.SendMessageAsync(embed: embed);
    }

    private static async Task EncaminharAnexosAsync(IMessageChannel canal, SocketMessage mensagem)
    {
        foreach (var anexo in mensagem.Attachments)
        {
            await canal.SendMessageAsync(anexo.Url);
        }
    }

    private static string NormalizarNomeCanal(string nome) =>
        nome.Trim().Normalize(NormalizationForm.FormKC).ToLowerInvariant();
}
