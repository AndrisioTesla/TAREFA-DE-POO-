using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Universitario_6._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Console.WriteLine("Iniciando o Sistema Universitário...\n");

               
                UnidadeCurricular poo = new UnidadeCurricular("Programação Orientada a Objetos");

                Titular profTitular = new Titular("Msc. Ventura", "D001", "Informática");
                Assistente profAssistente = new Assistente("Eng. Joana Costa", "D002", "Informatica");
                Console.WriteLine($"Docente Titular: {profTitular.Nome} ({profTitular.Departamento})");
                Console.WriteLine($"Docente Assistente: {profAssistente.Nome} ({profAssistente.Departamento})\n");

              
                Estudante e1 = new Estudante("Matupa", "E001", 202301);
                
                e1.NotasObtidas.AddRange(new[] { 15.0, 18.0, 14.0 });

                Estudante e2 = new Estudante("Ancelmo", "E002", 202302);
                
                e2.NotasObtidas.AddRange(new[] { 10.0, 12.0, 11.0 });

                Estudante e3 = new Estudante("Carla Santos", "E003", 202303);
               
                e3.NotasObtidas.AddRange(new[] { 18.0, 19.0, 17.0 });

                Estudante e4 = new Estudante("Joana Almeida", "E004", 202304);
                
                e4.NotasObtidas.AddRange(new[] { 12.0, 15.0, 13.0 });

                
                poo.InscreverEstudante(e1);
                poo.InscreverEstudante(e2);
                poo.InscreverEstudante(e3);
                poo.InscreverEstudante(e4);

                
                poo.EmitirPauta();

                Console.WriteLine("Fim da execução do Sistema Universitário.");
            }
        }

    }
}
    

    

