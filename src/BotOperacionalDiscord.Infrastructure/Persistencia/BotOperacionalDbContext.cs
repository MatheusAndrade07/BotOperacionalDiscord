using BotOperacionalDiscord.Domain.Chamados;
using BotOperacionalDiscord.Domain.Listas;
using Microsoft.EntityFrameworkCore;

namespace BotOperacionalDiscord.Infrastructure.Persistencia;

public sealed class BotOperacionalDbContext(DbContextOptions<BotOperacionalDbContext> options)
    : DbContext(options)
{
    public DbSet<Chamado> Chamados => Set<Chamado>();
    public DbSet<SessaoUsoLista> SessoesUsoLista => Set<SessaoUsoLista>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigurarChamado(modelBuilder);
        ConfigurarSessaoUsoLista(modelBuilder);
    }

    private static void ConfigurarChamado(ModelBuilder modelBuilder)
    {
        var chamado = modelBuilder.Entity<Chamado>();

        chamado.HasKey(item => item.Id);
        chamado.Property(item => item.SolicitanteNome).HasMaxLength(128).IsRequired();
        chamado.Property(item => item.Setor).HasMaxLength(64).IsRequired();
        chamado.Property(item => item.Titulo).HasMaxLength(120).IsRequired();
        chamado.Property(item => item.Descricao).HasMaxLength(4000).IsRequired();
        chamado.Property(item => item.Prioridade).HasConversion<int>();
        chamado.Property(item => item.Status).HasConversion<int>();
        chamado.Property(item => item.SolicitanteId).HasConversion<decimal>().HasPrecision(20, 0);
        chamado.Property(item => item.ResponsavelId).HasConversion<decimal?>().HasPrecision(20, 0);
        chamado.Property(item => item.ResponsavelNome).HasMaxLength(128);
    }

    private static void ConfigurarSessaoUsoLista(ModelBuilder modelBuilder)
    {
        var sessao = modelBuilder.Entity<SessaoUsoLista>();

        sessao.HasKey(item => item.Id);
        sessao.Property(item => item.SiglaTorre).HasMaxLength(64).IsRequired();
        sessao.Property(item => item.ResponsavelNome).HasMaxLength(128).IsRequired();
        sessao.Property(item => item.NomeComputador).HasMaxLength(128).IsRequired();
        sessao.Ignore(item => item.EstaAtiva);
        sessao.HasIndex(item => item.SiglaTorre)
            .IsUnique()
            .HasFilter("[LiberadaEmUtc] IS NULL");
    }
}
