using System.Drawing.Drawing2D;
using PongThreads.Modelos;

namespace PongThreads.Interface;

/// <summary>
/// Área de jogo. Apenas desenha o estado recebido, usando buffer duplo
/// para que a animação não pisque.
/// </summary>
public class PainelJogo : Panel
{
    private readonly Font _fonteTitulo = new("Segoe UI", 30, FontStyle.Bold, GraphicsUnit.Pixel);
    private readonly Font _fonteTexto = new("Segoe UI", 18, FontStyle.Regular, GraphicsUnit.Pixel);
    private EstadoJogo? _estado;

    public PainelJogo()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.Black;
    }

    public void Exibir(EstadoJogo estado)
    {
        _estado = estado;
        Invalidate(); // pede um novo desenho
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_estado is null)
            return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Ajusta as unidades lógicas ao tamanho real do painel, mantendo a proporção.
        float escala = Math.Min(
            ClientSize.Width / ConfiguracaoJogo.LarguraArea,
            ClientSize.Height / ConfiguracaoJogo.AlturaArea);
        if (escala <= 0)
            return;

        g.TranslateTransform(
            (ClientSize.Width - ConfiguracaoJogo.LarguraArea * escala) / 2,
            (ClientSize.Height - ConfiguracaoJogo.AlturaArea * escala) / 2);
        g.ScaleTransform(escala, escala);

        DesenharQuadra(g);
        g.FillRectangle(Brushes.DeepSkyBlue, _estado.Raquete1);
        g.FillRectangle(Brushes.Orange, _estado.Raquete2);
        g.FillEllipse(Brushes.White, _estado.Bola);
        DesenharMensagem(g, _estado);
    }

    private static void DesenharQuadra(Graphics g)
    {
        using var contorno = new Pen(Color.DimGray, 2);
        g.DrawRectangle(contorno, 1, 1,
            ConfiguracaoJogo.LarguraArea - 2, ConfiguracaoJogo.AlturaArea - 2);

        using var rede = new Pen(Color.DimGray, 3) { DashStyle = DashStyle.Dash };
        float meio = ConfiguracaoJogo.LarguraArea / 2;
        g.DrawLine(rede, meio, 0, meio, ConfiguracaoJogo.AlturaArea);
    }

    private void DesenharMensagem(Graphics g, EstadoJogo estado)
    {
        (string titulo, string detalhe) = estado.Status switch
        {
            StatusPartida.AguardandoInicio => ("PONG", "Clique em Iniciar ou pressione Enter"),
            StatusPartida.Pausada => ("PAUSADO", "Clique em Continuar ou pressione P"),
            StatusPartida.Encerrada => ($"{estado.Vencedor} venceu!", "Clique em Reiniciar para jogar de novo"),
            _ => (string.Empty, string.Empty)
        };

        if (titulo.Length == 0)
            return;

        using var fundo = new SolidBrush(Color.FromArgb(210, 20, 20, 30));
        var caixa = new RectangleF(200, 170, 500, 150);
        g.FillRectangle(fundo, caixa);

        using var centralizado = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        g.DrawString(titulo, _fonteTitulo, Brushes.White,
            new RectangleF(caixa.X, caixa.Y + 20, caixa.Width, 60), centralizado);
        g.DrawString(detalhe, _fonteTexto, Brushes.LightGray,
            new RectangleF(caixa.X, caixa.Y + 90, caixa.Width, 40), centralizado);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _fonteTitulo.Dispose();
            _fonteTexto.Dispose();
        }
        base.Dispose(disposing);
    }
}
