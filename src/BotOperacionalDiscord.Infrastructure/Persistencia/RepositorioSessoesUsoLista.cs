using BotOperacionalDiscord.Application.Listas;
using BotOperacionalDiscord.Domain.Listas;
using Microsoft.EntityFrameworkCore;

namespace BotOperacionalDiscord.Infrastructure.Persistencia;

public sealed class RepositorioSessoesUsoLista(BotOperacionalDbContext contexto)
    : IRepositorioSessoesUsoLista
{
    public Task<SessaoUsoLista?> BuscarUsoAtivoPorSiglaAsync(
        string siglaTorre,
        CancellationToken cancellationToken) =>
        contexto.SessoesUsoLista.SingleOrDefaultAsync(
            item => item.SiglaTorre == siglaTorre && item.LiberadaEmUtc == null,
            cancellationToken);

    public Task<SessaoUsoLista?> BuscarUltimaPorSiglaAsync(
        string siglaTorre,
        CancellationToken cancellationToken) =>
        contexto.SessoesUsoLista
            .Where(item => item.SiglaTorre == siglaTorre)
            .OrderByDescending(item => item.IniciadaEmUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AdicionarAsync(SessaoUsoLista sessao, CancellationToken cancellationToken)
    {
        await contexto.SessoesUsoLista.AddAsync(sessao, cancellationToken);
        await contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(SessaoUsoLista sessao, CancellationToken cancellationToken)
    {
        contexto.SessoesUsoLista.Update(sessao);
        await contexto.SaveChangesAsync(cancellationToken);
    }
}
