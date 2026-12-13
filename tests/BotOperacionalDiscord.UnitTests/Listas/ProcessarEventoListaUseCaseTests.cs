using BotOperacionalDiscord.Application.Abstracoes;
using BotOperacionalDiscord.Application.Listas;
using BotOperacionalDiscord.Domain.Listas;

namespace BotOperacionalDiscord.UnitTests.Listas;

public sealed class ProcessarEventoListaUseCaseTests
{
    [Fact]
    public async Task AberturaCriaSessaoNormalizadaQuandoNaoHaUsoAtivo()
    {
        var repositorio = new RepositorioSessoesUsoListaFalso();
        var useCase = CriarUseCase(repositorio);

        var resultado = await useCase.ExecutarAsync(CriarComando(" t01 ", TipoEventoLista.Abertura));

        Assert.Equal(ResultadoProcessamentoLista.SessaoIniciada, resultado);
        Assert.Equal("T01", repositorio.SessaoAdicionada?.SiglaTorre);
    }

    [Fact]
    public async Task AberturaPorOutroResponsavelRetornaConflito()
    {
        var repositorio = new RepositorioSessoesUsoListaFalso(CriarSessao());
        var useCase = CriarUseCase(repositorio);

        var resultado = await useCase.ExecutarAsync(CriarComando("T01", TipoEventoLista.Abertura, "Outra pessoa", "PC-02"));

        Assert.Equal(ResultadoProcessamentoLista.ConflitoDeUso, resultado);
        Assert.Null(repositorio.SessaoAdicionada);
    }

    [Fact]
    public async Task AberturaRepetidaPeloMesmoResponsavelNaoCriaOutraSessao()
    {
        var repositorio = new RepositorioSessoesUsoListaFalso(CriarSessao());
        var useCase = CriarUseCase(repositorio);

        var resultado = await useCase.ExecutarAsync(CriarComando("T01", TipoEventoLista.Abertura));

        Assert.Equal(ResultadoProcessamentoLista.AberturaDuplicadaPeloResponsavel, resultado);
        Assert.Null(repositorio.SessaoAdicionada);
    }

    [Fact]
    public async Task LiberacaoPeloResponsavelOriginalAtualizaSessao()
    {
        var repositorio = new RepositorioSessoesUsoListaFalso(CriarSessao());
        var useCase = CriarUseCase(repositorio);

        var resultado = await useCase.ExecutarAsync(CriarComando("T01", TipoEventoLista.Liberacao));

        Assert.Equal(ResultadoProcessamentoLista.SessaoLiberada, resultado);
        Assert.Same(repositorio.SessaoAtiva, repositorio.SessaoAtualizada);
    }

    [Fact]
    public async Task LiberacaoPorResponsavelDiferenteMantemSessaoAtiva()
    {
        var repositorio = new RepositorioSessoesUsoListaFalso(CriarSessao());
        var useCase = CriarUseCase(repositorio);

        var resultado = await useCase.ExecutarAsync(CriarComando("T01", TipoEventoLista.Liberacao, "Outra pessoa", "PC-02"));

        Assert.Equal(ResultadoProcessamentoLista.LiberacaoNegada, resultado);
        Assert.True(repositorio.SessaoAtiva?.EstaAtiva);
        Assert.Null(repositorio.SessaoAtualizada);
    }

    [Theory]
    [InlineData("XXXXX")]
    [InlineData("Várias")]
    [InlineData("  ")]
    public async Task SiglaInvalidaIgnoraEvento(string sigla)
    {
        var repositorio = new RepositorioSessoesUsoListaFalso();
        var useCase = CriarUseCase(repositorio);

        var resultado = await useCase.ExecutarAsync(CriarComando(sigla, TipoEventoLista.Abertura));

        Assert.Equal(ResultadoProcessamentoLista.SiglaIgnorada, resultado);
        Assert.Null(repositorio.SessaoAdicionada);
    }

    private static ProcessarEventoListaUseCase CriarUseCase(RepositorioSessoesUsoListaFalso repositorio) =>
        new(repositorio, new RelogioUtcFalso(DateTimeOffset.Parse("2026-12-11T14:00:00Z")));

    private static ProcessarEventoListaCommand CriarComando(
        string sigla,
        TipoEventoLista tipoEvento,
        string responsavel = "Operador A",
        string computador = "PC-01") =>
        new(
            sigla,
            responsavel,
            computador,
            tipoEvento,
            DateTimeOffset.Parse("2026-12-11T14:00:00Z"));

    private static SessaoUsoLista CriarSessao() =>
        SessaoUsoLista.Abrir(
            "T01",
            "Operador A",
            "PC-01",
            DateTimeOffset.Parse("2026-12-11T13:00:00Z"));

    private sealed class RepositorioSessoesUsoListaFalso(SessaoUsoLista? sessaoAtiva = null)
        : IRepositorioSessoesUsoLista
    {
        public SessaoUsoLista? SessaoAtiva { get; } = sessaoAtiva;
        public SessaoUsoLista? SessaoAdicionada { get; private set; }
        public SessaoUsoLista? SessaoAtualizada { get; private set; }

        public Task<SessaoUsoLista?> BuscarUsoAtivoPorSiglaAsync(
            string siglaTorre,
            CancellationToken cancellationToken) =>
            Task.FromResult(SessaoAtiva?.SiglaTorre == siglaTorre && SessaoAtiva.EstaAtiva
                ? SessaoAtiva
                : null);

        public Task<SessaoUsoLista?> BuscarUltimaPorSiglaAsync(
            string siglaTorre,
            CancellationToken cancellationToken) =>
            Task.FromResult(SessaoAtiva?.SiglaTorre == siglaTorre ? SessaoAtiva : null);

        public Task AdicionarAsync(SessaoUsoLista sessao, CancellationToken cancellationToken)
        {
            SessaoAdicionada = sessao;
            return Task.CompletedTask;
        }

        public Task AtualizarAsync(SessaoUsoLista sessao, CancellationToken cancellationToken)
        {
            SessaoAtualizada = sessao;
            return Task.CompletedTask;
        }
    }

    private sealed class RelogioUtcFalso(DateTimeOffset agora) : IRelogioUtc
    {
        public DateTimeOffset Agora { get; } = agora;
    }
}
