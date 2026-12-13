namespace BotOperacionalDiscord.Domain.Listas;

public sealed class SessaoUsoLista
{
    private SessaoUsoLista()
    {
    }

    public Guid Id { get; private set; }
    public string SiglaTorre { get; private set; } = string.Empty;
    public string ResponsavelNome { get; private set; } = string.Empty;
    public string NomeComputador { get; private set; } = string.Empty;
    public DateTimeOffset IniciadaEmUtc { get; private set; }
    public DateTimeOffset? LiberadaEmUtc { get; private set; }
    public bool EstaAtiva => !LiberadaEmUtc.HasValue;

    public static SessaoUsoLista Abrir(
        string siglaTorre,
        string responsavelNome,
        string nomeComputador,
        DateTimeOffset iniciadaEmUtc)
    {
        return new SessaoUsoLista
        {
            Id = Guid.NewGuid(),
            SiglaTorre = ValidarTexto(siglaTorre, nameof(siglaTorre)).ToUpperInvariant(),
            ResponsavelNome = ValidarTexto(responsavelNome, nameof(responsavelNome)),
            NomeComputador = ValidarTexto(nomeComputador, nameof(nomeComputador)),
            IniciadaEmUtc = iniciadaEmUtc.ToUniversalTime()
        };
    }

    public ResultadoLiberacaoLista Liberar(
        string responsavelNome,
        string nomeComputador,
        DateTimeOffset liberadaEmUtc)
    {
        if (!EstaAtiva)
        {
            return ResultadoLiberacaoLista.SemUsoAtivo;
        }

        if (string.IsNullOrWhiteSpace(responsavelNome) ||
            !string.Equals(ResponsavelNome, responsavelNome.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return ResultadoLiberacaoLista.ResponsavelDivergente;
        }

        if (string.IsNullOrWhiteSpace(nomeComputador) ||
            !string.Equals(NomeComputador, nomeComputador.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return ResultadoLiberacaoLista.ComputadorDivergente;
        }

        LiberadaEmUtc = liberadaEmUtc.ToUniversalTime();
        return ResultadoLiberacaoLista.Liberada;
    }

    private static string ValidarTexto(string valor, string nomeParametro)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException("O valor é obrigatório.", nomeParametro);
        }

        return valor.Trim();
    }
}
