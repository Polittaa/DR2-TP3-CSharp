namespace DR2_TP3
{
    public class VeiculoMensalista : Veiculo
    {
        private decimal valorMensal;

        public VeiculoMensalista(string placa, string modelo,
            decimal valorMensal) : base(placa, modelo)
        {
            this.valorMensal = valorMensal;
        }

        public override decimal CalcularValorPago(int totalMinutos)
        {
            return valorMensal;
        }
    }
}