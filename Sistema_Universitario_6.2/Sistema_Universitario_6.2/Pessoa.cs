using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Universitario_6._2
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public string ID { get; set; }

        protected Pessoa(string nome, string id)
        {
            Nome = nome;
            ID = id;
        }
    }
    public abstract class Docente : Pessoa
    {
        public string Departamento { get; set; }
        protected Docente(string nome, string id, string departamento) : base(nome, id)
        {
            Departamento = departamento;
        }
    }
}
