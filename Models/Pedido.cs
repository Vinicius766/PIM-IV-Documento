using System;
using System.Collections.Generic;

namespace PIM_Nutricao.Models
{
    public class Pedido
    {
        public int PedidoId { get; set; }
        public DateTime DataHora { get; set; }
        public string StatusPedido { get; set; }
        public string FormaPagamento { get; set; }
        public Cliente Cliente { get; set; }
        public List<ItemPedido> Itens { get; set; }

        public Pedido()
        {
            Itens = new List<ItemPedido>();
        }

        public decimal CalcularValorTotal()
        {
            decimal total = 0;

            foreach (ItemPedido item in Itens)
            {
                total += item.CalcularSubtotal();
            }

            return total;
        }
    }
}
