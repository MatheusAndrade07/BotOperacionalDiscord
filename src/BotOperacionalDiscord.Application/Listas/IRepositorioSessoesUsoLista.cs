using BotOperacionalDiscord.Domain.Listas;

namespace BotOperacionalDiscord.Application.Listas;

public interface IRepositorioSessoesUsoLista
{
    Task<SessaoUsoLista?> BuscarUsoAtivoPorSiglaAsync(string siglaTorre, CancellationToken cancellationToken);
    Task<SessaoUsoLista?> BuscarUltimaPorSiglaAsync(string siglaTorre, CancellationToken cancellationToken);
    Task AdicionarAsync(SessaoUsoLista sessao, CancellationToken cancellationToken);
    Task AtualizarAsync(SessaoUsoLista sessao, CancellationToken cancellationToken);
}
