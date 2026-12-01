namespace PongThreads.Modelos;

/// <summary>
/// Controla as regras, as colisões, a pontuação e o andamento da partida.
/// É usada por duas threads (a do jogo e a da interface), por isso todo
/// método público protege o estado com <c>lock</c>.
/// </summary>
public class Jogo
{
    private const float AnguloMaximoRebatida = MathF.PI * 50 / 180;
    private const float AnguloMinimoSaque = MathF.PI * 12 / 180;
    private const float AnguloMaximoSaque = MathF.PI * 35 / 180;

    private readonly object _trava = new();
    private readonly Random _sorteio = new();
    private readonly Bola _bola;
    private readonly Jogador _jogador1;
    private readonly Jogador _jogador2;

    private StatusPartida _status = StatusPartida.AguardandoInicio;
    private Jogador? _vencedor;
    private double _esperaSaque;
    private int _sentidoSaque;

    public Jogo(string nomeJogador1 = "Jogador 1", string nomeJogador2 = "Jogador 2")
    {
        _jogador1 = new Jogador(nomeJogador1, CriarRaquete(ConfiguracaoJogo.MargemRaquete));
        _jogador2 = new Jogador(nomeJogador2, CriarRaquete(
            ConfiguracaoJogo.LarguraArea - ConfiguracaoJogo.MargemRaquete - ConfiguracaoJogo.LarguraRaquete));

        _bola = new Bola(
            ConfiguracaoJogo.LarguraArea / 2,
            ConfiguracaoJogo.AlturaArea / 2,
            ConfiguracaoJogo.RaioBola);
    }

    public StatusPartida Status
    {
        get { lock (_trava) return _status; }
    }

    /// <summary>Começa uma partida (somente se ainda não houver uma em curso).</summary>
    public void Iniciar()
    {
        lock (_trava)
        {
            if (_status == StatusPartida.AguardandoInicio)
                ComecarPartida();
        }
    }

    /// <summary>Alterna entre partida em andamento e pausada.</summary>
    public void AlternarPausa()
    {
        lock (_trava)
        {
            if (_status == StatusPartida.EmAndamento)
                _status = StatusPartida.Pausada;
            else if (_status == StatusPartida.Pausada)
                _status = StatusPartida.EmAndamento;
        }
    }

    /// <summary>Zera o placar, reposiciona os elementos e começa uma nova partida.</summary>
    public void Reiniciar()
    {
        lock (_trava)
        {
            ComecarPartida();
        }
    }

    /// <summary>Recebe da interface o comando de movimento de uma raquete.</summary>
    public void DefinirDirecao(int numeroJogador, Direcao direcao)
    {
        lock (_trava)
        {
            Jogador jogador = numeroJogador == 1 ? _jogador1 : _jogador2;
            jogador.Raquete.Direcao = direcao;
        }
    }

    /// <summary>Avança a partida. É chamado repetidamente pela thread do jogo.</summary>
    /// <param name="segundos">Tempo decorrido desde a última atualização.</param>
    public void Atualizar(double segundos)
    {
        lock (_trava)
        {
            if (_status != StatusPartida.EmAndamento)
                return;

            // Divide o tempo em passos pequenos: em cada um a bola anda no máximo
            // um raio, o que impede que ela "pule" por cima de uma raquete.
            double distancia = ConfiguracaoJogo.VelocidadeMaximaBola * segundos;
            int passos = Math.Max(1, (int)Math.Ceiling(distancia / ConfiguracaoJogo.RaioBola));
            double passo = segundos / passos;

            for (int i = 0; i < passos && _status == StatusPartida.EmAndamento; i++)
                ExecutarPasso(passo);
        }
    }

    /// <summary>Copia os dados necessários para o desenho da tela.</summary>
    public EstadoJogo ObterEstado()
    {
        lock (_trava)
        {
            return new EstadoJogo(
                _jogador1.Raquete.Limites,
                _jogador2.Raquete.Limites,
                _bola.Limites,
                _jogador1.Nome,
                _jogador2.Nome,
                _jogador1.Pontos,
                _jogador2.Pontos,
                _status,
                _vencedor?.Nome);
        }
    }

    // Os métodos privados abaixo são chamados somente com a trava já obtida.

    private static Raquete CriarRaquete(float x) => new(
        x,
        ConfiguracaoJogo.LarguraRaquete,
        ConfiguracaoJogo.AlturaRaquete,
        ConfiguracaoJogo.VelocidadeRaquete,
        ConfiguracaoJogo.AlturaArea);

    private void ComecarPartida()
    {
        _jogador1.ZerarPontos();
        _jogador2.ZerarPontos();
        _jogador1.Raquete.Reposicionar();
        _jogador2.Raquete.Reposicionar();
        _vencedor = null;
        PrepararSaque(_sorteio.Next(2) == 0 ? -1 : 1);
        _status = StatusPartida.EmAndamento;
    }

    private void ExecutarPasso(double segundos)
    {
        _jogador1.Raquete.Mover((float)segundos);
        _jogador2.Raquete.Mover((float)segundos);

        if (_esperaSaque > 0)
        {
            _esperaSaque -= segundos;
            if (_esperaSaque <= 0)
                Sacar();
            return;
        }

        _bola.Mover((float)segundos);
        _bola.RebaterNasBordas(ConfiguracaoJogo.AlturaArea);
        VerificarColisao(_jogador1.Raquete, sentidoDeSaida: 1);
        VerificarColisao(_jogador2.Raquete, sentidoDeSaida: -1);
        VerificarPonto();
    }

    private void VerificarColisao(Raquete raquete, int sentidoDeSaida)
    {
        // Só há rebatida se a bola estiver indo em direção à raquete. Isso evita
        // que ela fique "presa", invertendo a direção várias vezes seguidas.
        bool aproximando = _bola.VelocidadeX * sentidoDeSaida < 0;

        // Depois que o centro da bola passa do meio da raquete, não há mais defesa.
        bool naFrente = (_bola.X - raquete.CentroX) * sentidoDeSaida >= 0;

        if (!aproximando || !naFrente || !_bola.Limites.IntersectsWith(raquete.Limites))
            return;

        // Ponto de contato: -1 (ponta de cima), 0 (centro), 1 (ponta de baixo).
        float contato = (_bola.Y - raquete.CentroY) / (raquete.Altura / 2 + _bola.Raio);
        contato = Math.Clamp(contato, -1f, 1f);

        float rapidez = Math.Min(
            _bola.Rapidez * ConfiguracaoJogo.AceleracaoPorRebatida,
            ConfiguracaoJogo.VelocidadeMaximaBola);

        // Encosta a bola na face da raquete e inverte a direção horizontal.
        float face = sentidoDeSaida > 0 ? raquete.X + raquete.Largura : raquete.X;
        _bola.AjustarX(face + sentidoDeSaida * _bola.Raio);
        _bola.Lancar(sentidoDeSaida, contato * AnguloMaximoRebatida, rapidez);
    }

    private void VerificarPonto()
    {
        if (_bola.X + _bola.Raio < 0)
            RegistrarPonto(_jogador2, sentidoProximoSaque: -1);
        else if (_bola.X - _bola.Raio > ConfiguracaoJogo.LarguraArea)
            RegistrarPonto(_jogador1, sentidoProximoSaque: 1);
    }

    private void RegistrarPonto(Jogador autor, int sentidoProximoSaque)
    {
        autor.MarcarPonto();
        PrepararSaque(sentidoProximoSaque); // saque na direção de quem sofreu o ponto

        if (autor.Pontos >= ConfiguracaoJogo.PontosParaVencer)
        {
            _vencedor = autor;
            _status = StatusPartida.Encerrada;
        }
    }

    private void PrepararSaque(int sentido)
    {
        _bola.Posicionar(ConfiguracaoJogo.LarguraArea / 2, ConfiguracaoJogo.AlturaArea / 2);
        _sentidoSaque = sentido;
        _esperaSaque = ConfiguracaoJogo.EsperaSaqueSegundos;
    }

    private void Sacar()
    {
        float angulo = AnguloMinimoSaque +
            (float)_sorteio.NextDouble() * (AnguloMaximoSaque - AnguloMinimoSaque);

        if (_sorteio.Next(2) == 0)
            angulo = -angulo;

        _bola.Lancar(_sentidoSaque, angulo, ConfiguracaoJogo.VelocidadeInicialBola);
    }
}
