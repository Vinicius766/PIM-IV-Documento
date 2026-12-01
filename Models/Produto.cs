using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM_Nutricao.Models
{
    public class Produto
    {
        public int ProdutoId { get; set; }
        public string NomeProduto { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public string Categoria { get; set; }
        public int QtdEstoque { get; set; }
        public decimal Calorias { get; set; }
        public decimal Proteinas { get; set; }
        public decimal Carboidratos { get; set; }
        public decimal GordurasTotais { get; set; }

        // Imagem do produto (opcional). Armazenada em memória enquanto edita.
        public byte[] Imagem { get; set; }

        // Caminho relativo da imagem salva na pasta Web/imagens/
        public string ImagemUrl { get; set; }

        public virtual decimal CalcularPrecoFinal()
        {
            return Preco;
        }
    }
}