namespace PongThreads.Modelos;

/// <summary>
/// Representa a bola: posição do centro, velocidade e direção.
/// Só a própria classe altera esses valores (encapsulamento).
/// </summary>
public class Bola
{
    public float X { get; private set; }
    public float Y { get; private set; }
    public float VelocidadeX { get; private set; }
    public float VelocidadeY { get; private set; }
    public float Raio { get; }

    public float Rapidez => MathF.Sqrt(VelocidadeX * VelocidadeX + VelocidadeY * VelocidadeY);

    public RectangleF Limites => new(X - Raio, Y - Raio, Raio * 2, Raio * 2);

    public Bola(float x, float y, float raio)
    {
        X = x;
        Y = y;
        Raio = raio;
    }

    /// <summary>Move a bola de acordo com o tempo decorrido.</summary>
    public void Mover(float segundos)
    {
        X += VelocidadeX * segundos;
        Y += VelocidadeY * segundos;
    }

    /// <summary>Coloca a bola em um ponto e a deixa parada.</summary>
    public void Posicionar(float x, float y)
    {
        X = x;
        Y = y;
        VelocidadeX = 0;
        VelocidadeY = 0;
    }

    /// <summary>
    /// Define a direção da bola.
    /// </summary>
    /// <param name="sentidoHorizontal">-1 para a esquerda, 1 para a direita.</param>
    /// <param name="anguloRadianos">Inclinação em relação à horizontal.</param>
    /// <param name="rapidez">Módulo da velocidade.</param>
    public void Lancar(int sentidoHorizontal, float anguloRadianos, float rapidez)
    {
        VelocidadeX = sentidoHorizontal * rapidez * MathF.Cos(anguloRadianos);
        VelocidadeY = rapidez * MathF.Sin(anguloRadianos);
    }

    /// <summary>
    /// Inverte a direção vertical nas bordas superior e inferior,
    /// reposicionando a bola dentro da área para que ela não atravesse a borda.
    /// </summary>
    public void RebaterNasBordas(float alturaArea)
    {
        if (Y - Raio <= 0 && VelocidadeY < 0)
        {
            Y = Raio;
            VelocidadeY = -VelocidadeY;
        }
        else if (Y + Raio >= alturaArea && VelocidadeY > 0)
        {
            Y = alturaArea - Raio;
            VelocidadeY = -VelocidadeY;
        }
    }

    /// <summary>Encosta a bola em uma coordenada horizontal (face de uma raquete).</summary>
    public void AjustarX(float x) => X = x;
}
