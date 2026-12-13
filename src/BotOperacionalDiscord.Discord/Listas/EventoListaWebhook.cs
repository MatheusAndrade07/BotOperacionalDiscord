using BotOperacionalDiscord.Application.Listas;

namespace BotOperacionalDiscord.Discord.Listas;

public sealed record EventoListaWebhook(
    string SiglaTorre,
    string? ResponsavelNome,
    string? NomeComputador,
    TipoEventoLista TipoEvento,
    DateTimeOffset RecebidoEmUtc);
