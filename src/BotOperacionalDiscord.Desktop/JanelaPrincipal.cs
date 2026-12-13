using System.Drawing;
using BotOperacionalDiscord.Desktop.Resources;
using BotOperacionalDiscord.Desktop.Resources.Controles;
using Microsoft.Extensions.Hosting;

namespace BotOperacionalDiscord.Desktop;

internal sealed class JanelaPrincipal : Form
{
    private readonly IHost _host;
    private readonly BotOperacionalDiscord.Discord.ServicoBotDiscord _bot;
    private readonly Label _status;
    private readonly IndicadorStatus _indicadorStatus;
    private readonly BotaoArredondado _botaoIniciar;
    private readonly Image? _imagemMarca;
    private bool _hostIniciado;
    private bool _botAtivo;

    public JanelaPrincipal(IHost host, BotOperacionalDiscord.Discord.ServicoBotDiscord bot)
    {
        _host = host;
        _bot = bot;
        _imagemMarca = CarregarImagemMarca();
        Text = "Bot Operacional Discord";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 520);
        ClientSize = new Size(880, 600);
        BackColor = TemaVisual.Fundo;
        ForeColor = TemaVisual.TextoPrincipal;
        Font = new Font(TemaVisual.FamiliaFonte, 10F);
        AutoScaleMode = AutoScaleMode.Dpi;
        DoubleBuffered = true;

        _status = new Label
        {
            AutoSize = false,
            Text = "Bot desconectado",
            TextAlign = ContentAlignment.MiddleLeft,
            Dock = DockStyle.Fill,
            ForeColor = TemaVisual.TextoPrincipal,
            Font = new Font(TemaVisual.FamiliaFonte, 10F, FontStyle.Bold),
            AutoEllipsis = true
        };

        _indicadorStatus = new IndicadorStatus
        {
            Size = new Size(18, 18),
            Anchor = AnchorStyles.None,
            Margin = new Padding(0),
            Cor = TemaVisual.Neutro,
            AccessibleName = "Indicador de status do bot"
        };

        _botaoIniciar = new BotaoArredondado
        {
            Text = "▶  Iniciar bot",
            Dock = DockStyle.Fill,
            Height = 50,
            BackColor = TemaVisual.Destaque,
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            CorNormal = TemaVisual.Destaque,
            CorHover = TemaVisual.DestaqueHover,
            CorPressionada = Color.FromArgb(72, 83, 211),
            CorBorda = TemaVisual.BordaDestaque,
            RaioCanto = 14,
            Font = new Font(TemaVisual.FamiliaFonteDestaque, 11F, FontStyle.Bold),
            Margin = new Padding(0)
        };
        _botaoIniciar.Click += AlternarBotAsync;

        var layoutPrincipal = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = TemaVisual.Fundo,
            Padding = new Padding(32, 26, 32, 18)
        };
        layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        layoutPrincipal.Controls.Add(CriarCabecalho(), 0, 0);
        layoutPrincipal.Controls.Add(CriarAreaPrincipal(), 0, 1);
        layoutPrincipal.Controls.Add(CriarRodape(), 0, 2);
        Controls.Add(layoutPrincipal);

        _bot.EstadoAlterado += AtualizarEstado;
        FormClosed += (_, _) =>
        {
            _bot.EstadoAlterado -= AtualizarEstado;
            _imagemMarca?.Dispose();
        };
    }

    public Task EncerrarAsync()
    {
        _bot.EstadoAlterado -= AtualizarEstado;
        return _hostIniciado
            ? _host.StopAsync()
            : Task.CompletedTask;
    }

    private Control CriarCabecalho()
    {
        var cabecalho = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = TemaVisual.Fundo,
            Margin = new Padding(0)
        };
        cabecalho.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70));
        cabecalho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var marca = new PictureBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 14, 0),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = TemaVisual.Fundo,
            Image = _imagemMarca
        };

        var textos = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = TemaVisual.Fundo,
            Margin = new Padding(0)
        };
        var titulo = CriarRotulo("Bot Operacional", 22F, FontStyle.Bold, TemaVisual.TextoPrincipal, destaque: true);
        titulo.Dock = DockStyle.None;
        titulo.Location = new Point(0, 8);
        titulo.Size = new Size(680, 34);
        titulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        var subtitulo = CriarRotulo("Central de chamados e coordenação de listas", 10.5F, FontStyle.Bold, TemaVisual.TextoSecundario);
        subtitulo.Dock = DockStyle.None;
        subtitulo.Location = new Point(2, 43);
        subtitulo.Size = new Size(680, 24);
        subtitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        textos.Controls.Add(titulo);
        textos.Controls.Add(subtitulo);

        cabecalho.Controls.Add(marca, 0, 0);
        cabecalho.Controls.Add(textos, 1, 0);
        return cabecalho;
    }

    private Control CriarAreaPrincipal()
    {
        var area = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 3,
            BackColor = TemaVisual.Fundo,
            Margin = new Padding(0)
        };
        area.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        area.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 620));
        area.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        area.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        area.RowStyles.Add(new RowStyle(SizeType.Absolute, 344));
        area.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        area.Controls.Add(CriarCartaoControle(), 1, 1);
        return area;
    }

    private Control CriarCartaoControle()
    {
        var cartao = new PainelArredondado
        {
            Dock = DockStyle.Fill,
            BackColor = TemaVisual.Superficie,
            Padding = new Padding(28),
            Margin = new Padding(0),
            RaioCanto = 22,
            CorBorda = TemaVisual.Borda
        };

        var conteudo = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            BackColor = TemaVisual.Superficie,
            Margin = new Padding(0)
        };
        conteudo.RowStyles.Add(new RowStyle(SizeType.Absolute, 23));
        conteudo.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        conteudo.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        conteudo.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        conteudo.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        conteudo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        conteudo.Controls.Add(CriarRotulo("CONTROLE DO SERVIÇO", 8.5F, FontStyle.Bold, TemaVisual.DestaqueHover), 0, 0);
        conteudo.Controls.Add(CriarRotulo("Conexão com o Discord", 16F, FontStyle.Bold, TemaVisual.TextoPrincipal, destaque: true), 0, 1);
        conteudo.Controls.Add(CriarRotulo(
            "Inicie o bot para publicar os painéis, receber eventos de listas e atender chamados.",
            9.5F,
            FontStyle.Regular,
            TemaVisual.TextoSecundario), 0, 2);
        conteudo.Controls.Add(CriarCartaoStatus(), 0, 3);
        conteudo.Controls.Add(_botaoIniciar, 0, 4);
        conteudo.Controls.Add(CriarRotulo(
            "O bot permanece ativo enquanto este aplicativo estiver aberto.",
            8.5F,
            FontStyle.Regular,
            TemaVisual.TextoSecundario), 0, 5);

        cartao.Controls.Add(conteudo);
        return cartao;
    }

    private Control CriarCartaoStatus()
    {
        var cartaoStatus = new PainelArredondado
        {
            Dock = DockStyle.Fill,
            BackColor = TemaVisual.SuperficieElevada,
            Margin = new Padding(0, 2, 0, 8),
            Padding = new Padding(16, 0, 16, 0),
            RaioCanto = 15,
            CorBorda = TemaVisual.Borda
        };

        var linhaStatus = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = TemaVisual.SuperficieElevada,
            Margin = new Padding(0)
        };
        linhaStatus.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        linhaStatus.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        linhaStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        linhaStatus.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var rotuloStatus = CriarRotulo("STATUS", 7.5F, FontStyle.Bold, TemaVisual.TextoSecundario);
        rotuloStatus.Dock = DockStyle.None;
        rotuloStatus.Anchor = AnchorStyles.Left;
        rotuloStatus.AutoSize = true;
        rotuloStatus.Margin = new Padding(10, 0, 10, 0);
        _status.Margin = new Padding(0);

        linhaStatus.Controls.Add(_indicadorStatus, 0, 0);
        linhaStatus.Controls.Add(rotuloStatus, 1, 0);
        linhaStatus.Controls.Add(_status, 2, 0);
        cartaoStatus.Controls.Add(linhaStatus);
        return cartaoStatus;
    }

    private Control CriarRodape()
    {
        var rodape = new Label
        {
            Dock = DockStyle.Fill,
            Text = "Aplicativo desktop • Inicialização manual",
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = TemaVisual.TextoSecundario,
            Font = new Font(TemaVisual.FamiliaFonte, 8.5F),
            Margin = new Padding(0)
        };
        return rodape;
    }

    private static Label CriarRotulo(string texto, float tamanho, FontStyle estilo, Color cor, bool destaque = false) => new()
    {
        AutoSize = false,
        Dock = DockStyle.Fill,
        Text = texto,
        TextAlign = ContentAlignment.MiddleLeft,
        ForeColor = cor,
        Font = new Font(destaque ? TemaVisual.FamiliaFonteDestaque : TemaVisual.FamiliaFonte, tamanho, estilo),
        Margin = new Padding(0)
    };

    private static Image? CarregarImagemMarca()
    {
        var caminho = Path.Combine(AppContext.BaseDirectory, "Resources", "icone-bot.png");
        if (!File.Exists(caminho))
        {
            return null;
        }

        using var imagem = Image.FromFile(caminho);
        return new Bitmap(imagem);
    }

    private async void AlternarBotAsync(object? sender, EventArgs e)
    {
        _botaoIniciar.Enabled = false;

        try
        {
            if (!_botAtivo)
            {
                if (!_hostIniciado)
                {
                    await _host.StartAsync();
                    _hostIniciado = true;
                }
                else
                {
                    await _bot.StartAsync(CancellationToken.None);
                }

                _botAtivo = true;
                _botaoIniciar.Text = "■  Parar bot";
            }
            else
            {
                await _bot.StopAsync(CancellationToken.None);
                _botAtivo = false;
                _botaoIniciar.Text = "▶  Iniciar bot";
            }
        }
        catch (Exception excecao)
        {
            AtualizarEstado(this, "Falha ao iniciar o bot");
            MessageBox.Show(this, excecao.Message, "Falha ao iniciar o bot", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _botaoIniciar.Enabled = true;
            AtualizarAparenciaBotao();
        }
    }

    private void AtualizarEstado(object? sender, string estado)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(() => AtualizarEstado(sender, estado));
            return;
        }

        _status.Text = estado;
        _indicadorStatus.Cor = ObterCorStatus(estado);
    }

    private void AtualizarAparenciaBotao()
    {
        var corBase = _botAtivo ? TemaVisual.Encerrar : TemaVisual.Destaque;
        var corHover = _botAtivo ? TemaVisual.EncerrarHover : TemaVisual.DestaqueHover;
        _botaoIniciar.CorNormal = corBase;
        _botaoIniciar.CorHover = corHover;
        _botaoIniciar.CorPressionada = corBase;
        _botaoIniciar.CorBorda = _botAtivo ? TemaVisual.EncerrarHover : TemaVisual.BordaDestaque;
    }

    private static Color ObterCorStatus(string estado)
    {
        if (estado.StartsWith("Conectado", StringComparison.OrdinalIgnoreCase))
        {
            return TemaVisual.Sucesso;
        }

        if (estado.Contains("falha", StringComparison.OrdinalIgnoreCase) ||
            estado.Contains("erro", StringComparison.OrdinalIgnoreCase))
        {
            return TemaVisual.Encerrar;
        }

        if (estado.Contains("conectando", StringComparison.OrdinalIgnoreCase))
        {
            return TemaVisual.Pendente;
        }

        return TemaVisual.Neutro;
    }
}
