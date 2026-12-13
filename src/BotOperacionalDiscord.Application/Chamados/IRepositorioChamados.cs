using BotOperacionalDiscord.Domain.Chamados;

namespace BotOperacionalDiscord.Application.Chamados;

public interface IRepositorioChamados
{
    Task AdicionarAsync(Chamado chamado, CancellationToken cancellationToken);
    Task<Chamado?> BuscarPorIdAsync(Guid id, CancellationToken cancellationToken);
    Task AtualizarAsync(Chamado chamado, CancellationToken cancellationToken);
}
