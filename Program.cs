using System;
using MeuAppConsole;
using MeuAppConsole.models;
using System.Globalization;
using Aulas_GFT.models;
using Aulas_Aulas_GFT;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using System.ComponentModel.Design;
using System.Net.WebSockets;
using System.ComponentModel.Design.Serialization;
using Aulas_GFT.Interfaces;

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR"); // Formato brasileiro 

// Criando um objeto pessoa como parametros
Man Man1 = new Man(nome: "Weslley", sobrenome: "Soares", idade: 30);

// Criando outro || objeto pessoa
Man Man2 = new Man(nome: "João", sobrenome: "Silva", idade: 25);

// Testando a classe Course   ||  Adicionar aluno no curso
Course tecnologia = new Course();
tecnologia.Name = "Curso de C#";
tecnologia.students = new List<Man>();

         

// Adicionando o aluno Man1 ao curso de tecnologia || Adicionar aluno man2 n curso de  technologia
tecnologia.AddStudent(Man1);
tecnologia.AddStudent(Man2);

// Listar alunos
tecnologia.ListStudents();




Console.WriteLine($"valor monetario do curso: {tecnologia.ValorMonetario:C}");


// Lendo arquivo com ReadAllLines que ler todas as linhas do arquivo
//usando um array de string
try
{

    string[] linha = File.ReadAllLines("Arquivos/arquivoLeitura.txt");

    Console.WriteLine($"Linhas do arquivo: {linha.Length}"); //mostra a quantidade de linhas do arquivo

    // Percorrendo o array de string com foreach
    //mostra cada linha do arquivo

    foreach (string linhaArquivo in linha)
    {
        Console.WriteLine(linhaArquivo); //mostra cada linha do arquivo
    }

}catch (Exception ex)
{
    Console.WriteLine($"Ocorreu um erro ao ler o arquivo: {ex.Message}");
}


// Testando a classe Exception
new ExampleException().metodo1();


//Falando sobre filas e pilhas
//Fila - FIFO (First In, First Out) - Primeiro a entrar, primeiro a sair

Queue<int> fila = new Queue<int>();  //criando uma fila de inteiros
fila.Enqueue(1); // Adiciona o elemento 1 na fila
fila.Enqueue(2); // Adiciona o elemento 2 na fila
fila.Enqueue(3); // Adiciona o elemento 3 na fila       
fila.Enqueue(4); // Adiciona o elemento 4 na fila
fila.Enqueue(5); // Adiciona o elemento 5 na fila
fila.Enqueue(6); // Adiciona o elemento 6 na fila
fila.Enqueue(7); // Adiciona o elemento 7 na fila
fila.Enqueue(8); // Adiciona o elemento 8 na fila
fila.Enqueue(9); // Adiciona o elemento 9 na fila
fila.Enqueue(10); // Adiciona o elemento 10 na fila

foreach (int item in fila) //percorrendo a fila
{
    Console.WriteLine($"Elemento da fila: {item}"); //mostra cada elemento da fila
}

// Removendo elementos da fila
int elementoRemovido = fila.Dequeue(); //remove o primeiro elemento da fila
Console.WriteLine($"Elemento removido: {elementoRemovido}"); //mostra o elemento removido
fila.Enqueue(11); // Adiciona o elemento 11 na fila || mais sempre vai ser o ultimo a sair


foreach (int item in fila) //percorrendo a fila depois de remover um elemento
{
    Console.WriteLine($"Elemento da fila: {item}"); //mostra cada elemento da fila
}


Console.WriteLine($"Texto separador ------------------pilha------------------");


Stack<int> pilha = new Stack<int>(); //criando uma pilha de inteiros
pilha.Push(1); // Adiciona o elemento 1 na pilha
pilha.Push(2); // Adiciona o elemento 2 na pilha
pilha.Push(3); // Adiciona o elemento 3 na pilha
pilha.Push(4); // Adiciona o elemento 4 na pilha
pilha.Push(5); // Adiciona o elemento 5 na pilha
pilha.Push(6); // Adiciona o elemento 6 na pilha
pilha.Push(7); // Adiciona o elemento 7 na pilha    
pilha.Push(8); // Adiciona o elemento 8 na pilha
pilha.Push(9); // Adiciona o elemento 9 na pilha
pilha.Push(10); // Adiciona o elemento 10 na pilha  

foreach (int item in pilha) //percorrendo a pilha
{
    Console.WriteLine($"Elemento da pilha: {item}"); //mostra cada elemento da pilha
}

// Removendo elementos da pilha
int elementoRemovidoPilha = pilha.Pop(); //remove o primeiro elemento da pilha

Console.WriteLine($"------------------pilha------------------");

Console.WriteLine($"Elemento removido da pilha: {elementoRemovidoPilha}"); //mostra o elemento removido


pilha.Push(11); // Adiciona o elemento 11 na pilha || mais sempre vai ser o ultimo a sair

foreach (int item in pilha) //percorrendo a pilha depois de remover um elemento
{
    Console.WriteLine($"Elemento da pilha: {item}"); //mostra cada elemento da pilha
}



Console.WriteLine($"Texto separador ------------------Dicionario------------------  ");
//Dicionario - coleção de chave/valor
Dictionary<string, string> dicionario = new Dictionary<string, string>(); //criando um dicionario de string
dicionario.Add("nome", "Weslley"); // Adiciona o elemento nome no dicionario
dicionario.Add("sobrenome", "Soares"); // Adiciona o elemento sobrenome no dicionario
dicionario.Add("idade", "30"); // Adiciona o elemento idade no dicionario
dicionario.Add("cidade", "São Paulo"); // Adiciona o elemento cidade no dicionario
dicionario.Add("estado", "SP"); // Adiciona o elemento estado no dicionario
dicionario.Add("pais", "Brasil"); // Adiciona o elemento pais no dicionario     
dicionario["nome"] = "João"; // Altera o elemento nome no dicionario
dicionario["idade"] = "25"; // Altera o elemento idade no dicionario
dicionario.Remove("estado"); // Remove o elemento estado do dicionario


foreach (KeyValuePair<string, string> item in dicionario) //percorrendo o dicionario
{
    Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}"); //mostra cada elemento do dicionario
}               

Console.WriteLine($"Texto separador ------------------HashSet------------------  ");
//HashSet - coleção de elementos únicos
HashSet<int> conjunto = new HashSet<int>(); //criando um conjunto de inteiros
conjunto.Add(1); // Adiciona o elemento 1 no conjunto
conjunto.Add(2); // Adiciona o elemento 2 no conjunto
conjunto.Add(3); // Adiciona o elemento 3 no conjunto
conjunto.Add(4); // Adiciona o elemento 4 no conjunto                   

conjunto.Add(5); // Adiciona o elemento 5 no conjunto
conjunto.Add(6); // Adiciona o elemento 6 no conjunto
conjunto.Add(7); // Adiciona o elemento 7 no conjunto
conjunto.Add(8); // Adiciona o elemento 8 no conjunto
conjunto.Add(9); // Adiciona o elemento 9 no conjunto
conjunto.Add(10); // Adiciona o elemento 10 no conjunto     
conjunto.Add(10); // Adiciona o elemento 10 no conjunto || não vai adicionar pois já existe no conjunto         
conjunto.Remove(5); // Remove o elemento 5 do conjunto      
conjunto.Remove(15); // Remove o elemento 15 do conjunto || não vai remover pois não existe no conjunto

foreach (int item in conjunto) //percorrendo o conjunto
{
    Console.WriteLine($"Elemento do conjunto: {item}"); //mostra cada elemento do conjunto
}

Console.WriteLine($"Texto separador ------------------tuplas------------------  ");
//Tuplas - coleção de elementos que podem ser de tipos diferentes
var tupla = Tuple.Create(1, "Weslley", 30, "São Paulo"); //criando uma tupla com 4 elementos de tipos diferentes    
Console.WriteLine($"Elemento 1: {tupla.Item1}, Elemento 2: {tupla.Item2}, Elemento 3: {tupla.Item3}, Elemento 4: {tupla.Item4}"); //mostra cada elemento da tupla

var tupla2 = (Id: 1, Nome: "João", Idade: 25, Cidade: "Rio de Janeiro"); //criando uma tupla com 4 elementos de tipos diferentes com nomes
Console.WriteLine($"Elemento 1: {tupla2.Id}, Elemento 2: {tupla2.Nome}, Elemento 3: {tupla2.Idade}, Elemento 4: {tupla2.Cidade}"); //mostra cada elemento da tupla  
Console.WriteLine($"\nTexto separador ------------------Lendo arquivo com a classe LeituraArquivo------------------  ");
//Lendo arquivo com a classe LeituraArquivo
LeituraArquivo arquivo = new LeituraArquivo(); //criando um objeto da classe LeituraArquivo
var (Sucesso, Linhas, QuantidadeLinhas) = arquivo.LerArquivo(); //chamando o método LerArquivo e desestruturando a tupla retornada

// Verificando se a leitura foi bem sucedida
if (Sucesso)
{
    Console.WriteLine($"Arquivo lido com sucesso! Quantidade de linhas: {QuantidadeLinhas}");
    foreach (var linha in Linhas)
    {
        Console.WriteLine(linha);
    }
}
else
{
    Console.WriteLine("Falha ao ler o arquivo.");
}


// descontruindo o objeto Man1 em suas partes componentes

Man p1 = new Man(nome: "Weslley", sobrenome: "Soares", idade: 30);
p1.Desconstruct(out string nome, out string sobrenome, out int idade); //descontruindo o objeto p1 em suas partes componentes
Console.WriteLine($"Nome: {nome}, Sobrenome: {sobrenome}, Idade: {idade}"); //mostra cada parte do objeto p1
Console.WriteLine($"{p1}");

// if ternario
string mensagem = (p1.Idade >= 18) ? "Maior de idade" : "Menor de idade"; //se a idade for maior ou igual a 18, a mensagem será "Maior de idade", caso contrário, será "Menor de idade"
Console.WriteLine(mensagem);    
// operad  or null coalescing
string nomeUsuario = null;
string nomeExibicao = nomeUsuario ?? "Usuário não informado"; //se o nomeUsuario for nulo, a nomeExibicao será "Usuário não informado"
Console.WriteLine(nomeExibicao);    
// operador null coalescing assignment
string nomeUsuario2 = null;
nomeUsuario2 ??= "Usuário não informado"; //se o nomeUsuario2 for nulo, ele receberá o valor "Usuário não informado"
Console.WriteLine(nomeUsuario2);    
// interpolação de strings
string nomeCompleto = $"{p1.Nome} {p1.SobreNome}"; //interpolação de strings para mostrar o nome completo do objeto p1
Console.WriteLine(nomeCompleto);
//verificando se o nome é nulo ou vazio
if (string.IsNullOrWhiteSpace(p1.Nome))
{
    Console.WriteLine("Nome não informado");
}
else
{
    Console.WriteLine($"Nome informado: {p1.Nome}");
}







//Intanciando algumas vendas
DateTime dataAtual = DateTime.Now;

List<Venda> listaVendas = new List<Venda>();

Venda v1 = new Venda(1, "Camisa", 20M, dataAtual);
Venda v2 = new Venda(2, "Calça", 200.0M, dataAtual);


listaVendas.Add(v1);
listaVendas.Add(v2);


string serializado = JsonConvert.SerializeObject(listaVendas, Formatting.Indented);

File.WriteAllText("Arquivos/vendas.json", serializado);
System.Console.WriteLine(serializado);


//Deserializando o arquivo JSON

string conteudoArquivo = File.ReadAllText("Arquivos/vendas.json");

List<Venda> listaVeda = JsonConvert.DeserializeObject<List<Venda>>(conteudoArquivo);

foreach (Venda venda in listaVeda)
{
    Console.WriteLine($"id: {venda.Id}, Produto: {venda.Produto}, " +
                        $"Preço: {venda.Preco}, Data: {venda.DataVenda.ToString("dd/MM/yy  HH:mm")}");

}


//Encapsulamento
//Intaciando uma conta corrente
ContaCorrente c1 = new ContaCorrente(123, 1000);
c1.ExibirSaldo();
c1.Sacar(500);
c1.ExibirSaldo();




//Herança

Aluno a1 = new Aluno(nome: "weslley", sobrenome: "Soares", idade: 31);

a1.Nome = "weslley Soares";
a1.Idade = 31;
a1.Nota = 7;
a1.Apresentar();

// Polimorfismo 

Professor prof = new Professor();

prof.Nome = "weslley Soares";
prof.Idade = 31;
prof.Salario = 1000;
prof.Apresentar();


Corrente c = new Corrente();

c.Creditar(500);
c.ExibirSaldo();



//CLASS OBJECT E SOBREESCREVENDO O MÉTADO TOSTRING()

Computador computador = new Computador();

Console.WriteLine($"{computador.ToString()}");




ICalculadora cacl = new Calculadora();

Console.WriteLine(cacl.Dividir(10, 2));