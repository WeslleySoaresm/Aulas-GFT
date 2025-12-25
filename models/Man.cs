using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MeuAppConsole
{
    public class Man
    {

        //construtor sem parametros assim posso não passar obrigatoriamente o parametros
        public Man()
        {

        }

        // Construtor padrão assim facilito a construção
        public Man(string nome, string sobrenome, int idade) // Construtor com parâmetros || o que é parametros ? 
                                                             // São valores que você passa para o construtor quando cria um objeto da classe.
        {
            Nome = nome;
            SobreNome = sobrenome;
            Idade = idade;
        }

        // método desconstruir
        // Permite descontruir o objeto em suas partes componentes
        // Exemplo: var (nome, sobrenome, idade) = Man1;
        // Isso atribui os valores das propriedades Nome, SobreNome e Idade às variáveis nome, sobrenome e idade, respectivamente.
        // Útil para extrair rapidamente os valores das propriedades do objeto.
        public void Desconstruct(out string nome, out string sobrenome, out int idade)
        {
            nome = Nome;
            sobrenome = SobreNome;
            idade = Idade;
        }   

        // 1. O campo para nome deve ser 'string' e o de idade deve ser 'int'.
        // 2. Inicializei _nome = "" para resolver o aviso do compilador (CS8618).
        private string _nome;
        private int _idade;

        // A propriedade Nome agora aceita e retorna 'string'.
        public string Nome
        {
            get => _nome.ToUpper(); // Exemplo: Devolver o nome em maiúsculas.
            set
            {
                // Validação para strings.
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("O nome não pode ser vazio ou nulo.");
                }
                _nome = value;
            }
        }

        // método sobrenome
        public string SobreNome { get; set; }
        public string NomeCompleto => $"{Nome} {SobreNome}".ToUpper(); // SÓ PODEMOS LER ESSA PROPRIEDADE.

        // A propriedade Idade agora aceita e retorna 'int'.
        public int Idade

        {
            get => _idade;
            set
            {
                // Validação para números.
                if (value < 0)
                {
                    // 3. Corrigido o erro de digitação em 'ArgumentException'.
                    throw new ArgumentException("A idade não pode ser negativa.");
                }
                _idade = value;
            }
        }


  
        // Método para apresentar os dados.
        public virtual void Apresentar()
        {
            Console.WriteLine($"Nome: {Nome}, Idade: {Idade}");
        }

       



    }
}