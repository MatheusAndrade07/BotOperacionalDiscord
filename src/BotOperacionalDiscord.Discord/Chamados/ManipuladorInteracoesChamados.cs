using System.Collections.Concurrent;
using BotOperacionalDiscord.Application.Chamados;
using BotOperacionalDiscord.Domain.Chamados;
using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BotOperacionalDiscord.Discord.Chamados;

public sealed class ManipuladorInteracoesChamados(
    DiscordSocketClient cliente,
    IOptions<ConfiguracaoDiscord> configuracao,
    IServiceScopeFactory escopos,
    ILogger<ManipuladorInteracoesChamados> logger)
{
    private readonly ConcurrentDictionary<ulong, RascunhoChamado> _rascunhos = new();

    public async Task ManipularAsync(SocketInteraction interacao)
    {
        try
        {
            switch (interacao)
            {
                case SocketMessageComponent componente:
                    await ManipularComponenteAsync(componente);
                    break;
                case SocketModal modal:
                    await ManipularModalAsync(modal);
                    break;
            }
        }
        catch (Exception excecao)
        {
            logger.LogError(excecao, "Falha ao processar interação {Tipo}", interacao.Type);
            await ResponderErroAsync(interacao);
        }
    }

    private async Task ManipularComponenteAsync(SocketMessageComponent componente)
    {
        switch (componente.Data.CustomId)
        {
            case "chamado:abrir":
                await SolicitarSetorAsync(componente);
                break;
            case "chamado:setor":
                await SolicitarDescricaoAsync(componente);
                break;
            case "chamado:prioridade":
                await ConfirmarRascunhoAsync(componente);
                break;
            case "chamado:confirmar":
                await CriarChamadoAsync(componente);
                break;
            case "chamado:cancelar":
                await CancelarRascunhoAsync(componente);
                break;
            default:
                if (componente.Data.CustomId.StartsWith("chamado:status:", StringComparison.Ordinal))
                {
                    await AlterarStatusAsync(componente);
                }
                else if (componente.Data.CustomId.StartsWith("chamado:encerrar:", StringComparison.Ordinal))
                {
                    await EncerrarChamadoAsync(componente);
                }
                break;
        }
    }

    private async Task SolicitarSetorAsync(SocketMessageComponent componente)
    {
        var menuSetor = new SelectMenuBuilder()
            .WithCustomId("chamado:setor")
            .WithPlaceholder("Selecione o setor")
            .AddOption("Tecnologia", "tecnologia", "Suporte técnico e sistemas", new Emoji("🖥️"))
            .AddOption("Engenharia", "engenharia", "Projetos e processos técnicos", new Emoji("🏗️"))
            .AddOption("Operações", "operacoes", "Solicitações operacionais", new Emoji("⚙️"));

        await componente.RespondAsync(
            "Qual setor deve receber o chamado?",
            components: new ComponentBuilder().WithSelectMenu(menuSetor).Build(),
            ephemeral: true);
    }

    private async Task SolicitarDescricaoAsync(SocketMessageComponent componente)
    {
        var setor = componente.Data.Values.FirstOrDefault();
        if (setor is null || !ObterSetoresDisponiveis().Contains(setor))
        {
            await componente.RespondAsync("Selecione um setor válido.", ephemeral: true);
            return;
        }

        _rascunhos[componente.User.Id] = new RascunhoChamado(setor);

        var modal = new ModalBuilder()
            .WithCustomId("chamado:descricao")
            .WithTitle($"Novo chamado: {ObterNomeSetor(setor)}")
            .AddTextInput("Título", "titulo", TextInputStyle.Short, required: true, maxLength: 120)
            .AddTextInput(
                "Descrição detalhada",
                "descricao",
                TextInputStyle.Paragraph,
                placeholder: "Descreva a solicitação",
                required: true,
                maxLength: 1500)
            .Build();

        await componente.RespondWithModalAsync(modal);
    }

    private async Task ManipularModalAsync(SocketModal modal)
    {
        if (modal.Data.CustomId != "chamado:descricao")
        {
            return;
        }

        if (!_rascunhos.TryGetValue(modal.User.Id, out var rascunho))
        {
            await modal.RespondAsync("O formulário expirou. Inicie um novo chamado.", ephemeral: true);
            return;
        }

        rascunho.Titulo = modal.Data.Components.FirstOrDefault(campo => campo.CustomId == "titulo")?.Value?.Trim();
        rascunho.Descricao = modal.Data.Components.FirstOrDefault(campo => campo.CustomId == "descricao")?.Value?.Trim();

        var menuPrioridade = new SelectMenuBuilder()
            .WithCustomId("chamado:prioridade")
            .WithPlaceholder("Selecione a prioridade")
            .AddOption("Baixa", PrioridadeChamado.Baixa.ToString(), "Pode aguardar", new Emoji("🟢"))
            .AddOption("Média", PrioridadeChamado.Media.ToString(), "Atendimento normal", new Emoji("🟡"))
            .AddOption("Alta", PrioridadeChamado.Alta.ToString(), "Precisa de atenção rápida", new Emoji("🔴"));

        await modal.RespondAsync(
            "Selecione a prioridade do chamado:",
            components: new ComponentBuilder().WithSelectMenu(menuPrioridade).Build(),
            ephemeral: true);
    }

    private async Task ConfirmarRascunhoAsync(SocketMessageComponent componente)
    {
        if (!_rascunhos.TryGetValue(componente.User.Id, out var rascunho) ||
            string.IsNullOrWhiteSpace(rascunho.Titulo) ||
            string.IsNullOrWhiteSpace(rascunho.Descricao) ||
            !Enum.TryParse(componente.Data.Values.FirstOrDefault(), out PrioridadeChamado prioridade))
        {
            await componente.RespondAsync("Os dados do chamado expiraram. Inicie um novo chamado.", ephemeral: true);
            return;
        }

        rascunho.Prioridade = prioridade;

        var embed = MontadorEmbedChamado.CriarPrevia(
            rascunho.Setor,
            prioridade,
            rascunho.Titulo,
            rascunho.Descricao);

        var botoes = new ComponentBuilder()
            .WithButton("Confirmar", "chamado:confirmar", ButtonStyle.Success, new Emoji("✅"))
            .WithButton("Cancelar", "chamado:cancelar", ButtonStyle.Danger, new Emoji("❌"))
            .Build();

        await componente.UpdateAsync(mensagem =>
        {
            mensagem.Content = "Confira os dados antes de enviar:";
            mensagem.Embed = embed;
            mensagem.Components = botoes;
        });
    }

    private async Task CriarChamadoAsync(SocketMessageComponent componente)
    {
        if (!_rascunhos.TryGetValue(componente.User.Id, out var rascunho) ||
            rascunho.Prioridade is null ||
            string.IsNullOrWhiteSpace(rascunho.Titulo) ||
            string.IsNullOrWhiteSpace(rascunho.Descricao))
        {
            await componente.RespondAsync("Os dados do chamado expiraram. Inicie um novo chamado.", ephemeral: true);
            return;
        }

        var servidor = cliente.GetGuild(configuracao.Value.ServidorId);
        if (!configuracao.Value.CanaisChamadosPorSetor.TryGetValue(rascunho.Setor, out var canalId) ||
            servidor?.GetTextChannel(canalId) is not IMessageChannel canal)
        {
            await componente.RespondAsync("O canal desse setor ainda não está configurado.", ephemeral: true);
            return;
        }

        await componente.DeferAsync(ephemeral: true);

        using var escopo = escopos.CreateScope();
        var useCase = escopo.ServiceProvider.GetRequiredService<CriarChamadoUseCase>();
        var chamado = await useCase.ExecutarAsync(new CriarChamadoCommand(
            componente.User.Id,
            componente.User.Username,
            rascunho.Setor,
            rascunho.Titulo,
            rascunho.Descricao,
            rascunho.Prioridade.Value));

        await canal.SendMessageAsync(
            text: $"Novo chamado para {ObterNomeSetor(rascunho.Setor)}",
            embed: MontadorEmbedChamado.Criar(chamado, componente.User.Mention),
            components: MontadorEmbedChamado.CriarComponentes(chamado.Id, encerrado: false));

        _rascunhos.TryRemove(componente.User.Id, out _);
        await componente.FollowupAsync($"Chamado {chamado.Id} criado e enviado ao setor.", ephemeral: true);
    }

    private async Task CancelarRascunhoAsync(SocketMessageComponent componente)
    {
        _rascunhos.TryRemove(componente.User.Id, out _);
        await componente.UpdateAsync(mensagem =>
        {
            mensagem.Content = "Chamado cancelado.";
            mensagem.Embed = null;
            mensagem.Components = null;
        });
    }

    private async Task AlterarStatusAsync(SocketMessageComponent componente)
    {
        if (!TentarObterChamadoId(componente.Data.CustomId, out var chamadoId) ||
            !Enum.TryParse(componente.Data.Values.FirstOrDefault(), out StatusChamado novoStatus))
        {
            await componente.RespondAsync("Não foi possível identificar o chamado ou o status.", ephemeral: true);
            return;
        }

        await componente.DeferAsync(ephemeral: true);
        using var escopo = escopos.CreateScope();
        var useCase = escopo.ServiceProvider.GetRequiredService<AlterarStatusChamadoUseCase>();
        var chamado = await useCase.ExecutarAsync(new AlterarStatusChamadoCommand(
            chamadoId,
            novoStatus,
            componente.User.Id,
            componente.User.Username));

        await componente.Message.ModifyAsync(mensagem =>
        {
            mensagem.Embed = MontadorEmbedChamado.AtualizarStatus(componente.Message.Embeds.First(), chamado);
            mensagem.Components = MontadorEmbedChamado.CriarComponentes(chamado.Id, chamado.EncerradoEmUtc.HasValue);
        });

        await componente.FollowupAsync(
            $"Status atualizado: {MontadorEmbedChamado.ObterTextoStatus(chamado.Status)}.",
            ephemeral: true);
    }

    private async Task EncerrarChamadoAsync(SocketMessageComponent componente)
    {
        if (!TentarObterChamadoId(componente.Data.CustomId, out var chamadoId))
        {
            await componente.RespondAsync("Não foi possível identificar o chamado.", ephemeral: true);
            return;
        }

        await componente.DeferAsync(ephemeral: true);
        using var escopo = escopos.CreateScope();
        var useCase = escopo.ServiceProvider.GetRequiredService<AlterarStatusChamadoUseCase>();
        var chamado = await useCase.ExecutarAsync(new AlterarStatusChamadoCommand(
            chamadoId,
            StatusChamado.Concluido,
            componente.User.Id,
            componente.User.Username));

        await componente.Message.ModifyAsync(mensagem =>
        {
            mensagem.Embed = MontadorEmbedChamado.AtualizarStatus(
                componente.Message.Embeds.First(),
                chamado,
                componente.User.Username);
            mensagem.Components = MontadorEmbedChamado.CriarComponentes(chamado.Id, encerrado: true);
        });

        await componente.FollowupAsync("Chamado encerrado.", ephemeral: true);
    }

    private async Task ResponderErroAsync(SocketInteraction interacao)
    {
        const string mensagemErro = "Ocorreu um erro ao processar a interação. Tente novamente.";

        try
        {
            if (interacao.HasResponded)
            {
                await interacao.FollowupAsync(mensagemErro, ephemeral: true);
            }
            else
            {
                await interacao.RespondAsync(mensagemErro, ephemeral: true);
            }
        }
        catch (Exception excecao)
        {
            logger.LogWarning(excecao, "Não foi possível responder à interação após uma falha");
        }
    }

    private static bool TentarObterChamadoId(string customId, out Guid chamadoId)
    {
        chamadoId = Guid.Empty;
        var partes = customId.Split(':', StringSplitOptions.RemoveEmptyEntries);
        return partes.Length == 3 && Guid.TryParse(partes[2], out chamadoId);
    }

    private static IReadOnlyCollection<string> ObterSetoresDisponiveis() =>
        ["tecnologia", "engenharia", "operacoes"];

    private static string ObterNomeSetor(string setor) => setor switch
    {
        "tecnologia" => "Tecnologia",
        "engenharia" => "Engenharia",
        "operacoes" => "Operações",
        _ => setor
    };

    private sealed class RascunhoChamado(string setor)
    {
        public string Setor { get; } = setor;
        public string? Titulo { get; set; }
        public string? Descricao { get; set; }
        public PrioridadeChamado? Prioridade { get; set; }
    }
}
