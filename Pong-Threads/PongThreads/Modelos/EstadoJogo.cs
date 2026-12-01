namespace PongThreads.Modelos;

/// <summary>
/// Fotografia imutável do jogo em um instante. A interface desenha a partir dela,
/// sem acessar os objetos que a thread do jogo está modificando.
/// </summary>
public record EstadoJogo(
    RectangleF Raquete1,
    RectangleF Raquete2,
    RectangleF Bola,
    string NomeJogador1,
    string NomeJogador2,
    int PontosJogador1,
    int PontosJogador2,
    StatusPartida Status,
    string? Vencedor);
