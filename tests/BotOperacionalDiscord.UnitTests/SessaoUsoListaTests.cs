using BotOperacionalDiscord.Domain.Listas;

namespace BotOperacionalDiscord.UnitTests.Listas;

public sealed class SessaoUsoListaTests
{
    [Fact]
    public void AbrirNormalizaSiglaDaTorre()
    {
        var sessao = SessaoUsoLista.Abrir(
            " t01 ",
            "Operador A",
            "PC-01",
            new DateTimeOffset(2026, 12, 11, 14, 0, 0, TimeSpan.Zero));

        Assert.Equal("T01", sessao.SiglaTorre);
        Assert.True(sessao.EstaAtiva);
    }

    [Fact]
    public void SomenteResponsavelOriginalPodeLiberar()
    {
        var sessao = CriarSessao();

        var resultado = sessao.Liberar(
            "Outra pessoa",
            "PC-02",
            new DateTimeOffset(2026, 12, 11, 15, 0, 0, TimeSpan.Zero));

        Assert.Equal(ResultadoLiberacaoLista.ResponsavelDivergente, resultado);
        Assert.True(sessao.EstaAtiva);
        Assert.Null(sessao.LiberadaEmUtc);
    }

    [Fact]
    public void ResponsavelOriginalPodeLiberarSemDiferenciarMaiusculas()
    {
        var sessao = CriarSessao();
        var liberadaEm = new DateTimeOffset(2026, 12, 11, 15, 0, 0, TimeSpan.Zero);

        var resultado = sessao.Liberar("operador a", "pc-01", liberadaEm);

        Assert.Equal(ResultadoLiberacaoLista.Liberada, resultado);
        Assert.False(sessao.EstaAtiva);
        Assert.Equal(liberadaEm, sessao.LiberadaEmUtc);
    }

    [Fact]
    public void SessaoLiberadaNaoPodeSerLiberadaNovamente()
    {
        var sessao = CriarSessao();
        sessao.Liberar("Operador A", "PC-01", new DateTimeOffset(2026, 12, 11, 15, 0, 0, TimeSpan.Zero));

        var resultado = sessao.Liberar(
            "Operador A",
            "PC-01",
            new DateTimeOffset(2026, 12, 11, 15, 1, 0, TimeSpan.Zero));

        Assert.Equal(ResultadoLiberacaoLista.SemUsoAtivo, resultado);
    }

    [Fact]
    public void ComputadorDiferenteNaoPodeLiberarSessao()
    {
        var sessao = CriarSessao();

        var resultado = sessao.Liberar(
            "Operador A",
            "PC-02",
            new DateTimeOffset(2026, 12, 11, 15, 0, 0, TimeSpan.Zero));

        Assert.Equal(ResultadoLiberacaoLista.ComputadorDivergente, resultado);
        Assert.True(sessao.EstaAtiva);
    }

    private static SessaoUsoLista CriarSessao() =>
        SessaoUsoLista.Abrir(
            "T01",
            "Operador A",
            "PC-01",
            new DateTimeOffset(2026, 12, 11, 14, 0, 0, TimeSpan.Zero));
}
