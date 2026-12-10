using System;

namespace DR2_TP3
{
    public class Portaria
    {
        public void MonitorarVeiculo(Veiculo veiculo)
        {
            veiculo.SaidaRegistrada += RegistrarLog;
        }

        private void RegistrarLog(Veiculo veiculo)
        {
            Console.WriteLine(
                $"Portaria: saída do veículo {veiculo.Placa} - " +
                $"Valor pago: R$ {veiculo.ValorPago:F2}");
        }
    }
}