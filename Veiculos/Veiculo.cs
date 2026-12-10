using System;

namespace DR2_TP3
{
    public abstract class Veiculo : IMonitoravel
    {
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public decimal ValorPago { get; private set; }

        public event Action<Veiculo>? SaidaRegistrada;

        public Veiculo(string placa, string modelo)
        {
            Placa = placa;
            Modelo = modelo;
        }

        public abstract decimal CalcularValorPago(int totalMinutos);

        public string ObterStatus()
        {
            return $"Veículo cadastrado: {Modelo} - Placa: {Placa}";
        }

        public void RegistrarSaida(int totalMinutos)
        {
            ValorPago = CalcularValorPago(totalMinutos);
            SaidaRegistrada?.Invoke(this);
        }
    }
}