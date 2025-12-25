using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MeuAppConsole;

namespace Aulas_GFT.models
{
    public class Aluno : Man
    {

        //construtor sem parametros
    public Aluno()
    {
      
    }

    //Construtor com parametros
    public Aluno(string nome, string sobrenome, int idade) : base(nome, sobrenome, idade)
    {

    }
        public double Nota { get; set; }

        //Sobrescrevendo o métado apresentar utilizando o override
        public override void Apresentar()
        {
          Console.WriteLine($"Olá, sou Aluno  e meu nome é: {Nome}, tenho {Idade} anos, com a nota {Nota}");
        }
    }
    

}