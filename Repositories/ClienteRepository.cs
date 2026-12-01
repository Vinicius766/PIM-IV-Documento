using PIM_Nutricao.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
// resumo dos repositorios, eles são responsáveis por gerenciar a comunicação com a API, realizando operações de CRUD (Create, Read, Update, Delete) para os modelos de Cliente e Produto. Eles utilizam o HttpClient para enviar requisições HTTP e processar as respostas, serializando e desserializando objetos JSON conforme necessário. Além disso, eles lidam com erros de API e fornecem métodos para listar dados dos clientes e produtos.
// a diferenã entre os dois repositórios é que o ClienteRepository lida com operações relacionadas aos clientes, enquanto o ProdutoRepository lida com operações relacionadas aos produtos. Ambos seguem uma estrutura semelhante, mas adaptada às necessidades específicas de cada modelo.
//como tambem a diferença entre Services e Repositories, a pasta Services é responsável por gerenciar a comunicação com o servidor da API, processando requisições HTTP e enviando respostas apropriadas. Ela utiliza o HttpListener para escutar as requisições, e o JavaScriptSerializer para serializar e desserializar objetos JSON. Além disso, ela interage com os repositórios de clientes, produtos e pedidos para realizar operações de CRUD e validação de dados. Já a pasta Repositories é responsável por gerenciar a comunicação com a API, realizando operações de CRUD (Create, Read, Update, Delete) para os modelos de Cliente e Produto. Eles utilizam o HttpClient para enviar requisições HTTP e processar as respostas, serializando e desserializando objetos JSON conforme necessário. Além disso, eles lidam com erros de API e fornecem métodos para listar dados dos clientes e produtos.
namespace PIM_Nutricao.Repositories
{
    public class ClienteRepository
    {
        private static readonly HttpClient http = new HttpClient();
        private const string BASE_URL = "http://localhost:5016";

        public void CadastrarOuAtualizarCliente(Cliente cliente)
        {
            var json = JsonSerializer.Serialize(new
            {
                cpf = cliente.CPF,
                nome = cliente.Nome,
                email = cliente.Email,
                telefone = cliente.Telefone,
                data_nascimento = cliente.DataNascimento.ToString("yyyy-MM-dd"),
                objetivo_nutricional = cliente.ObjetivoNutricional,
                senha = "123456"
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var postResponse = http.PostAsync($"{BASE_URL}/clientes", content).Result;

            if (!postResponse.IsSuccessStatusCode)
            {
                var erroPost = postResponse.Content.ReadAsStringAsync().Result;
                content = new StringContent(json, Encoding.UTF8, "application/json");
                var putResponse = http.PutAsync($"{BASE_URL}/clientes/{cliente.CPF}", content).Result;

                if (!putResponse.IsSuccessStatusCode)
                {
                    var erroPut = putResponse.Content.ReadAsStringAsync().Result;
                    MessageBox.Show("POST: " + erroPost + " | PUT: " + erroPut);
                }
            }
        }

        public void CadastrarCliente(Cliente cliente)
        {
            CadastrarOuAtualizarCliente(cliente);
        }

        public List<Cliente> ListarClientesDados()
        {
            var response = http.GetAsync($"{BASE_URL}/clientes").Result;
            response.EnsureSuccessStatusCode();

            var json = response.Content.ReadAsStringAsync().Result;
            var lista = JsonSerializer.Deserialize<List<ClienteJson>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var clientes = new List<Cliente>();
            foreach (var c in lista)
            {
                clientes.Add(new Cliente(
                    c.Cpf,
                    c.Nome,
                    c.Email,
                    c.Telefone,
                    c.DataNascimento ?? DateTime.Today,
                    c.ObjetivoNutricional
                ));
            }
            return clientes;
        }

        public void ExcluirCliente(string cpf)
        {
            var response = http.DeleteAsync($"{BASE_URL}/clientes/{cpf}").Result;
            response.EnsureSuccessStatusCode();
        }

        public void ListarClientes()
        {
            foreach (var c in ListarClientesDados())
                Console.WriteLine(c.CPF + " - " + c.Nome);
        }

        private class ClienteJson
        {
            public string Cpf { get; set; }
            public string Nome { get; set; }
            public string Email { get; set; }
            public string Telefone { get; set; }
            public DateTime? DataNascimento { get; set; }
            public string ObjetivoNutricional { get; set; }
        }
    }
}