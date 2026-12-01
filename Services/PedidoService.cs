using PIM_Nutricao.Models;

namespace PIM_Nutricao.Services
{
    public class PedidoService
    {
        public decimal CalcularTotalPedido(Pedido pedido)
        {
            return pedido.CalcularValorTotal();
        }
    }
}
