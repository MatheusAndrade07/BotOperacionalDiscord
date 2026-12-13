using BotOperacionalDiscord.Application.Abstracoes;
using BotOperacionalDiscord.Domain.Chamados;

namespace BotOperacionalDiscord.Application.Chamados;

public sealed class CriarChamadoUseCase(
    IRepositorioChamados repositorio,
    IRelogioUtc relogio)
{
    public async Task<Chamado> ExecutarAsync(
        CriarChamadoCommand comando,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(comando);

        var chamado = Chamado.Criar(
            comando.SolicitanteId,
            comando.SolicitanteNome,
            comando.Setor,
            comando.Titulo,
            comando.Descricao,
            comando.Prioridade,
            relogio.Agora);

        await repositorio.AdicionarAsync(chamado, cancellationToken);
        return chamado;
    }
}
