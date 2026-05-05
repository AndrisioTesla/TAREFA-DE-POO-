using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarefa_Exerc_6._1
{
    public class Veiculo
    {
        private string matricula;
        private string marca;
        private string modelo;
        private int anoFabricacao;
        private double quilometragem;

        public string Matricula { get { return matricula; } set { matricula = value; } }
        public string Marca { get { return marca; } set { marca = value; } }
        public string Modelo { get { return modelo; } set { modelo = value; } }
        public int AnoFabricacao { get { return anoFabricacao; } set { anoFabricacao = value; } }
        public double Quilometragem
        {
            get { return quilometragem; }
            set { if (value >= 0) quilometragem = value; }
        }

        public Veiculo() { }

        public Veiculo(string matricula, string marca, string modelo, int anoFabricacao, double quilometragem)
        {
            this.Matricula = matricula;
            this.Marca = marca;
            this.Modelo = modelo;
            this.AnoFabricacao = anoFabricacao;
            this.Quilometragem = quilometragem;
        }

        public void ActualizarQuilometragem(double kmPercorridos)
        {
            if (kmPercorridos > 0)
            {
                this.quilometragem += kmPercorridos;
                Console.WriteLine($"\n[SUCESSO] Quilometragem atualizada. Novo total: {this.quilometragem} km.");
            }
            else
            {
                Console.WriteLine("\n[ERRO] Os quilómetros percorridos devem ser positivos.");
            }
        }

        public void ApresentarDados()
        {
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine($"Matrícula: {Matricula}");
            Console.WriteLine($"Marca    : {Marca}");
            Console.WriteLine($"Modelo   : {Modelo}");
            Console.WriteLine($"Ano      : {AnoFabricacao}");
            Console.WriteLine($"KM Atual : {Quilometragem:F1} km");
            Console.WriteLine("-------------------------------------------");
        }

    }
}   
