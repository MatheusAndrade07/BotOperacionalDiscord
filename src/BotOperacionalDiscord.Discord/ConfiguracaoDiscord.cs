namespace BotOperacionalDiscord.Discord;

public sealed class ConfiguracaoDiscord
{
    public string Token { get; set; } = string.Empty;
    public ulong ServidorId { get; set; }
    public ulong CanalPainelChamadosId { get; set; }
    public ulong CanalEntradaListasId { get; set; }
    public ulong CategoriaTorresId { get; set; }
    public Dictionary<string, ulong> CanaisChamadosPorSetor { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Token))
        {
            throw new InvalidOperationException("Configure o token do bot na variável Discord__Token.");
        }

        if (ServidorId == 0 ||
            CanalPainelChamadosId == 0 ||
            CanalEntradaListasId == 0 ||
            CategoriaTorresId == 0)
        {
            throw new InvalidOperationException("Configure o servidor, os canais e a categoria nas opções Discord.");
        }

        var setoresObrigatorios = new[] { "tecnologia", "engenharia", "operacoes" };
        if (setoresObrigatorios.Any(setor => !CanaisChamadosPorSetor.TryGetValue(setor, out var canalId) || canalId == 0))
        {
            throw new InvalidOperationException("Configure um canal de chamados para tecnologia, engenharia e operações.");
        }
    }
}
