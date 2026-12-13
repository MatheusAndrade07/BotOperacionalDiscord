using BotOperacionalDiscord.Domain.Chamados;
using BotOperacionalDiscord.Domain.Listas;
using BotOperacionalDiscord.Infrastructure.Persistencia;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace BotOperacionalDiscord.IntegrationTests.Persistencia;

public sealed class BotOperacionalDbContextTests
{
    [Fact]
    public void IdentificadoresDiscordUsamColunasDecimalComVinteDigitos()
    {
        using var contexto = CriarContexto();
        var chamado = contexto.Model.FindEntityType(typeof(Chamado));
        var solicitanteId = chamado?.FindProperty(nameof(Chamado.SolicitanteId));
        var responsavelId = chamado?.FindProperty(nameof(Chamado.ResponsavelId));

        Assert.Equal("decimal(20,0)", solicitanteId?.GetColumnType());
        Assert.Equal("decimal(20,0)", responsavelId?.GetColumnType());
    }

    [Fact]
    public void BancoImpedeMaisDeUmaSessaoAtivaPorTorre()
    {
        using var contexto = CriarContexto();
        var tipoSessao = contexto.Model.FindEntityType(typeof(SessaoUsoLista));
        var indiceAtivo = tipoSessao?.GetIndexes()
            .SingleOrDefault(indice => indice.Properties.Any(
                propriedade => propriedade.Name == nameof(SessaoUsoLista.SiglaTorre)));

        Assert.NotNull(indiceAtivo);
        Assert.True(indiceAtivo.IsUnique);
        Assert.Equal("[LiberadaEmUtc] IS NULL", indiceAtivo.GetFilter());
    }

    [Fact]
    public void ModeloTemMigracaoInicial()
    {
        using var contexto = CriarContexto();

        Assert.Contains(
            contexto.Database.GetMigrations(),
            migration => migration.EndsWith("_CriarEstruturaInicial", StringComparison.Ordinal));
    }

    [Fact]
    public async Task MigracoesPersistemChamadoEImpedemDuasSessoesAtivasNaMesmaTorre()
    {
        var cadeiaBase = Environment.GetEnvironmentVariable("ConnectionStrings__BotDatabase");
        if (string.IsNullOrWhiteSpace(cadeiaBase))
        {
            return;
        }

        var cadeia = new SqlConnectionStringBuilder(cadeiaBase)
        {
            InitialCatalog = $"BotOperacionalDiscord_{Guid.NewGuid():N}"
        };
        var opcoes = new DbContextOptionsBuilder<BotOperacionalDbContext>()
            .UseSqlServer(cadeia.ConnectionString)
            .Options;

        await using var contexto = new BotOperacionalDbContext(opcoes);
        try
        {
            await contexto.Database.MigrateAsync();
            var repositorio = new RepositorioChamados(contexto);
            var chamado = Chamado.Criar(
                18446744073709551614,
                "Solicitante",
                "tecnologia",
                "Teste de persistência",
                "Validação de gravação no SQL Server.",
                PrioridadeChamado.Alta,
                DateTimeOffset.UtcNow);

            await repositorio.AdicionarAsync(chamado, CancellationToken.None);
            var carregado = await repositorio.BuscarPorIdAsync(chamado.Id, CancellationToken.None);

            Assert.NotNull(carregado);
            Assert.Equal(chamado.SolicitanteId, carregado.SolicitanteId);
            Assert.Equal(chamado.Titulo, carregado.Titulo);

            var repositorioSessoes = new RepositorioSessoesUsoLista(contexto);
            var sessao = SessaoUsoLista.Abrir("T01", "Pessoa A", "PC-01", DateTimeOffset.UtcNow);
            await repositorioSessoes.AdicionarAsync(sessao, CancellationToken.None);
            Assert.NotNull(await repositorioSessoes.BuscarUsoAtivoPorSiglaAsync("T01", CancellationToken.None));
            Assert.NotNull(await repositorioSessoes.BuscarUltimaPorSiglaAsync("T01", CancellationToken.None));

            await Assert.ThrowsAsync<DbUpdateException>(() => repositorioSessoes.AdicionarAsync(
                SessaoUsoLista.Abrir("T01", "Pessoa B", "PC-02", DateTimeOffset.UtcNow),
                CancellationToken.None));

            contexto.ChangeTracker.Clear();
            var sessaoAtiva = await repositorioSessoes.BuscarUsoAtivoPorSiglaAsync("T01", CancellationToken.None);
            Assert.NotNull(sessaoAtiva);
            sessaoAtiva.Liberar("Pessoa A", "PC-01", DateTimeOffset.UtcNow.AddMinutes(1));
            await repositorioSessoes.AtualizarAsync(sessaoAtiva, CancellationToken.None);

            Assert.Null(await repositorioSessoes.BuscarUsoAtivoPorSiglaAsync("T01", CancellationToken.None));
            Assert.NotNull(await repositorioSessoes.BuscarUltimaPorSiglaAsync("T01", CancellationToken.None));
        }
        finally
        {
            await contexto.Database.EnsureDeletedAsync();
        }
    }

    private static BotOperacionalDbContext CriarContexto()
    {
        var opcoes = new DbContextOptionsBuilder<BotOperacionalDbContext>()
            .UseSqlServer("Server=localhost;Database=BotOperacionalDiscordTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new BotOperacionalDbContext(opcoes);
    }
}
