using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MeuAppConsole;

namespace Aulas_GFT.models
{
    public class Professor : Man
    {


            //construtor sem parametros
    public Professor()
    {
      
    }

    //Construtor com parametros
    public Professor(string nome, string sobrenome, int idade) : base(nome, sobrenome, idade)
    {

    }
        public decimal Salario { get; set; }

        public override void Apresentar()
        {
           Console.WriteLine($"Olá, sou o Professor {Nome}, tenho {Idade} anos, e ganho {Salario}");
        }
    }


     
}