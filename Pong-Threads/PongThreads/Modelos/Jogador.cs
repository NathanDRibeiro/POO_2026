namespace PongThreads.Modelos;

/// <summary>Representa um jogador, sua pontuação e a raquete que ele controla.</summary>
public class Jogador
{
    public string Nome { get; }
    public int Pontos { get; private set; }

    /// <summary>Associação: cada jogador possui uma raquete.</summary>
    public Raquete Raquete { get; }

    public Jogador(string nome, Raquete raquete)
    {
        Nome = nome;
        Raquete = raquete;
    }

    public void MarcarPonto() => Pontos++;

    public void ZerarPontos() => Pontos = 0;
}
