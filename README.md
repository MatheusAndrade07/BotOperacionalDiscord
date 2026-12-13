# Bot Operacional Discord

Aplicação desktop para iniciar um bot de Discord que organiza chamados e coordena o uso de listas de materiais por torre.

## Escopo

- Publicar e atualizar os painéis de chamados quando o bot conectar.
- Abrir chamados por interações visuais, com setor e prioridade, e acompanhar seu status até o encerramento.
- Receber eventos de webhook sobre listas, organizar canais por torre e aplicar as regras de concorrência entre usuário e computador.
- Persistir chamados e sessões de uso em SQL Server.
- Manter o bot executável localmente no Windows, com opção de implantação em nuvem avaliada em uma etapa posterior.

Os painéis manuais antigos de criação, abertura e exclusão de listas não fazem parte do escopo atual. O bot não usa comandos de barra.

## Estrutura

| Projeto | Responsabilidade |
| --- | --- |
| `BotOperacionalDiscord.Domain` | Regras e modelos de domínio |
| `BotOperacionalDiscord.Application` | Casos de uso e contratos |
| `BotOperacionalDiscord.Infrastructure` | Persistência e integrações externas |
| `BotOperacionalDiscord.Discord` | Eventos, painéis e interações do Discord |
| `BotOperacionalDiscord.Desktop` | Aplicação Windows para iniciar e parar o bot |
| `BotOperacionalDiscord.UnitTests` | Testes das regras de domínio e aplicação |
| `BotOperacionalDiscord.IntegrationTests` | Testes integrados de persistência e infraestrutura |

## Estado

O bot já publica o painel de chamados ao conectar, processa os fluxos visuais de abertura e atualização, e trata webhooks de listas para organizar canais por torre. O banco é atualizado pelas migrações do EF Core ao iniciar.

## Configuração local

1. Copie `src/BotOperacionalDiscord.Desktop/appsettings.example.json` para `src/BotOperacionalDiscord.Desktop/appsettings.json`.
2. Preencha os IDs do servidor, dos canais e da categoria, além dos canais de destino de cada setor.
3. Informe o token em `Discord:Token` no arquivo local ou na variável de ambiente `Discord__Token`. O arquivo `appsettings.json` é ignorado pelo Git.
4. Configure `ConnectionStrings:BotDatabase` para uma instância SQL Server. O exemplo usa SQL Server LocalDB.
5. Habilite o intent privilegiado de conteúdo de mensagens no Discord Developer Portal e conceda ao bot acesso aos canais, criação de canais, envio de mensagens, embeds e histórico.

Para usar SQL Server em container, copie `.env.example` para `.env`, troque a senha de exemplo e inicie o serviço com Docker Compose. Configure a cadeia de conexão local para apontar a `localhost,1433`.

Inicie a aplicação `BotOperacionalDiscord.Desktop` no Windows. O botão da janela conecta e desconecta o bot; nenhum comando de barra é usado.

## Verificação

`dotnet build BotOperacionalDiscord.slnx`

`dotnet test BotOperacionalDiscord.slnx`

Os testes de integração executam migrações e gravação real no SQL Server quando `ConnectionStrings__BotDatabase` estiver definida. O GitHub Actions compila a aplicação Windows e executa os testes de persistência em um SQL Server temporário.

## Tecnologias

- C# e .NET 10
- Discord.Net
- Entity Framework Core e SQL Server
- xUnit
- Docker Compose para desenvolvimento do banco
- GitHub Actions para compilação e testes
