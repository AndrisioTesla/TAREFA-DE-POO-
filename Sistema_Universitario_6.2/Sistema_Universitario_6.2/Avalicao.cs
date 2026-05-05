using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Universitario_6._2
{
    public abstract class Avalicao
    {
        public string Nome { get; set; }
        public double Ponderacao { get; set; } 
        protected Avalicao(string nome, double ponderacao)
        {
            Nome = nome;
            Ponderacao = ponderacao;
        }
        public abstract double ProcessarNota(double notaBruta);
    }
}
