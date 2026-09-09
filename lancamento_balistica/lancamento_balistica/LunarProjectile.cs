using System;

namespace lancamento_balistica
{
    public sealed class LunarProjectile
    {
        public LunarProjectile(double velocidadeInicialX, double velocidadeInicialY, double gravidade)
        {
            ValidatePositiveFinite(velocidadeInicialX, "velocidadeInicialX");
            ValidatePositiveFinite(velocidadeInicialY, "velocidadeInicialY");
            ValidatePositiveFinite(gravidade, "gravidade");
            VelocidadeInicialX = velocidadeInicialX;
            VelocidadeInicialY = velocidadeInicialY;
            Gravidade = gravidade;
            if (double.IsInfinity(TempoDeVoo()) || double.IsInfinity(AlturaMaxima()) || double.IsInfinity(AlcanceMaximo()))
                throw new ArgumentOutOfRangeException("gravidade", "Os parametros produzem medidas fora do limite numerico.");
        }

        public double VelocidadeInicialX { get; private set; }
        public double VelocidadeInicialY { get; private set; }
        public double Gravidade { get; private set; }
        public double PosicaoX(double tempo) { return VelocidadeInicialX * tempo; }
        public double PosicaoY(double tempo) { return (VelocidadeInicialY * tempo) - (0.5 * Gravidade * tempo * tempo); }
        public double TempoDeVoo() { return (2.0 * VelocidadeInicialY) / Gravidade; }
        public double AlturaMaxima() { return (VelocidadeInicialY * VelocidadeInicialY) / (2.0 * Gravidade); }
        public double AlcanceMaximo() { return VelocidadeInicialX * TempoDeVoo(); }

        private static void ValidatePositiveFinite(double value, string parameterName)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0.0)
                throw new ArgumentOutOfRangeException(parameterName, "O valor deve ser finito e positivo.");
        }
    }
}
