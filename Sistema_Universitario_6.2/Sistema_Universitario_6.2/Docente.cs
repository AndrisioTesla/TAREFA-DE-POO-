using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Universitario_6._2
{
    public class Titular : Docente
    {
        public Titular(string nome, string id, string departamento) : base(nome, id, departamento) { }
    }
    
      

        public class Assistente : Docente
        {
            public Assistente(string nome, string id, string departamento) : base(nome, id, departamento) { }
        }

        public class Estudante : Pessoa
        {
            public int NumeroMatricula { get; set; }
            public List<double> NotasObtidas { get; set; } = new List<double>();

            public Estudante(string nome, string id, int numeroMatricula) : base(nome, id)
            {
                NumeroMatricula = numeroMatricula;
            }
        }
    
}
