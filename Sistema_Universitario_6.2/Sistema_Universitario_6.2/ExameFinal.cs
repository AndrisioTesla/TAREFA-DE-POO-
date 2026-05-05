using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Universitario_6._2
{
    internal class ExameFinal: Avalicao
    {
        public ExameFinal(double ponderacao) : base("Exame Final", ponderacao) { }
        public override double ProcessarNota(double notaBruta) => notaBruta * Ponderacao;
    }
}
