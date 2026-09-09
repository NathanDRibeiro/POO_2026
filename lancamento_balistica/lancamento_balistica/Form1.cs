using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace lancamento_balistica
{
    public partial class Form1 : Form
    {
        private const double PassoDeTempo = 0.04;
        private const double GravidadeDaTerra = 9.81;
        private const float PixelsPorMetro = 2.5f;
        private const int MargemDoCenario = 20;
        private const float RaioDoProjetil = 7.0f;
        private readonly List<PointF> pontosDaTrajetoria = new List<PointF>();
        private LunarProjectile projetil;
        private double tempoDecorrido;
        private bool emVoo;
        private PointF posicaoDoProjetil;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            ReiniciarSimulacao();
        }

        private void buttonLancar_Click(object sender, EventArgs e)
        {
            if (emVoo) return;
            double velocidadeX;
            double velocidadeY;
            if (!TryParsePositiveFinite(textBoxVelocidadeX.Text, out velocidadeX)) { MostrarEntradaInvalida("Informe uma velocidade inicial X finita e positiva.", textBoxVelocidadeX); return; }
            if (!TryParsePositiveFinite(textBoxVelocidadeY.Text, out velocidadeY)) { MostrarEntradaInvalida("Informe uma velocidade inicial Y finita e positiva.", textBoxVelocidadeY); return; }
            projetil = new LunarProjectile(velocidadeX, velocidadeY, GravidadeDaTerra);
            tempoDecorrido = 0.0; pontosDaTrajetoria.Clear(); posicaoDoProjetil = OrigemDoLancador(); emVoo = true;
            timerSimulacao.Start(); AtualizarEstatisticas(0.0, false); Invalidate();
        }

        private void buttonReiniciar_Click(object sender, EventArgs e) { timerSimulacao.Stop(); ReiniciarSimulacao(); }
        private void timerSimulacao_Tick(object sender, EventArgs e)
        {
            if (!emVoo || projetil == null) return;
            double tempoDeVoo = projetil.TempoDeVoo();
            tempoDecorrido = Math.Min(tempoDecorrido + PassoDeTempo, tempoDeVoo);
            double xFisico = projetil.PosicaoX(tempoDecorrido);
            double yFisico = Math.Max(0.0, projetil.PosicaoY(tempoDecorrido));
            PointF origem = OrigemDoLancador(); RectangleF area = AreaDeExibicao(); RectangleF areaDoProjetil = RectangleF.Inflate(area, -RaioDoProjetil, -RaioDoProjetil);
            float xTela = origem.X + (float)(xFisico * PixelsPorMetro); float yTela = origem.Y - (float)(yFisico * PixelsPorMetro);
            posicaoDoProjetil = new PointF(Clamp(xTela, areaDoProjetil.Left, areaDoProjetil.Right), Clamp(yTela, areaDoProjetil.Top, areaDoProjetil.Bottom));
            pontosDaTrajetoria.Add(posicaoDoProjetil);
            bool atingiuMargemDireita = xTela >= area.Right; bool atingiuSolo = tempoDecorrido >= tempoDeVoo;
            AtualizarEstatisticas(tempoDecorrido, atingiuMargemDireita);
            if (atingiuMargemDireita || atingiuSolo) { timerSimulacao.Stop(); emVoo = false; }
            Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; RectangleF area = AreaDeExibicao(); DesenharCenarioLunar(e.Graphics, area); DesenharLancador(e.Graphics, OrigemDoLancador());
            if (pontosDaTrajetoria.Count > 1) { using (Pen caneta = new Pen(Color.FromArgb(230, 255, 205, 90), 2.0f)) { caneta.DashStyle = DashStyle.Dash; e.Graphics.DrawLines(caneta, pontosDaTrajetoria.ToArray()); } }
            DesenharProjetil(e.Graphics, posicaoDoProjetil);
        }

        private void ReiniciarSimulacao() { projetil = null; tempoDecorrido = 0.0; emVoo = false; pontosDaTrajetoria.Clear(); posicaoDoProjetil = OrigemDoLancador(); labelEstatisticas.Text = "Pronto para o lancamento balistico na Terra (gravidade: 9.81 m/s2)."; Invalidate(); }
        private void AtualizarEstatisticas(double tempo, bool fimVisual) { string sufixo = fimVisual ? " | Limite visual direito atingido" : string.Empty; labelEstatisticas.Text = string.Format(CultureInfo.InvariantCulture, "Tempo: {0:0.00}s / {1:0.00}s | X: {2:0.0}m | Y: {3:0.0}m | Hmax: {4:0.0}m | Alcance: {5:0.0}m{6}", tempo, projetil.TempoDeVoo(), projetil.PosicaoX(tempo), Math.Max(0.0, projetil.PosicaoY(tempo)), projetil.AlturaMaxima(), projetil.AlcanceMaximo(), sufixo); }
        private static bool TryParsePositiveFinite(string text, out double value) { string normalizado = (text ?? string.Empty).Trim().Replace(',', '.'); return double.TryParse(normalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && !double.IsNaN(value) && !double.IsInfinity(value) && value > 0.0; }
        private static float Clamp(float value, float minimum, float maximum) { return Math.Max(minimum, Math.Min(maximum, value)); }
        private RectangleF AreaDeExibicao() { return RectangleF.FromLTRB(MargemDoCenario, panelControles.Bottom + MargemDoCenario, ClientSize.Width - MargemDoCenario, ClientSize.Height - MargemDoCenario); }
        private PointF OrigemDoLancador() { RectangleF area = AreaDeExibicao(); return new PointF(area.Left + 72.0f, area.Bottom - 36.0f); }
        private static void DesenharCenarioLunar(Graphics graphics, RectangleF area) { using (Brush ceu = new SolidBrush(Color.FromArgb(14, 22, 48))) graphics.FillRectangle(ceu, area); using (Brush solo = new SolidBrush(Color.FromArgb(105, 108, 120))) graphics.FillRectangle(solo, area.Left, area.Bottom - 28, area.Width, 28); using (Pen cratera = new Pen(Color.FromArgb(75, 78, 90), 2.0f)) { graphics.DrawEllipse(cratera, area.Left + 180, area.Bottom - 24, 58, 16); graphics.DrawEllipse(cratera, area.Left + 430, area.Bottom - 20, 44, 12); graphics.DrawEllipse(cratera, area.Right - 150, area.Bottom - 25, 70, 17); } using (Brush estrela = new SolidBrush(Color.White)) { graphics.FillEllipse(estrela, area.Left + 140, area.Top + 40, 3, 3); graphics.FillEllipse(estrela, area.Left + 340, area.Top + 75, 2, 2); graphics.FillEllipse(estrela, area.Right - 120, area.Top + 48, 3, 3); } }
        private static void DesenharLancador(Graphics graphics, PointF origem) { using (Brush baseDoLancador = new SolidBrush(Color.FromArgb(185, 190, 200))) using (Pen cano = new Pen(Color.FromArgb(230, 235, 245), 8.0f)) { graphics.FillRectangle(baseDoLancador, origem.X - 35, origem.Y + 14, 56, 20); graphics.DrawLine(cano, origem.X - 20, origem.Y + 15, origem.X, origem.Y); } }
        private static void DesenharProjetil(Graphics graphics, PointF posicao) { using (Brush corpo = new SolidBrush(Color.FromArgb(255, 205, 90))) using (Pen contorno = new Pen(Color.FromArgb(110, 70, 20), 1.5f)) { graphics.FillEllipse(corpo, posicao.X - 7, posicao.Y - 7, 14, 14); graphics.DrawEllipse(contorno, posicao.X - 7, posicao.Y - 7, 14, 14); } }
        private static void MostrarEntradaInvalida(string mensagem, Control controle) { MessageBox.Show(mensagem, "Entrada invalida", MessageBoxButtons.OK, MessageBoxIcon.Warning); controle.Focus(); }
    }
}
