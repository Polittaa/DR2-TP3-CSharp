using System;

namespace DR2_TP3
{
    public class VeiculoAvulso : Veiculo
    {
        private decimal valorPorHora;

        public VeiculoAvulso(string placa, string modelo,
            decimal valorPorHora) : base(placa, modelo)
        {
            this.valorPorHora = valorPorHora;
        }

        public override decimal CalcularValorPago(int totalMinutos)
        {
            decimal horas = Math.Ceiling(totalMinutos / 60m);
            return horas * valorPorHora;
        }
    }
}