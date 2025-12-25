using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aulas_GFT.models
{

    // Classe para leitura de arquivo

    public class LeituraArquivo
    {
        // Método para ler o arquivo
        public (bool Sucesso, string[] Linhas, int QuantidadeLinhas) LerArquivo() // tupla com 3 valores 
        {

            try //tentar ler o arquivo
            {
                string[] linha = File.ReadAllLines("Arquivos/arquivoLeitura.txt");

                return (true, linha, linha.Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro ao ler o arquivo: {ex.Message}");
                return (false, new string[0], 0);
            }
        }
    }
}