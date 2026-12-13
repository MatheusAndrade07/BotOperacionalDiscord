using BotOperacionalDiscord.Application.Listas;
using BotOperacionalDiscord.Discord.Listas;
using Discord;

namespace BotOperacionalDiscord.UnitTests.Listas;

public sealed class LeitorEventoListaWebhookTests
{
    [Fact]
    public void LerExtraiCamposEClassificaAbertura()
    {
        var recebidoEm = new DateTimeOffset(2026, 12, 11, 14, 0, 0, TimeSpan.Zero);
        var embed = new EmbedBuilder()
            .WithTitle("🚨 ATENÇÃO! LISTA ABERTA")
            .AddField("🔖 Torre/Sigla", "t-01")
            .AddField("🧑‍💻 Usuário", "Operador A")
            .AddField("💻 Computador", "PC-01")
            .Build();

        var evento = LeitorEventoListaWebhook.Ler([embed], recebidoEm);

        Assert.NotNull(evento);
        Assert.Equal("t-01", evento.SiglaTorre);
        Assert.Equal("Operador A", evento.ResponsavelNome);
        Assert.Equal("PC-01", evento.NomeComputador);
        Assert.Equal(TipoEventoLista.Abertura, evento.TipoEvento);
        Assert.Equal(recebidoEm, evento.RecebidoEmUtc);
    }

    [Fact]
    public void LerClassificaLiberacaoSemDependerDeMaiusculas()
    {
        var embed = new EmbedBuilder()
            .WithTitle("Lista liberada")
            .AddField("Sigla", "T02")
            .Build();

        var evento = LeitorEventoListaWebhook.Ler([embed], DateTimeOffset.UtcNow);

        Assert.NotNull(evento);
        Assert.Equal(TipoEventoLista.Liberacao, evento.TipoEvento);
    }

    [Fact]
    public void LerEncontraSiglaRotuladaNaDescricao()
    {
        var embed = new EmbedBuilder()
            .WithTitle("Atualização")
            .WithDescription("Torre: t-03")
            .Build();

        var evento = LeitorEventoListaWebhook.Ler([embed], DateTimeOffset.UtcNow);

        Assert.NotNull(evento);
        Assert.Equal("t-03", evento.SiglaTorre);
    }

    [Fact]
    public void LerIgnoraTituloGenericoSemSigla()
    {
        var embed = new EmbedBuilder()
            .WithTitle("🚨 ATENÇÃO! LISTA ABERTA")
            .Build();

        var evento = LeitorEventoListaWebhook.Ler([embed], DateTimeOffset.UtcNow);

        Assert.Null(evento);
    }

    [Theory]
    [InlineData("XXXXX")]
    [InlineData("Várias")]
    [InlineData(" ")]
    public void NormalizarSiglaIgnoraValoresGenericos(string sigla)
    {
        Assert.Null(LeitorEventoListaWebhook.NormalizarSigla(sigla));
    }
}
