using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using PIM_Nutricao.Models;

namespace PIM_Nutricao.Repositories
{
    public class PedidoRepository
    {
        private static readonly HttpClient http = new HttpClient();
        private const string BASE_URL = "http://localhost:5016";

        public int CadastrarPedido(Pedido pedido)
        {
            var json = JsonSerializer.Serialize(new
            {
                valor_total = pedido.CalcularValorTotal(),
                status_pedido = pedido.StatusPedido,
                forma_pagamento = pedido.FormaPagamento,
                fk_cliente_cpf = pedido.Cliente.CPF
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = http.PostAsync($"{BASE_URL}/pedidos", content).Result;
            response.EnsureSuccessStatusCode();

            var responseJson = response.Content.ReadAsStringAsync().Result;
            var result = JsonSerializer.Deserialize<PedidoJson>(responseJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            foreach (var item in pedido.Itens)
            {
                var itemJson = JsonSerializer.Serialize(new
                {
                    quantidade = item.Quantidade,
                    preco_no_momento = item.PrecoNoMomento,
                    fk_pedidos_id = result.PedidoId,
                    fk_produto_id = item.Produto.ProdutoId
                });
                var itemContent = new StringContent(itemJson, Encoding.UTF8, "application/json");
                http.PostAsync($"{BASE_URL}/itens", itemContent).Wait();
            }

            return result.PedidoId;
        }

        public void AtualizarStatusPedido(int pedidoId, string novoStatus)
        {
            var json = JsonSerializer.Serialize(new { status = novoStatus });
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            http.PutAsync($"{BASE_URL}/pedidos/{pedidoId}/status", content).Wait();
        }

        public List<PedidoResumo> ListarPedidosDados()
        {
            var response = http.GetAsync($"{BASE_URL}/pedidos/resumo").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var lista = JsonSerializer.Deserialize<List<PedidoJson>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var pedidos = new List<PedidoResumo>();
            foreach (var p in lista)
            {
                List<ItemPedidoDetalhe> itens = ObterItensDoPedido(p.PedidoId, p.FkClienteCpf);

                pedidos.Add(new PedidoResumo
                {
                    PedidoId = p.PedidoId,
                    Cliente = p.Cliente ?? p.FkClienteCpf,
                    ClienteCpf = p.FkClienteCpf,
                    DataHora = ParaHorarioDeBrasilia(p.DataHora),
                    ValorTotal = p.ValorTotal,
                    StatusPedido = p.StatusPedido,
                    FormaPagamento = p.FormaPagamento,
                    Itens = itens,
                    ItensTexto = MontarTextoItens(itens)
                });
            }

            // Mais recentes primeiro
            pedidos.Sort((a, b) => b.DataHora.CompareTo(a.DataHora));
            return pedidos;
        }

        // ─────────────────────────────────────────────────────────
        // DATA / HORA
        // O banco (Supabase) guarda a hora em UTC (horario de Londres),
        // que e 3 horas a frente de Brasilia. Por isso um pedido feito
        // 05/11 as 23:24 aparecia como 06/11 as 02:24.
        // Aqui convertemos para o horario de Brasilia antes de mostrar.
        // ─────────────────────────────────────────────────────────
        private static DateTime ParaHorarioDeBrasilia(DateTime data)
        {
            // Se o JSON ja veio com fuso (ex: -03:00), o .NET ja converteu: nao mexe.
            if (data.Kind == DateTimeKind.Local) return data;

            DateTime utc = DateTime.SpecifyKind(data, DateTimeKind.Utc);
            try
            {
                TimeZoneInfo brasilia = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
                return TimeZoneInfo.ConvertTimeFromUtc(utc, brasilia);
            }
            catch (TimeZoneNotFoundException)
            {
                return utc.ToLocalTime();
            }
        }

        // ─────────────────────────────────────────────────────────
        // ITENS DO PEDIDO (o que foi pedido)
        // Os itens de um pedido nao mudam depois de salvo, entao
        // guardamos em memoria (cache) para nao buscar de novo
        // a cada 5 segundos.
        // ─────────────────────────────────────────────────────────
        private readonly Dictionary<int, List<ItemPedidoDetalhe>> cacheItens =
            new Dictionary<int, List<ItemPedidoDetalhe>>();

        public void LimparCacheItens()
        {
            cacheItens.Clear();
        }

        private List<ItemPedidoDetalhe> ObterItensDoPedido(int pedidoId, string cpf)
        {
            List<ItemPedidoDetalhe> itens;
            if (cacheItens.TryGetValue(pedidoId, out itens)) return itens;

            try
            {
                // A API so devolve o detalhe se mandarmos o CPF do dono do pedido
                var requisicao = new HttpRequestMessage(HttpMethod.Get, $"{BASE_URL}/pedidos/{pedidoId}");
                requisicao.Headers.TryAddWithoutValidation("Authorization", "Bearer " + cpf);

                var response = http.SendAsync(requisicao).Result;
                if (!response.IsSuccessStatusCode)
                {
                    itens = null;
                }
                else
                {
                    var json = response.Content.ReadAsStringAsync().Result;
                    var detalhe = JsonSerializer.Deserialize<PedidoDetalheJson>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    itens = detalhe?.Itens ?? new List<ItemPedidoDetalhe>();
                }
            }
            catch
            {
                itens = null;
            }

            // null = nao foi possivel carregar (guarda assim mesmo para nao travar a tela;
            // o botao "Atualizar pedidos agora" limpa o cache e tenta de novo)
            cacheItens[pedidoId] = itens;
            return itens;
        }

        private static string MontarTextoItens(List<ItemPedidoDetalhe> itens)
        {
            if (itens == null) return "(nao foi possivel carregar os itens)";
            if (itens.Count == 0) return "(sem itens)";

            var partes = new List<string>();
            foreach (var item in itens)
                partes.Add(item.Quantidade + "x " + item.NomeProduto);
            return string.Join(", ", partes);
        }

        private class PedidoDetalheJson
        {
            public List<ItemPedidoDetalhe> Itens { get; set; }
        }

        public void ExcluirPedido(int pedidoId)
        {
            http.DeleteAsync($"{BASE_URL}/pedidos/{pedidoId}").Wait();
        }

        public void ListarPedidos()
        {
            foreach (var p in ListarPedidosDados())
                Console.WriteLine("Pedido " + p.PedidoId + " - R$ " + p.ValorTotal);
        }

        private class PedidoJson
        {
            public int PedidoId { get; set; }
            public DateTime DataHora { get; set; }
            public decimal ValorTotal { get; set; }
            public string StatusPedido { get; set; }
            public string FormaPagamento { get; set; }
            public string FkClienteCpf { get; set; }

            public string Cliente { get; set; }
        }
    }
}