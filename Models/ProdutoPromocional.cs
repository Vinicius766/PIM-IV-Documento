using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM_Nutricao.Models
{
    public class ProdutoPromocional : Produto
    {
        public decimal PercentualDesconto { get; set; }

        public override decimal CalcularPrecoFinal()
        {
            return Preco - (Preco * PercentualDesconto / 100);
        }
    }
}

