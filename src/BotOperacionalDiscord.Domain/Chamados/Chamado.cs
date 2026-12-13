namespace BotOperacionalDiscord.Domain.Chamados;

public sealed class Chamado
{
    private Chamado()
    {
    }

    public Guid Id { get; private set; }
    public ulong SolicitanteId { get; private set; }
    public string SolicitanteNome { get; private set; } = string.Empty;
    public string Setor { get; private set; } = string.Empty;
    public string Titulo { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public PrioridadeChamado Prioridade { get; private set; }
    public StatusChamado Status { get; private set; }
    public ulong? ResponsavelId { get; private set; }
    public string? ResponsavelNome { get; private set; }
    public DateTimeOffset CriadoEmUtc { get; private set; }
    public DateTimeOffset AtualizadoEmUtc { get; private set; }
    public DateTimeOffset? EncerradoEmUtc { get; private set; }

    public static Chamado Criar(
        ulong solicitanteId,
        string solicitanteNome,
        string setor,
        string titulo,
        string descricao,
        PrioridadeChamado prioridade,
        DateTimeOffset criadoEmUtc)
    {
        if (solicitanteId == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(solicitanteId));
        }

        if (!Enum.IsDefined(prioridade))
        {
            throw new ArgumentOutOfRangeException(nameof(prioridade));
        }

        return new Chamado
        {
            Id = Guid.NewGuid(),
            SolicitanteId = solicitanteId,
            SolicitanteNome = ValidarTexto(solicitanteNome, nameof(solicitanteNome)),
            Setor = ValidarTexto(setor, nameof(setor)),
            Titulo = ValidarTexto(titulo, nameof(titulo)),
            Descricao = ValidarTexto(descricao, nameof(descricao)),
            Prioridade = prioridade,
            Status = StatusChamado.Recebido,
            CriadoEmUtc = criadoEmUtc.ToUniversalTime(),
            AtualizadoEmUtc = criadoEmUtc.ToUniversalTime()
        };
    }

    public void AlterarStatus(
        StatusChamado novoStatus,
        ulong responsavelId,
        string responsavelNome,
        DateTimeOffset atualizadoEmUtc)
    {
        if (EncerradoEmUtc.HasValue)
        {
            throw new InvalidOperationException("O chamado já foi encerrado.");
        }

        if (responsavelId == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(responsavelId));
        }

        if (!Enum.IsDefined(novoStatus))
        {
            throw new ArgumentOutOfRangeException(nameof(novoStatus));
        }

        Status = novoStatus;
        ResponsavelId = responsavelId;
        ResponsavelNome = ValidarTexto(responsavelNome, nameof(responsavelNome));
        AtualizadoEmUtc = atualizadoEmUtc.ToUniversalTime();
        EncerradoEmUtc = novoStatus is StatusChamado.Concluido or StatusChamado.Cancelado
            ? atualizadoEmUtc.ToUniversalTime()
            : null;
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
