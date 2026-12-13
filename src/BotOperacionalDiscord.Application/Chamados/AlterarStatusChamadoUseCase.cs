using BotOperacionalDiscord.Application.Abstracoes;
using BotOperacionalDiscord.Domain.Chamados;

namespace BotOperacionalDiscord.Application.Chamados;

public sealed class AlterarStatusChamadoUseCase(
    IRepositorioChamados repositorio,
    IRelogioUtc relogio)
{
    public async Task<Chamado> ExecutarAsync(
        AlterarStatusChamadoCommand comando,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(comando);

        var chamado = await repositorio.BuscarPorIdAsync(comando.ChamadoId, cancellationToken)
            ?? throw new KeyNotFoundException("O chamado não foi encontrado.");

        chamado.AlterarStatus(
            comando.NovoStatus,
            comando.ResponsavelId,
            comando.ResponsavelNome,
            relogio.Agora);

        await repositorio.AtualizarAsync(chamado, cancellationToken);
        return chamado;
    }
}
