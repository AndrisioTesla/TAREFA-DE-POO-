using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Universitario_6._2
{
    public class Projecto: Avalicao
    {
        public Projecto(double ponderacao) : base("Projecto", ponderacao) { }
        public override double ProcessarNota(double notaBruta) => notaBruta * Ponderacao;

    }

}
