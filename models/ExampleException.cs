using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aulas_GFT.models
{
    public class ExampleException
    {

        public void metodo1()
        {
            try //o throw pegunta que pode tratar o erro || o catch captura o erro
            {
                metodo2();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro: {ex.Message}");
            }
        }

        public void metodo2()
        {
                metodo3();
        }

        public void metodo3()
        {
                metodo4();
        }

        public void metodo4()
        {
            throw new Exception("Ocorreu um erro na aplicação"); //lançar uma exceção personalizada e pergunta se tem como tratar o erro de baixo para cima
        }





    }
    
}