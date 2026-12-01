using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIM_Nutricao.Models
{
    public class ItemPedido
    {
        public int ItemId { get; set; }
        public Produto Produto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoNoMomento { get; set; }

        public decimal CalcularSubtotal()
        {
            return Quantidade * PrecoNoMomento;
        }
    }
}

