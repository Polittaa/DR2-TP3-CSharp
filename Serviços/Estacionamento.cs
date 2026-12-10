using System.Collections.Generic;

namespace DR2_TP3
{
    public class Estacionamento
    {
        private Dictionary<int, Veiculo> vagasOcupadas =
            new Dictionary<int, Veiculo>();

        public void RegistrarEntrada(Veiculo veiculo, int numeroVaga)
        {
            if (vagasOcupadas.ContainsKey(numeroVaga))
            {
                throw new VagaIndisponivelException(
                    $"A vaga {numeroVaga} já está ocupada.");
            }

            vagasOcupadas.Add(numeroVaga, veiculo);
        }
    }
}