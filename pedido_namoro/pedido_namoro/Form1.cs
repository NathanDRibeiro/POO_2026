using System;
using System.Drawing;
using System.Windows.Forms;

namespace pedido_namoro
{
    public partial class Form1 : Form
    {
        private const int MargemDaBorda = 18;
        private const int MargemDoCursor = 55;
        private const int TentativasAleatorias = 60;
        private readonly Random geradorAleatorio = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonSim_Click(object sender, EventArgs e)
        {
            MostrarConfirmacaoPositiva();
        }

        private void buttonNao_MouseEnter(object sender, EventArgs e)
        {
            ReposicionarBotaoNao();
        }

        private void buttonNao_MouseMove(object sender, MouseEventArgs e)
        {
            ReposicionarBotaoNao();
        }

        private void MostrarConfirmacaoPositiva()
        {
            MessageBox.Show("Sim! Eu sabia que voce aceitaria!", "Pedido de namoro", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ReposicionarBotaoNao()
        {
            Point posicaoDoCursor = PointToClient(Cursor.Position);
            int tentativa;
            for (tentativa = 0; tentativa < TentativasAleatorias; tentativa++)
            {
                Rectangle candidata = CriarCandidataAleatoria();
                if (PosicaoPermitida(candidata, posicaoDoCursor))
                {
                    buttonNao.Location = candidata.Location;
                    return;
                }
            }

            Rectangle encontrada;
            if (EncontrarPorVarredura(posicaoDoCursor, out encontrada)) buttonNao.Location = encontrada.Location;
        }

        private Rectangle CriarCandidataAleatoria()
        {
            int maximoX = ClientSize.Width - buttonNao.Width - MargemDaBorda;
            int maximoY = ClientSize.Height - buttonNao.Height - MargemDaBorda;
            if (maximoX < MargemDaBorda || maximoY < MargemDaBorda) return Rectangle.Empty;
            return new Rectangle(geradorAleatorio.Next(MargemDaBorda, maximoX + 1), geradorAleatorio.Next(MargemDaBorda, maximoY + 1), buttonNao.Width, buttonNao.Height);
        }

        private bool EncontrarPorVarredura(Point posicaoDoCursor, out Rectangle encontrada)
        {
            int maximoX = ClientSize.Width - buttonNao.Width - MargemDaBorda;
            int maximoY = ClientSize.Height - buttonNao.Height - MargemDaBorda;
            int x;
            int y;
            for (y = MargemDaBorda; y <= maximoY; y += 4)
            {
                for (x = MargemDaBorda; x <= maximoX; x += 4)
                {
                    Rectangle candidata = new Rectangle(x, y, buttonNao.Width, buttonNao.Height);
                    if (PosicaoPermitida(candidata, posicaoDoCursor)) { encontrada = candidata; return true; }
                }
            }
            encontrada = Rectangle.Empty;
            return false;
        }

        private bool PosicaoPermitida(Rectangle candidata, Point posicaoDoCursor)
        {
            if (candidata.IsEmpty) return false;
            Rectangle areaDoCursor = new Rectangle(posicaoDoCursor.X - MargemDoCursor, posicaoDoCursor.Y - MargemDoCursor, MargemDoCursor * 2, MargemDoCursor * 2);
            return !candidata.IntersectsWith(areaDoCursor)
                && !candidata.IntersectsWith(labelTitulo.Bounds)
                && !candidata.IntersectsWith(buttonSim.Bounds);
        }
    }
}
