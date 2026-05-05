using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Universitario_6._2
{
    public class Teste: Avalicao
    {
        public Teste(double ponderacao) : base("Teste", ponderacao) { }
        public override double ProcessarNota(double notaBruta) => notaBruta * Ponderacao;

    }
}
