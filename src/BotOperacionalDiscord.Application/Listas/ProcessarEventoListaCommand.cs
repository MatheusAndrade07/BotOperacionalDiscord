namespace BotOperacionalDiscord.Application.Listas;

public sealed record ProcessarEventoListaCommand(
    string SiglaTorre,
    string ResponsavelNome,
    string NomeComputador,
    TipoEventoLista TipoEvento,
    DateTimeOffset RecebidoEmUtc);
