using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aulas_GFT.models
{
    public class Diretor : Professor
    {
         public override void Apresentar()
        {
           Console.WriteLine($"Olá, sou o Diretor {Nome}, tenho {Idade} anos, e ganho {Salario}");
        }
    }
}