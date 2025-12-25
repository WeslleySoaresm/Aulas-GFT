using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Aulas_Aulas_GFT
{
    public class Venda

    {

        public Venda(int Id, String Produto, Decimal Preco, DateTime dateTime)
        {
            this.Id = Id;
            this.Produto = Produto;
            this.Preco = Preco;
            this.DataVenda = DataVenda;
        }

        public int Id { get; set; }

        [JsonProperty("Nome_Produto")] //class para verififar se o atributo original está valido ou precisamos o atributo nestalinha. metedata um instrição a mais.
        public String Produto { get; set; }

        public Decimal Preco { get; set; }

        public DateTime DataVenda { get; set; } = DateTime.Now;
    }
}