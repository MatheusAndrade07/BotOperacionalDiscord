using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BotOperacionalDiscord.Infrastructure.Persistencia;

public sealed class FabricaBotOperacionalDbContext : IDesignTimeDbContextFactory<BotOperacionalDbContext>
{
    public BotOperacionalDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__BotDatabase")
            ?? "Server=localhost;Database=BotOperacionalDiscord;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<BotOperacionalDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new BotOperacionalDbContext(options);
    }
}
