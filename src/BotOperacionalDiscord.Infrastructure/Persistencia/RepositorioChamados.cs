using BotOperacionalDiscord.Application.Chamados;
using BotOperacionalDiscord.Domain.Chamados;
using Microsoft.EntityFrameworkCore;

namespace BotOperacionalDiscord.Infrastructure.Persistencia;

public sealed class RepositorioChamados(BotOperacionalDbContext contexto) : IRepositorioChamados
{
    public async Task AdicionarAsync(Chamado chamado, CancellationToken cancellationToken)
    {
        await contexto.Chamados.AddAsync(chamado, cancellationToken);
        await contexto.SaveChangesAsync(cancellationToken);
    }

    public Task<Chamado?> BuscarPorIdAsync(Guid id, CancellationToken cancellationToken) =>
        contexto.Chamados.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

    public async Task AtualizarAsync(Chamado chamado, CancellationToken cancellationToken)
    {
        contexto.Chamados.Update(chamado);
        await contexto.SaveChangesAsync(cancellationToken);
    }
}
