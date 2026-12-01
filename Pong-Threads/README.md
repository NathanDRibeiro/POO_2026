# Pong em C# com Windows Forms e Threads

Trabalho prático: jogo Pong para dois jogadores, aplicando Programação Orientada a Objetos
e programação concorrente com threads.

## Requisitos

- Windows 10 ou 11
- [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) e Visual Studio com a carga de trabalho "Desenvolvimento para desktop com .NET"

## Como executar

Pelo terminal:

```bash
git clone https://github.com/NathanDRibeiro/POO_2026.git
cd POO_2026/Pong-Threads
dotnet run --project PongThreads
```

Pelo Visual Studio: abra `PongThreads/PongThreads.csproj` e pressione **F5**.

## Controles

| Ação | Jogador 1 | Jogador 2 |
| --- | --- | --- |
| Subir | W | Seta para cima |
| Descer | S | Seta para baixo |

- **Iniciar** (ou Enter): começa a partida.
- **Pausar / Continuar** (ou P): interrompe e retoma.
- **Reiniciar**: zera o placar, reposiciona tudo e começa uma nova partida.

Vence quem fizer **5 pontos**.

## Organização

```
PongThreads/
├── Program.cs                 Ponto de entrada
├── Modelos/                   Regras do jogo (POO)
│   ├── Bola.cs
│   ├── Raquete.cs
│   ├── Jogador.cs
│   ├── Jogo.cs
│   ├── EstadoJogo.cs          Cópia imutável usada para desenhar
│   ├── ConfiguracaoJogo.cs
│   ├── Direcao.cs
│   └── StatusPartida.cs
├── Motor/
│   └── MotorJogo.cs           Thread do jogo
└── Interface/
    ├── FormularioPrincipal.cs Janela, botões, teclado
    └── PainelJogo.cs          Desenho da área de jogo
```

## Threads

`MotorJogo` cria a `ThreadDoJogo`, que atualiza a partida em laço. A pausa usa
`ManualResetEventSlim`, o encerramento usa `CancellationTokenSource` e `Join`, o estado
compartilhado é protegido com `lock` e a tela é atualizada com `BeginInvoke`.

## Integrantes

- Nathan Dias / Pietro Duarte
