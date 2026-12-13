using BotOperacionalDiscord.Domain.Chamados;

namespace BotOperacionalDiscord.UnitTests.Chamados;

public sealed class ChamadoTests
{
    [Fact]
    public void CriarInicializaChamadoRecebido()
    {
        var criadoEm = new DateTimeOffset(2026, 12, 11, 14, 0, 0, TimeSpan.Zero);

        var chamado = Chamado.Criar(
            15,
            "Solicitante A",
            "engenharia",
            "Falha na lista",
            "O arquivo não abre.",
            PrioridadeChamado.Alta,
            criadoEm);

        Assert.NotEqual(Guid.Empty, chamado.Id);
        Assert.Equal(StatusChamado.Recebido, chamado.Status);
        Assert.Equal(criadoEm, chamado.CriadoEmUtc);
        Assert.Null(chamado.EncerradoEmUtc);
    }

    [Fact]
    public void AlterarStatusConcluidoRegistraResponsavelEEncerramento()
    {
        var chamado = CriarChamado();
        var atualizadoEm = new DateTimeOffset(2026, 12, 11, 15, 30, 0, TimeSpan.Zero);

        chamado.AlterarStatus(StatusChamado.Concluido, 42, "Atendente", atualizadoEm);

        Assert.Equal(StatusChamado.Concluido, chamado.Status);
        Assert.Equal((ulong)42, chamado.ResponsavelId);
        Assert.Equal("Atendente", chamado.ResponsavelNome);
        Assert.Equal(atualizadoEm, chamado.EncerradoEmUtc);
    }

    [Fact]
    public void ChamadoEncerradoNaoAceitaNovaAtualizacao()
    {
        var chamado = CriarChamado();
        var data = new DateTimeOffset(2026, 12, 11, 15, 30, 0, TimeSpan.Zero);
        chamado.AlterarStatus(StatusChamado.Cancelado, 42, "Atendente", data);

        Assert.Throws<InvalidOperationException>(() =>
            chamado.AlterarStatus(StatusChamado.EmAndamento, 43, "Outra pessoa", data.AddMinutes(1)));
    }

    [Fact]
    public void StatusPodeVoltarParaRecebidoEnquantoChamadoSegueAberto()
    {
        var chamado = CriarChamado();
        var atualizadoEm = new DateTimeOffset(2026, 12, 11, 15, 30, 0, TimeSpan.Zero);

        chamado.AlterarStatus(StatusChamado.Recebido, 42, "Atendente", atualizadoEm);

        Assert.Equal(StatusChamado.Recebido, chamado.Status);
        Assert.Null(chamado.EncerradoEmUtc);
    }

    [Fact]
    public void CriarRejeitaIdentidadeDiscordInvalida()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Chamado.Criar(
                0,
                "Solicitante A",
                "engenharia",
                "Falha",
                "Descrição",
                PrioridadeChamado.Media,
                DateTimeOffset.UtcNow));
    }

    [Fact]
    public void CriarRejeitaTituloEmBranco()
    {
        Assert.Throws<ArgumentException>(() =>
            Chamado.Criar(
                15,
                "Solicitante A",
                "engenharia",
                " ",
                "Descrição",
                PrioridadeChamado.Media,
                DateTimeOffset.UtcNow));
    }

    [Fact]
    public void CriarRejeitaPrioridadeInvalida()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Chamado.Criar(
                15,
                "Solicitante A",
                "engenharia",
                "Falha",
                "Descrição",
                (PrioridadeChamado)99,
                DateTimeOffset.UtcNow));
    }

    private static Chamado CriarChamado() =>
        Chamado.Criar(
            15,
            "Solicitante A",
            "engenharia",
            "Falha na lista",
            "O arquivo não abre.",
            PrioridadeChamado.Media,
            new DateTimeOffset(2026, 12, 11, 14, 0, 0, TimeSpan.Zero));
}
