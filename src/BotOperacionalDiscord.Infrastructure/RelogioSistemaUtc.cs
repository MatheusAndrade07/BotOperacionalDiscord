using BotOperacionalDiscord.Application.Abstracoes;

namespace BotOperacionalDiscord.Infrastructure;

public sealed class RelogioSistemaUtc : IRelogioUtc
{
    public DateTimeOffset Agora => DateTimeOffset.UtcNow;
}
