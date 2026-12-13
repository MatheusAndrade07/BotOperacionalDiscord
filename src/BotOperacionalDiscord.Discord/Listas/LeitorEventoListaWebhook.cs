using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using BotOperacionalDiscord.Application.Listas;
using Discord.WebSocket;
using DiscordEmbed = global::Discord.Embed;

namespace BotOperacionalDiscord.Discord.Listas;

public static partial class LeitorEventoListaWebhook
{
    private static readonly Regex SiglaNoTexto = SiglaNoTextoRegex();
    private static readonly Regex SiglaRotulada = SiglaRotuladaRegex();
    private static readonly HashSet<string> PalavrasSemSigla = new(StringComparer.Ordinal)
    {
        "ABERTA",
        "ABERTO",
        "ABERTURA",
        "ATENCAO",
        "ATUALIZACAO",
        "COMPUTADOR",
        "ENCERRAMENTO",
        "FECHAMENTO",
        "HORA",
        "HORARIO",
        "LIBERADA",
        "LIBERADO",
        "LISTA",
        "MATERIAL",
        "MATERIAIS",
        "SIGLA",
        "TORRE",
        "USO",
        "USUARIO"
    };

    public static EventoListaWebhook? Ler(SocketMessage mensagem) =>
        Ler(mensagem.Embeds, mensagem.Timestamp.ToUniversalTime());

    public static EventoListaWebhook? Ler(IReadOnlyCollection<DiscordEmbed> embeds, DateTimeOffset recebidoEmUtc)
    {
        var sigla = EncontrarCampo(embeds, "SIGLA") ??
            EncontrarSiglaEmTituloOuDescricao(embeds);

        if (sigla is null)
        {
            return null;
        }

        return new EventoListaWebhook(
            sigla,
            EncontrarCampo(embeds, "USU"),
            EncontrarCampo(embeds, "COMPUTADOR"),
            ClassificarEvento(embeds),
            recebidoEmUtc.ToUniversalTime());
    }

    public static string? NormalizarSigla(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return null;
        }

        var sigla = new string(valor
            .Trim()
            .Normalize(NormalizationForm.FormD)
            .Where(caractere => CharUnicodeInfo.GetUnicodeCategory(caractere) != UnicodeCategory.NonSpacingMark)
            .Where(char.IsLetterOrDigit)
            .ToArray())
            .Normalize(NormalizationForm.FormC)
            .ToUpperInvariant();

        return sigla.Length == 0 || sigla is "XXXXX" or "VARIAS"
            ? null
            : sigla;
    }

    private static string? EncontrarCampo(IEnumerable<DiscordEmbed> embeds, string trechoNome)
    {
        var valor = embeds
            .SelectMany(embed => embed.Fields)
            .FirstOrDefault(campo => campo.Name.Contains(trechoNome, StringComparison.OrdinalIgnoreCase))
            .Value;

        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }

    private static string? EncontrarSiglaEmTituloOuDescricao(IEnumerable<DiscordEmbed> embeds)
    {
        foreach (var embed in embeds)
        {
            var texto = $"{embed.Title} {embed.Description}";
            var siglaRotulada = SiglaRotulada.Match(texto);
            if (siglaRotulada.Success)
            {
                return siglaRotulada.Groups[1].Value;
            }

            foreach (Match correspondencia in SiglaNoTexto.Matches(texto))
            {
                var candidata = correspondencia.Value;
                var normalizada = NormalizarSigla(candidata);
                var somenteMaiusculasOuDigitos = candidata.All(caractere =>
                    !char.IsLetter(caractere) || char.IsUpper(caractere));

                if (normalizada is not null &&
                    !PalavrasSemSigla.Contains(normalizada) &&
                    somenteMaiusculasOuDigitos)
                {
                    return candidata;
                }
            }
        }

        return null;
    }

    private static TipoEventoLista ClassificarEvento(IEnumerable<DiscordEmbed> embeds)
    {
        var titulos = embeds.Select(embed => embed.Title ?? string.Empty).ToArray();
        if (titulos.Any(titulo =>
                titulo.Contains("ATENÇÃO", StringComparison.OrdinalIgnoreCase) &&
                titulo.Contains("LISTA ABERTA", StringComparison.OrdinalIgnoreCase)))
        {
            return TipoEventoLista.Abertura;
        }

        return titulos.Any(titulo => titulo.Contains("LIBERADA", StringComparison.OrdinalIgnoreCase))
            ? TipoEventoLista.Liberacao
            : TipoEventoLista.Informativo;
    }

    [GeneratedRegex(@"\b[A-Za-z0-9][A-Za-z0-9-]{2,}\b", RegexOptions.CultureInvariant)]
    private static partial Regex SiglaNoTextoRegex();

    [GeneratedRegex(@"\b(?:SIGLA|TORRE)\s*[:=\-]\s*([A-Za-z0-9][A-Za-z0-9-]{2,})\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex SiglaRotuladaRegex();
}
