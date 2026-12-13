using BotOperacionalDiscord.Domain.Chamados;

namespace BotOperacionalDiscord.Application.Chamados;

public sealed record AlterarStatusChamadoCommand(
    Guid ChamadoId,
    StatusChamado NovoStatus,
    ulong ResponsavelId,
    string ResponsavelNome);
