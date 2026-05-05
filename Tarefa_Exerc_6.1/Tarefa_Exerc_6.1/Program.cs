using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarefa_Exerc_6._1
{
    internal class Program
    {
        static List<Veiculo> frota = new List<Veiculo>();
        static void Main(string[] args)
        {
            frota.Add(new Veiculo("AA-00-BB", "Toyota", "Corolla", 2022, 15000));
            frota.Add(new Veiculo("CC-11-DD", "Nambua", "Keweseke", 2026, 28000));

            bool sair = false;
            while (!sair)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
                Console.WriteLine("║        SISTEMA DE ALUGUER - GESTÃO DE FROTA              ║");
                Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
                Console.WriteLine("1. Registar Novo Veículo   ");
                Console.WriteLine("2. Listar Todos os Veículos  ");
                Console.WriteLine("3. Atualizar Quilometragem (Pós-Aluguer) ");
                Console.WriteLine("4. Pesquisar Veículo por Matrícula ");
                Console.WriteLine("0. Sair do Sistema");
                
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1": MenuRegistarVeiculo(); break;
                    case "2": MenuListarFrota(); break;
                    case "3": MenuAtualizarKM(); break;
                    case "4": MenuPesquisarVeiculo(); break;
                    case "0": sair = true; break;
                    default:
                        Console.WriteLine("\n[ERRO] Opção inválida! Pressione qualquer tecla...");
                        Console.ReadKey();
                        break;
                }
            }
            Console.WriteLine("\nObrigado por usar o Sistema de Gestão de Frota!\n");
        }

        static void MenuRegistarVeiculo()
        {
            Console.Clear();
            Console.WriteLine(">>> REGISTAR NOVO VEÍCULO <<<");

            Console.Write("Matrícula: ");
            string mat = Console.ReadLine();

            if (frota.Any(v => v.Matricula.Equals(mat, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("\n[ERRO] Já existe um veículo com esta matrícula.");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                return;
            }

            Console.Write("Marca: ");
            string marca = Console.ReadLine();

            Console.Write("Modelo: ");
            string modelo = Console.ReadLine();

            Console.Write("Ano de Fabricação: ");
            int ano = LerInteiro("Ano de Fabricação (ex: 2023): ", 1900, DateTime.Now.Year + 1);

            Console.Write("Quilometragem Inicial: ");
            double km = LerDouble("Quilometragem Inicial (ex: 15000.5): ", 0);

            frota.Add(new Veiculo(mat, marca, modelo, ano, km));
            Console.WriteLine("\n[SUCESSO] Veículo registado com sucesso!");
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
        static void MenuListarFrota()
        {
            Console.Clear();
            Console.WriteLine(">>> FROTA DE VEÍCULOS <<<");
            if (frota.Count == 0)
            {
                Console.WriteLine("A frota está vazia. Registe um veículo primeiro.");
            }
            else
            {
                foreach (var v in frota.OrderBy(v => v.Matricula))
                {
                    v.ApresentarDados();
                }
            }
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        static void MenuAtualizarKM()
        {
            Console.Clear();
            Console.WriteLine(">>> ATUALIZAR QUILOMETRAGEM <<<");
            Console.Write("Digite a matrícula do veículo para atualizar a KM: ");
            string mat = Console.ReadLine();

            var veiculo = frota.FirstOrDefault(v => v.Matricula.Equals(mat, StringComparison.OrdinalIgnoreCase));

            if (veiculo != null)
            {
                Console.WriteLine("\nDados Atuais do Veículo:");
                veiculo.ApresentarDados();

                double kmPercorridos = LerDouble("Quantos km foram percorridos no último aluguer? ", 0);
                veiculo.ActualizarQuilometragem(kmPercorridos);
            }
            else
            {
                Console.WriteLine("\n[ERRO] Veículo com matrícula '" + mat + "' não encontrado.");
            }
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        static void MenuPesquisarVeiculo()
        {
            Console.Clear();
            Console.WriteLine(">>> PESQUISAR VEÍCULO <<<");
            Console.Write("Digite a matrícula do veículo a pesquisar: ");
            string mat = Console.ReadLine();

            var veiculo = frota.FirstOrDefault(v => v.Matricula.Equals(mat, StringComparison.OrdinalIgnoreCase));

            if (veiculo != null)
            {
                Console.WriteLine("\nVeículo Encontrado:");
                veiculo.ApresentarDados();
            }
            else
            {
                Console.WriteLine("\n[ERRO] Veículo com matrícula '" + mat + "' não encontrado.");
            }
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
        static int LerInteiro(string mensagem, int min, int max)
        {
            int valor;
            while (true)
            {
                Console.Write(mensagem);
                if (int.TryParse(Console.ReadLine(), out valor) && valor >= min && valor <= max)
                {
                    return valor;
                }
                Console.WriteLine($"[ERRO] Entrada inválida. Por favor, insira um número inteiro entre {min} e {max}.");
            }
        }
        static double LerDouble(string mensagem, double min)
        {
            double valor;
            while (true)
            {
                Console.Write(mensagem);
                if (double.TryParse(Console.ReadLine(), out valor) && valor >= min)
                {
                    return valor;
                }
                Console.WriteLine($"[ERRO] Entrada inválida. Por favor, insira um número válido maior ou igual a {min}.");
            }
        }
    }



}
    

    




    

