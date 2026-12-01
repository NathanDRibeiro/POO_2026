using System.Diagnostics;
using PongThreads.Modelos;

namespace PongThreads.Motor;

/// <summary>
/// Cuida da thread que processa o jogo: criação, pausa, retomada e encerramento.
/// Não conhece a interface gráfica; apenas avisa, por um evento, que há um novo quadro.
/// </summary>
public sealed class MotorJogo : IDisposable
{
    private const int IntervaloMs = 10;
    private const double PassoMaximoSegundos = 0.05;

    private readonly Jogo _jogo;

    // Sinal "aberto": a thread executa. Sinal "fechado": a thread dorme, sem gastar CPU.
    private readonly ManualResetEventSlim _sinalExecucao = new(false);

    // Pedido de encerramento definitivo da thread.
    private readonly CancellationTokenSource _cancelamento = new();

    private Thread? _thread;
    private bool _descartado;

    /// <summary>Disparado NA THREAD DO JOGO após cada atualização.</summary>
    public event EventHandler? QuadroAtualizado;

    public MotorJogo(Jogo jogo)
    {
        _jogo = jogo;
    }

    /// <summary>Cria a thread na primeira chamada e libera sua execução.</summary>
    public void Continuar()
    {
        ObjectDisposedException.ThrowIf(_descartado, this);

        if (_thread is null)
        {
            _thread = new Thread(ExecutarLaco)
            {
                Name = "ThreadDoJogo",
                IsBackground = true // proteção extra: não mantém o processo vivo
            };
            _thread.Start();
        }

        _sinalExecucao.Set();
    }

    /// <summary>Faz a thread aguardar até a próxima chamada de <see cref="Continuar"/>.</summary>
    public void Pausar() => _sinalExecucao.Reset();

    private void ExecutarLaco()
    {
        CancellationToken token = _cancelamento.Token;
        var cronometro = Stopwatch.StartNew();

        try
        {
            while (!token.IsCancellationRequested)
            {
                if (!_sinalExecucao.IsSet)
                {
                    _sinalExecucao.Wait(token); // bloqueia enquanto estiver pausado
                    cronometro.Restart();       // o tempo parado não conta
                }

                double segundos = Math.Min(cronometro.Elapsed.TotalSeconds, PassoMaximoSegundos);
                cronometro.Restart();

                _jogo.Atualizar(segundos);
                QuadroAtualizado?.Invoke(this, EventArgs.Empty);

                // Espera o próximo ciclo, acordando na hora se pedirem o encerramento.
                token.WaitHandle.WaitOne(IntervaloMs);
            }
        }
        catch (OperationCanceledException)
        {
            // Esperado quando o encerramento é pedido com a thread pausada.
        }
    }

    /// <summary>Encerra a thread e libera os recursos.</summary>
    public void Dispose()
    {
        if (_descartado)
            return;

        _descartado = true;
        _cancelamento.Cancel(); // pede o fim do laço
        _thread?.Join();        // aguarda a thread terminar

        _sinalExecucao.Dispose();
        _cancelamento.Dispose();
    }
}
