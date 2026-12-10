namespace DR2_TP3
{
    public class Reserva : IMonitoravel
    {
        public string Placa { get; set; }

        public Reserva(string placa)
        {
            Placa = placa;
        }

        public string ObterStatus()
        {
            return $"Reserva ativa para o veículo de placa {Placa}";
        }
    }
}