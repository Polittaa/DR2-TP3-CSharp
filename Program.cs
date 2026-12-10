using System;
using System.Collections.Generic;

namespace DR2_TP3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Exercicio 1
            Console.WriteLine("=== EXERCICIO 1 ===");

            VeiculoAvulso veiculo1 =
                new VeiculoAvulso("ABC1234", "Gol", 10m);

            VeiculoAvulso veiculo2 =
                new VeiculoAvulso("DEF5678", "Onix", 10m);

            Console.WriteLine($"Veículo: {veiculo1.Modelo}");
            Console.WriteLine($"Valor devido: R$ {veiculo1.CalcularValorPago(90):F2}");

            Console.WriteLine();

            Console.WriteLine($"Veículo: {veiculo2.Modelo}");
            Console.WriteLine($"Valor devido: R$ {veiculo2.CalcularValorPago(150):F2}");

            // Exercicios 2 e 3
            Console.WriteLine();
            Console.WriteLine("=== EXERCICIOS 2 E 3 ===");

            List<Veiculo> veiculos = new List<Veiculo>
            {
                new VeiculoAvulso("ABC1234", "Gol", 10m),
                new VeiculoAvulso("DEF5678", "Onix", 10m),
                new VeiculoAvulso("GHI9012", "Polo", 10m),
                new VeiculoMensalista("JKL3456", "Civic", 200m),
                new VeiculoMensalista("MNO7890", "Corolla", 250m)
            };

            decimal receitaTotal = 0m;

            foreach (Veiculo veiculo in veiculos)
            {
                decimal valor = veiculo.CalcularValorPago(90);
                receitaTotal += valor;

                Console.WriteLine($"{veiculo.Modelo} - R$ {valor:F2}");
            }

            Console.WriteLine();
            Console.WriteLine($"Receita total: R$ {receitaTotal:F2}");

            // Exercicio 4
            Console.WriteLine();
            Console.WriteLine("=== EXERCICIO 4 ===");

            Reserva reserva = new Reserva("XYZ1234");

            VerificarStatus(veiculo1);
            VerificarStatus(reserva);
            VerificarStatus("Objeto de teste");

            // Exercicio 5
            Console.WriteLine();
            Console.WriteLine("=== EXERCICIO 5 ===");

            veiculos.Sort((a, b) =>
                b.CalcularValorPago(90).CompareTo(a.CalcularValorPago(90)));

            Console.WriteLine("Veículos ordenados por valor pago:");

            foreach (Veiculo veiculo in veiculos)
            {
                Console.WriteLine($"{veiculo.Modelo} - R$ {veiculo.CalcularValorPago(90):F2}");
            }

            Veiculo? encontrado =
                veiculos.Find(v => v.CalcularValorPago(90) > 100m);

            Console.WriteLine();

            if (encontrado != null)
            {
                Console.WriteLine($"Primeiro veículo com valor acima de R$ 100: {encontrado.Modelo}");
            }
            else
            {
                Console.WriteLine("Nenhum veículo encontrado.");
            }

            // Exercicio 6
            Console.WriteLine();
            Console.WriteLine("=== EXERCICIO 6 ===");

            Portaria portaria = new Portaria();

            portaria.MonitorarVeiculo(veiculo1);
            portaria.MonitorarVeiculo(veiculo2);

            veiculo1.RegistrarSaida(90);
            veiculo2.RegistrarSaida(150);

            // Exercicio 7
            Console.WriteLine();
            Console.WriteLine("=== EXERCICIO 7 ===");

            Func<Veiculo, bool> criterio = v =>
                v is VeiculoAvulso && v.CalcularValorPago(90) > 15m;

            Action<string> log = mensagem =>
                Console.WriteLine($"[LOG] {mensagem}");

            log("Iniciando filtragem de veículos.");

            List<Veiculo> filtrados = FiltrarVeiculos(veiculos, criterio);

            log($"Filtragem concluída: {filtrados.Count} veículos encontrados.");

            foreach (Veiculo veiculo in filtrados)
            {
                Console.WriteLine($"{veiculo.Modelo} - R$ {veiculo.CalcularValorPago(90):F2}");
            }

            veiculo1.SaidaRegistrada += v =>
                log($"Saída registrada para a placa {v.Placa}.");

            veiculo1.RegistrarSaida(90);

            // Exercicio 8
            Console.WriteLine();
            Console.WriteLine("=== EXERCICIO 8 ===");

            Estacionamento estacionamento = new Estacionamento();

            try
            {
                estacionamento.RegistrarEntrada(veiculo1, 1);
                Console.WriteLine($"Entrada registrada: {veiculo1.Placa} - Vaga 1");

                estacionamento.RegistrarEntrada(veiculo2, 1);
                Console.WriteLine($"Entrada registrada: {veiculo2.Placa} - Vaga 1");
            }
            catch (VagaIndisponivelException ex)
            {
                Console.WriteLine($"Não foi possível registrar a entrada: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Tentativa de registro concluída.");
            }

            // Exercicio 9
            Console.WriteLine();
            Console.WriteLine("=== EXERCICIO 9 ===");

            string[] entradas = { "120", "abc", "", "-1" };

            foreach (string entrada in entradas)
            {
                if (TentarConverterMinutos(entrada, out int minutos))
                {
                    Console.WriteLine($"Entrada '{entrada}': {minutos} minutos.");
                }
                else
                {
                    Console.WriteLine($"Entrada '{entrada}': valor inválido.");
                }
            }

            // Exercicio 10
            Console.WriteLine();
            Console.WriteLine("=== EXERCICIO 10 ===");

            bool[,] vagas =
            {
                { true, false, true, false, true },
                { false, true, false, false, true },
                { true, true, false, true, false }
            };

            for (int andar = 0; andar < vagas.GetLength(0); andar++)
            {
                int ocupadas = 0;

                for (int vaga = 0; vaga < vagas.GetLength(1); vaga++)
                {
                    if (vagas[andar, vaga])
                    {
                        ocupadas++;
                    }
                }

                Console.WriteLine($"Andar {andar + 1}: {ocupadas} vagas ocupadas.");
            }

            Console.WriteLine($"Total geral: {ContarVagasOcupadas(vagas)} vagas ocupadas.");

            // Exercicio 11
            Console.WriteLine();
            Console.WriteLine("=== EXERCICIO 11 ===");

            PosicaoVaga posicao = new PosicaoVaga(2, 4);

            Console.WriteLine($"Andar: {posicao.Andar}");
            Console.WriteLine($"Número da vaga: {posicao.NumeroVaga}");
        }

        static void VerificarStatus(object objeto)
        {
            if (objeto is IMonitoravel)
            {
                IMonitoravel monitoravel = (objeto as IMonitoravel)!;
                Console.WriteLine(monitoravel.ObterStatus());
            }
            else
            {
                Console.WriteLine("O objeto não é monitorável.");
            }
        }

        static List<Veiculo> FiltrarVeiculos(
            List<Veiculo> veiculos, Func<Veiculo, bool> criterio)
        {
            List<Veiculo> resultado = new List<Veiculo>();

            foreach (Veiculo veiculo in veiculos)
            {
                if (criterio(veiculo))
                {
                    resultado.Add(veiculo);
                }
            }

            return resultado;
        }

        static bool TentarConverterMinutos(string texto, out int minutos)
        {
            if (int.TryParse(texto, out minutos) && minutos >= 0)
            {
                return true;
            }

            minutos = 0;
            return false;
        }

        static int ContarVagasOcupadas(bool[,] vagas)
        {
            int total = 0;

            for (int andar = 0; andar < vagas.GetLength(0); andar++)
            {
                for (int vaga = 0; vaga < vagas.GetLength(1); vaga++)
                {
                    if (vagas[andar, vaga])
                    {
                        total++;
                    }
                }
            }

            return total;
        }
    }
}