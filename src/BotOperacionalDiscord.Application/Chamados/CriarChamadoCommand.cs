using BotOperacionalDiscord.Domain.Chamados;

namespace BotOperacionalDiscord.Application.Chamados;

public sealed record CriarChamadoCommand(
    ulong SolicitanteId,
    string SolicitanteNome,
    string Setor,
    string Titulo,
    string Descricao,
    PrioridadeChamado Prioridade);
