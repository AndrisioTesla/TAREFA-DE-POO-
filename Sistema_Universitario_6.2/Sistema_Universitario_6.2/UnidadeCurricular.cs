using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Universitario_6._2
{
    public class UnidadeCurricular : IAvaliavel
    {
        public string Nome { get; set; }

        public List<Estudante> EstudantesInscritos { get; set; } = new List<Estudante>();

        private List<Avalicao> estruturaAvaliacao = new List<Avalicao>();

        public UnidadeCurricular(string nome)
        {
            Nome = nome;
            estruturaAvaliacao.Add(new Teste(0.3));    
            estruturaAvaliacao.Add(new Projecto(0.3)); 
            estruturaAvaliacao.Add(new ExameFinal(0.4)); 
        }

        public void InscreverEstudante(Estudante e)
        {
            EstudantesInscritos.Add(e);
            Console.WriteLine($"Estudante {e.Nome} ({e.NumeroMatricula}) inscrito na UC {Nome}.");
        }

        public double CalcularNotaFinal() => 0.0;

        public double CalcularNotaEstudante(Estudante e)
        {
            double notaFinal = 0;
  
            for (int i = 0; i < estruturaAvaliacao.Count && i < e.NotasObtidas.Count; i++)
            {
                notaFinal += estruturaAvaliacao[i].ProcessarNota(e.NotasObtidas[i]);
            }
            return notaFinal;
        }

        public void EmitirPauta()
        {
            Console.WriteLine($"\n============================================================");
            Console.WriteLine($"          PAUTA FINAL - UNIDADE CURRICULAR: {Nome}          ");
            Console.WriteLine("============================================================");
            Console.WriteLine("{0,-10} {1,-25} {2,-15}", "Nº Matr.", "Nome do Estudante", "Nota Final");
            Console.WriteLine("------------------------------------------------------------");

            var listaOrdenada = EstudantesInscritos
                .Select(e => new { Estudante = e, Nota = CalcularNotaEstudante(e) })
                .OrderByDescending(x => x.Nota); 

            foreach (var item in listaOrdenada)
            {
                Console.WriteLine("{0,-10} {1,-25} {2,-15:F2}",
                    item.Estudante.NumeroMatricula,
                    item.Estudante.Nome,
                    item.Nota);
            }
            Console.WriteLine("============================================================\n");
        }

        public double ProcessarNota(double notaBruta)
        {
            throw new NotImplementedException();
        }
    }
}
