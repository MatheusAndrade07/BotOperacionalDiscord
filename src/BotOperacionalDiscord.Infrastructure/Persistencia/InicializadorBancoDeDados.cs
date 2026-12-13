using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BotOperacionalDiscord.Infrastructure.Persistencia;

public sealed class InicializadorBancoDeDados(
    IServiceScopeFactory escopos,
    ILogger<InicializadorBancoDeDados> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var escopo = escopos.CreateScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<BotOperacionalDbContext>();
        await contexto.Database.MigrateAsync(cancellationToken);
        logger.LogInformation("Banco de dados atualizado com as migrações pendentes");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
