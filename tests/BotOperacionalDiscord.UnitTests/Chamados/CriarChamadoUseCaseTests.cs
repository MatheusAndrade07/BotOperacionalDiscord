using BotOperacionalDiscord.Application.Abstracoes;
using BotOperacionalDiscord.Application.Chamados;
using BotOperacionalDiscord.Domain.Chamados;

namespace BotOperacionalDiscord.UnitTests.Chamados;

public sealed class CriarChamadoUseCaseTests
{
    [Fact]
    public async Task ExecutarSalvaChamadoComDataDoRelogio()
    {
        var criadoEm = new DateTimeOffset(2026, 12, 11, 14, 0, 0, TimeSpan.Zero);
        var repositorio = new RepositorioChamadosFalso();
        var useCase = new CriarChamadoUseCase(repositorio, new RelogioUtcFalso(criadoEm));
        var comando = new CriarChamadoCommand(
            17,
            "Solicitante",
            "engenharia",
            "Falha na lista",
            "Não foi possível abrir o arquivo.",
            PrioridadeChamado.Alta);

        var chamado = await useCase.ExecutarAsync(comando);

        Assert.Same(chamado, repositorio.ChamadoAdicionado);
        Assert.Equal(criadoEm, chamado.CriadoEmUtc);
    }

    private sealed class RepositorioChamadosFalso : IRepositorioChamados
    {
        public Chamado? ChamadoAdicionado { get; private set; }

        public Task AdicionarAsync(Chamado chamado, CancellationToken cancellationToken)
        {
            ChamadoAdicionado = chamado;
            return Task.CompletedTask;
        }

        public Task<Chamado?> BuscarPorIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult<Chamado?>(null);

        public Task AtualizarAsync(Chamado chamado, CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }

    private sealed class RelogioUtcFalso(DateTimeOffset agora) : IRelogioUtc
    {
        public DateTimeOffset Agora { get; } = agora;
    }
}
