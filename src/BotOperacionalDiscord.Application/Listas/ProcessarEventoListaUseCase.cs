using BotOperacionalDiscord.Application.Abstracoes;
using BotOperacionalDiscord.Domain.Listas;
using System.Globalization;
using System.Text;

namespace BotOperacionalDiscord.Application.Listas;

public sealed class ProcessarEventoListaUseCase(
    IRepositorioSessoesUsoLista repositorio,
    IRelogioUtc relogio)
{
    public async Task<ResultadoProcessamentoLista> ExecutarAsync(
        ProcessarEventoListaCommand comando,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(comando);

        if (comando.TipoEvento == TipoEventoLista.Informativo)
        {
            return ResultadoProcessamentoLista.RepassarInformativo;
        }

        var sigla = NormalizarSigla(comando.SiglaTorre);
        if (sigla is null)
        {
            return ResultadoProcessamentoLista.SiglaIgnorada;
        }

        var sessaoAtiva = await repositorio.BuscarUsoAtivoPorSiglaAsync(sigla, cancellationToken);

        return comando.TipoEvento switch
        {
            TipoEventoLista.Abertura => await ProcessarAberturaAsync(
                comando,
                sigla,
                sessaoAtiva,
                cancellationToken),
            TipoEventoLista.Liberacao => await ProcessarLiberacaoAsync(
                comando,
                sessaoAtiva,
                cancellationToken),
            _ => ResultadoProcessamentoLista.RepassarInformativo
        };
    }

    private async Task<ResultadoProcessamentoLista> ProcessarAberturaAsync(
        ProcessarEventoListaCommand comando,
        string sigla,
        SessaoUsoLista? sessaoAtiva,
        CancellationToken cancellationToken)
    {
        if (sessaoAtiva is not null)
        {
            var mesmoResponsavel = string.Equals(
                sessaoAtiva.ResponsavelNome,
                comando.ResponsavelNome?.Trim(),
                StringComparison.OrdinalIgnoreCase);
            var mesmoComputador = string.Equals(
                sessaoAtiva.NomeComputador,
                comando.NomeComputador?.Trim(),
                StringComparison.OrdinalIgnoreCase);

            return mesmoResponsavel && mesmoComputador
                ? ResultadoProcessamentoLista.AberturaDuplicadaPeloResponsavel
                : ResultadoProcessamentoLista.ConflitoDeUso;
        }

        var sessao = SessaoUsoLista.Abrir(
            sigla,
            comando.ResponsavelNome,
            comando.NomeComputador,
            comando.RecebidoEmUtc == default ? relogio.Agora : comando.RecebidoEmUtc);

        await repositorio.AdicionarAsync(sessao, cancellationToken);
        return ResultadoProcessamentoLista.SessaoIniciada;
    }

    private async Task<ResultadoProcessamentoLista> ProcessarLiberacaoAsync(
        ProcessarEventoListaCommand comando,
        SessaoUsoLista? sessaoAtiva,
        CancellationToken cancellationToken)
    {
        if (sessaoAtiva is null)
        {
            return ResultadoProcessamentoLista.SemSessaoAtiva;
        }

        var resultado = sessaoAtiva.Liberar(
            comando.ResponsavelNome,
            comando.NomeComputador,
            comando.RecebidoEmUtc == default ? relogio.Agora : comando.RecebidoEmUtc);

        if (resultado == ResultadoLiberacaoLista.Liberada)
        {
            await repositorio.AtualizarAsync(sessaoAtiva, cancellationToken);
            return ResultadoProcessamentoLista.SessaoLiberada;
        }

        return resultado switch
        {
            ResultadoLiberacaoLista.ResponsavelDivergente or ResultadoLiberacaoLista.ComputadorDivergente =>
                ResultadoProcessamentoLista.LiberacaoNegada,
            _ => ResultadoProcessamentoLista.SemSessaoAtiva
        };
    }

    private static string? NormalizarSigla(string? valor)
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
}
