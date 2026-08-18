
using System.ComponentModel;

namespace LojaBike
{
    class Bike
    {
        public string Modelo { get; set; } = string.Empty;
        public double Bateria { get; set;  }
        public double PesoCiclista { get; set; }
        public int RecargaMes { get; set; }
        public double CalcularAutonomia()
        {
            double autonomiaBase = Bateria / 15.0;
            bool pesoElevado = PesoCiclista > 90;
            return pesoElevado ? (autonomiaBase * 0.05) : autonomiaBase;
        }
        public double CalculaConsumoMensal()
        {
            double kmPorCarga = Bateria / 1000.0;
            return kmPorCarga * RecargaMes;

        }
        public double CalcularCustoMensal()
        {
            const double PRECO_KMH = 0.8;
            return CalculaConsumoMensal() * PRECO_KMH;
        }
        public bool ModeloEconomico()
        {
            return (CalculaConsumoMensal() < 15.00) || (CalcularAutonomia() > 40);
        }
    }
}
