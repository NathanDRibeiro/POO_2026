namespace PongThreads.Modelos;

/// <summary>
/// Reúne em um único lugar os valores que definem o jogo.
/// As medidas estão em unidades lógicas (não dependem do tamanho da janela)
/// e as velocidades em unidades por segundo.
/// </summary>
public static class ConfiguracaoJogo
{
    public const float LarguraArea = 900f;
    public const float AlturaArea = 500f;

    public const float LarguraRaquete = 14f;
    public const float AlturaRaquete = 90f;
    public const float MargemRaquete = 25f;
    public const float VelocidadeRaquete = 420f;

    public const float RaioBola = 8f;
    public const float VelocidadeInicialBola = 360f;
    public const float VelocidadeMaximaBola = 720f;
    public const float AceleracaoPorRebatida = 1.06f;

    /// <summary>Tempo em que a bola fica parada no centro antes do saque.</summary>
    public const double EsperaSaqueSegundos = 0.8;

    public const int PontosParaVencer = 5;
}
