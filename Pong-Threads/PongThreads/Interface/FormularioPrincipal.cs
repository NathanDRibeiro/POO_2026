using PongThreads.Modelos;
using PongThreads.Motor;

namespace PongThreads.Interface;

/// <summary>
/// Janela principal: exibe o placar e a área de jogo e trata botões e teclado.
/// Não contém regras do jogo.
/// </summary>
public class FormularioPrincipal : Form
{
    private readonly Jogo _jogo = new();
    private readonly MotorJogo _motor;

    private readonly PainelJogo _painel = new() { Dock = DockStyle.Fill };
    private readonly Label _placar = new()
    {
        Dock = DockStyle.Top,
        Height = 60,
        TextAlign = ContentAlignment.MiddleCenter,
        Font = new Font("Segoe UI", 18, FontStyle.Bold),
        ForeColor = Color.White
    };
    private readonly Button _botaoIniciar = CriarBotao("Iniciar");
    private readonly Button _botaoPausar = CriarBotao("Pausar");
    private readonly Button _botaoReiniciar = CriarBotao("Reiniciar");

    // Teclas que estão pressionadas no momento.
    private readonly HashSet<Keys> _teclas = new();

    // 1 quando já existe um pedido de redesenho na fila da interface.
    private int _redesenhoPendente;

    public FormularioPrincipal()
    {
        Text = "Pong - C# Windows Forms com Threads";
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(900, 620);
        MinimumSize = new Size(640, 480);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(25, 25, 35);
        KeyPreview = true;

        var barra = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            Padding = new Padding(10)
        };
        var ajuda = new Label
        {
            AutoSize = true,
            ForeColor = Color.LightGray,
            Margin = new Padding(20, 10, 0, 0),
            Text = "Jogador 1: W / S     Jogador 2: ↑ / ↓     P: pausar"
        };
        barra.Controls.AddRange(new Control[] { _botaoIniciar, _botaoPausar, _botaoReiniciar, ajuda });

        // A ordem importa para o Dock: o controle "Fill" é adicionado primeiro.
        Controls.Add(_painel);
        Controls.Add(_placar);
        Controls.Add(barra);

        _botaoIniciar.Click += (_, _) => IniciarPartida();
        _botaoPausar.Click += (_, _) => AlternarPausa();
        _botaoReiniciar.Click += (_, _) => ReiniciarPartida();

        _motor = new MotorJogo(_jogo);
        _motor.QuadroAtualizado += AoAtualizarQuadro;

        AtualizarInterface();
    }

    private static Button CriarBotao(string texto) => new()
    {
        Text = texto,
        Width = 110,
        Height = 36,
        BackColor = Color.Gainsboro,
        ForeColor = Color.Black,
        FlatStyle = FlatStyle.Flat
    };

    // ---------- Controles da partida (thread da interface) ----------

    private void IniciarPartida()
    {
        if (_jogo.Status != StatusPartida.AguardandoInicio)
            return;

        _jogo.Iniciar();
        _motor.Continuar();
        AtualizarInterface();
    }

    private void AlternarPausa()
    {
        _jogo.AlternarPausa();

        if (_jogo.Status == StatusPartida.EmAndamento)
            _motor.Continuar();
        else
            _motor.Pausar();

        AtualizarInterface();
    }

    private void ReiniciarPartida()
    {
        _jogo.Reiniciar();
        _motor.Continuar();
        AtualizarInterface();
    }

    // ---------- Comunicação entre a thread do jogo e a interface ----------

    /// <summary>Executado na thread do jogo: não pode mexer nos controles diretamente.</summary>
    private void AoAtualizarQuadro(object? sender, EventArgs e)
    {
        if (IsDisposed || !IsHandleCreated)
            return;

        // Se a interface ainda não atendeu o pedido anterior, não acumula outro.
        if (Interlocked.Exchange(ref _redesenhoPendente, 1) == 1)
            return;

        try
        {
            // BeginInvoke agenda a execução na thread da interface sem bloquear o jogo.
            BeginInvoke(new Action(() =>
            {
                Interlocked.Exchange(ref _redesenhoPendente, 0);
                AtualizarInterface();
            }));
        }
        catch (InvalidOperationException)
        {
            // A janela foi destruída entre a verificação e a chamada.
            Interlocked.Exchange(ref _redesenhoPendente, 0);
        }
    }

    /// <summary>Executado sempre na thread da interface.</summary>
    private void AtualizarInterface()
    {
        EstadoJogo estado = _jogo.ObterEstado();

        _painel.Exibir(estado);
        _placar.Text = $"{estado.NomeJogador1}   {estado.PontosJogador1}  x  " +
                       $"{estado.PontosJogador2}   {estado.NomeJogador2}";

        _botaoIniciar.Enabled = estado.Status == StatusPartida.AguardandoInicio;
        _botaoPausar.Enabled = estado.Status is StatusPartida.EmAndamento or StatusPartida.Pausada;
        _botaoPausar.Text = estado.Status == StatusPartida.Pausada ? "Continuar" : "Pausar";

        // Fim de partida: não há o que processar, então a thread pode aguardar.
        if (estado.Status == StatusPartida.Encerrada)
            _motor.Pausar();
    }

    // ---------- Teclado ----------

    /// <summary>
    /// Captura as teclas antes dos controles. Sem isso, as setas seriam usadas
    /// pelo Windows Forms para trocar o foco entre os botões.
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData & Keys.KeyCode)
        {
            case Keys.W:
            case Keys.S:
            case Keys.Up:
            case Keys.Down:
                _teclas.Add(keyData & Keys.KeyCode);
                EnviarComandos();
                return true;

            case Keys.P:
                if (!TeclaRepetida(msg))
                    AlternarPausa();
                return true;

            case Keys.Enter:
                IniciarPartida();
                return true;

            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        if (_teclas.Remove(e.KeyCode))
            EnviarComandos();
    }

    /// <summary>Ao perder o foco, solta todas as teclas para nenhuma raquete ficar "presa".</summary>
    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        _teclas.Clear();
        EnviarComandos();
    }

    // O bit 30 de lParam indica que a tecla já estava pressionada (repetição automática).
    private static bool TeclaRepetida(Message msg) => (msg.LParam.ToInt64() & (1L << 30)) != 0;

    private void EnviarComandos()
    {
        _jogo.DefinirDirecao(1, CalcularDirecao(Keys.W, Keys.S));
        _jogo.DefinirDirecao(2, CalcularDirecao(Keys.Up, Keys.Down));
    }

    private Direcao CalcularDirecao(Keys cima, Keys baixo)
    {
        int valor = (_teclas.Contains(baixo) ? 1 : 0) - (_teclas.Contains(cima) ? 1 : 0);
        return (Direcao)valor;
    }

    // ---------- Encerramento ----------

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _motor.QuadroAtualizado -= AoAtualizarQuadro;
        _motor.Dispose(); // cancela a thread e aguarda seu término
        base.OnFormClosed(e);
    }
}
