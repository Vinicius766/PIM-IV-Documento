using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace PIM_Nutricao.Models
{
    // [DisplayName] = titulo da coluna na tabela
    // [Browsable(false)] = a coluna NAO aparece na tabela (mas o dado continua disponivel no codigo)
    // Esse arquivo define os modelos de dados relacionados a pedidos, incluindo o resumo do pedido (PedidoResumo) e os detalhes dos
    // itens do pedido (ItemPedidoDetalhe). O PedidoResumo contém informações resumidas sobre um pedido, como número
    // do pedido, cliente, itens pedidos, data, hora, valor total, status e forma de pagamento. Já o ItemPedidoDetalhe
    // representa uma linha da tabela de itens do pedido selecionado, contendo informações sobre o produto, quantidade, preço unitário e subtotal.
    public class PedidoResumo
    {
        [DisplayName("Nº Pedido")]
        public int PedidoId { get; set; }

        [DisplayName("Cliente")]
        public string Cliente { get; set; }

        [DisplayName("O que foi pedido")]
        public string ItensTexto { get; set; }

        [DisplayName("Data")]
        public string Data { get { return DataHora.ToString("dd/MM/yyyy"); } }

        [DisplayName("Hora")]
        public string Hora { get { return DataHora.ToString("HH:mm"); } }

        [DisplayName("Valor Total (R$)")]
        public decimal ValorTotal { get; set; }

        [DisplayName("Status")]
        public string StatusPedido { get; set; }

        [DisplayName("Pagamento")]
        public string FormaPagamento { get; set; }

        // Data/hora completa, ja convertida para o horario de Brasilia
        [Browsable(false)]
        public DateTime DataHora { get; set; }

        [Browsable(false)]
        public string ClienteCpf { get; set; }

        [Browsable(false)]
        public List<ItemPedidoDetalhe> Itens { get; set; }
    }

    // Uma linha da tabela "Itens do pedido selecionado"
    public class ItemPedidoDetalhe
    {
        [DisplayName("Produto")]
        public string NomeProduto { get; set; }

        [DisplayName("Quantidade")]
        public int Quantidade { get; set; }

        [DisplayName("Preço unitário (R$)")]
        public decimal PrecoNoMomento { get; set; }

        [DisplayName("Subtotal (R$)")]
        public decimal Subtotal { get; set; }
    }
}
