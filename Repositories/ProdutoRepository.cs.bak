using PIM_Nutricao.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace PIM_Nutricao.Repositories
{
    public class ProdutoRepository
    {
        private static readonly HttpClient http = new HttpClient();
        private const string BASE_URL = "http://localhost:5016";

        public void CadastrarOuAtualizarProduto(Produto produto)
        {
            var json = JsonSerializer.Serialize(new
            {
                nome_produto = produto.NomeProduto,
                descricao = produto.Descricao,
                preco = produto.Preco,
                categoria = produto.Categoria,
                qtd_estoque = produto.QtdEstoque,
                calorias = produto.Calorias,
                proteinas = produto.Proteinas,
                carboidratos = produto.Carboidratos,
                gorduras_totais = produto.GordurasTotais,
                imagem_url = produto.ImagemUrl
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response;

            if (produto.ProdutoId > 0)
            {
                response = http.PutAsync($"{BASE_URL}/produtos/{produto.ProdutoId}", content).Result;
            }
            else
            {
                MessageBox.Show(json);
                response = http.PostAsync($"{BASE_URL}/produtos", content).Result;
            }

            if (!response.IsSuccessStatusCode)
            {
                var erro = response.Content.ReadAsStringAsync().Result;
                throw new Exception("Erro da API: " + erro);
            }
        }

        public List<Produto> ListarProdutosDados()
        {
            var response = http.GetAsync($"{BASE_URL}/produtos").Result;
            var json = response.Content.ReadAsStringAsync().Result;
            var lista = JsonSerializer.Deserialize<List<ProdutoJson>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var produtos = new List<Produto>();
            foreach (var p in lista)
            {
                produtos.Add(new Produto
                {
                    ProdutoId = p.ProdutoId,
                    NomeProduto = p.NomeProduto,
                    Descricao = p.Descricao,
                    Preco = p.Preco,
                    Categoria = p.Categoria,
                    QtdEstoque = p.QtdEstoque,
                    Calorias = p.Calorias,
                    Proteinas = p.Proteinas,
                    Carboidratos = p.Carboidratos,
                    GordurasTotais = p.GordurasTotais,
                    ImagemUrl = p.ImagemUrl

                });
            }
            return produtos;
        }

        public void ExcluirProduto(int produtoId)
        {
            http.DeleteAsync($"{BASE_URL}/produtos/{produtoId}").Wait();
        }

        public void ListarProdutos()
        {
            foreach (var p in ListarProdutosDados())
                Console.WriteLine(p.ProdutoId + " - " + p.NomeProduto);
        }

        public void CadastrarOuAtualizarProduto(Produto produto, System.Data.SqlClient.SqlConnection conexao, System.Data.SqlClient.SqlTransaction transacao)
        {
            CadastrarOuAtualizarProduto(produto);
        }

        private class ProdutoJson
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
            public string ImagemUrl { get; set; }
        }
    }
}