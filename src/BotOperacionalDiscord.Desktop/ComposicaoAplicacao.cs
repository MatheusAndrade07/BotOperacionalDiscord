using BotOperacionalDiscord.Application.Chamados;
using BotOperacionalDiscord.Application.Listas;
using BotOperacionalDiscord.Application.Abstracoes;
using BotOperacionalDiscord.Discord;
using BotOperacionalDiscord.Discord.Chamados;
using BotOperacionalDiscord.Discord.Listas;
using BotOperacionalDiscord.Infrastructure;
using BotOperacionalDiscord.Infrastructure.Persistencia;
using Discord;
using Discord.WebSocket;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BotOperacionalDiscord.Desktop;

internal static class ComposicaoAplicacao
{
    public static IHost CriarHost()
    {
        var construtor = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            ContentRootPath = AppContext.BaseDirectory
        });
        var cadeiaConexao = construtor.Configuration.GetConnectionString("BotDatabase")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=BotOperacionalDiscord;Trusted_Connection=True;TrustServerCertificate=True";

        construtor.Services.Configure<ConfiguracaoDiscord>(construtor.Configuration.GetSection("Discord"));
        construtor.Services.AddDbContext<BotOperacionalDbContext>(opcoes => opcoes.UseSqlServer(cadeiaConexao));
        construtor.Services.AddScoped<IRepositorioChamados, RepositorioChamados>();
        construtor.Services.AddScoped<IRepositorioSessoesUsoLista, RepositorioSessoesUsoLista>();
        construtor.Services.AddScoped<CriarChamadoUseCase>();
        construtor.Services.AddScoped<AlterarStatusChamadoUseCase>();
        construtor.Services.AddScoped<ProcessarEventoListaUseCase>();
        construtor.Services.AddSingleton<IRelogioUtc, RelogioSistemaUtc>();
        construtor.Services.AddSingleton(_ => new DiscordSocketClient(new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.Guilds | GatewayIntents.GuildMessages | GatewayIntents.MessageContent,
            LogLevel = LogSeverity.Info,
            MessageCacheSize = 100
        }));
        construtor.Services.AddSingleton<PublicadorPainelChamados>();
        construtor.Services.AddSingleton<ManipuladorInteracoesChamados>();
        construtor.Services.AddSingleton<ManipuladorWebhookListas>();
        construtor.Services.AddSingleton<ServicoBotDiscord>();
        construtor.Services.AddSingleton<IHostedService>(servicos => servicos.GetRequiredService<InicializadorBancoDeDados>());
        construtor.Services.AddSingleton<InicializadorBancoDeDados>();
        construtor.Services.AddSingleton<IHostedService>(servicos => servicos.GetRequiredService<ServicoBotDiscord>());

        return construtor.Build();
    }
}
