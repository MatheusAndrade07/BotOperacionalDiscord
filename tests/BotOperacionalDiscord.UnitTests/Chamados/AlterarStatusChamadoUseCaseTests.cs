using BotOperacionalDiscord.Application.Abstracoes;
using BotOperacionalDiscord.Application.Chamados;
using BotOperacionalDiscord.Domain.Chamados;

namespace BotOperacionalDiscord.UnitTests.Chamados;

public sealed class AlterarStatusChamadoUseCaseTests
{
    [Fact]
    public async Task ExecutarAtualizaStatusDoChamadoEncontrado()
    {
        var chamado = Chamado.Criar(
            17,
            "Solicitante",
            "engenharia",
            "Falha na lista",
            "Não foi possível abrir o arquivo.",
            PrioridadeChamado.Media,
            DateTimeOffset.Parse("2026-12-11T14:00:00Z"));
        var repositorio = new RepositorioChamadosFalso(chamado);
        var useCase = new AlterarStatusChamadoUseCase(
            repositorio,
            new RelogioUtcFalso(DateTimeOffset.Parse("2026-12-11T15:00:00Z")));

        var atualizado = await useCase.ExecutarAsync(new AlterarStatusChamadoCommand(
            chamado.Id,
            StatusChamado.EmAndamento,
            42,
            "Atendente"));

        Assert.Same(chamado, atualizado);
        Assert.Same(chamado, repositorio.ChamadoAtualizado);
        Assert.Equal(StatusChamado.EmAndamento, chamado.Status);
    }

    [Fact]
    public async Task ExecutarInformaQuandoChamadoNaoExiste()
    {
        var useCase = new AlterarStatusChamadoUseCase(
            new RepositorioChamadosFalso(null),
            new RelogioUtcFalso(DateTimeOffset.UtcNow));

        await Assert.ThrowsAsync<KeyNotFoundException>(() => useCase.ExecutarAsync(
            new AlterarStatusChamadoCommand(Guid.NewGuid(), StatusChamado.EmAnalise, 42, "Atendente")));
    }

    private sealed class RepositorioChamadosFalso(Chamado? chamado) : IRepositorioChamados
    {
        public Chamado? ChamadoAtualizado { get; private set; }

        public Task AdicionarAsync(Chamado item, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task<Chamado?> BuscarPorIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(chamado?.Id == id ? chamado : null);

        public Task AtualizarAsync(Chamado item, CancellationToken cancellationToken)
        {
            ChamadoAtualizado = item;
            return Task.CompletedTask;
        }
    }

    private sealed class RelogioUtcFalso(DateTimeOffset agora) : IRelogioUtc
    {
        public DateTimeOffset Agora { get; } = agora;
    }
}
