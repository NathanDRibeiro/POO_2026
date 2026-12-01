namespace PongThreads.Modelos;

/// <summary>
/// Representa uma raquete, que se move apenas na vertical
/// e nunca ultrapassa os limites da área de jogo.
/// </summary>
public class Raquete
{
    private readonly float _yInicial;
    private readonly float _alturaArea;

    public float X { get; }
    public float Y { get; private set; }
    public float Largura { get; }
    public float Altura { get; }
    public float Velocidade { get; }
    public Direcao Direcao { get; set; } = Direcao.Parada;

    public float CentroX => X + Largura / 2;
    public float CentroY => Y + Altura / 2;
    public RectangleF Limites => new(X, Y, Largura, Altura);

    public Raquete(float x, float largura, float altura, float velocidade, float alturaArea)
    {
        X = x;
        Largura = largura;
        Altura = altura;
        Velocidade = velocidade;
        _alturaArea = alturaArea;
        _yInicial = (alturaArea - altura) / 2;
        Y = _yInicial;
    }

    /// <summary>Move a raquete na direção atual, respeitando as bordas.</summary>
    public void Mover(float segundos)
    {
        float novoY = Y + (int)Direcao * Velocidade * segundos;
        Y = Math.Clamp(novoY, 0, _alturaArea - Altura);
    }

    /// <summary>Volta a raquete para o meio da área.</summary>
    public void Reposicionar() => Y = _yInicial;
}
