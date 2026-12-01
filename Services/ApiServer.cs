using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using PIM_Nutricao.Models;
using PIM_Nutricao.Repositories;
// resumo da pasta Services bem assim, ela é responsável por gerenciar a comunicação com o servidor da API, processando requisições HTTP e enviando respostas apropriadas. Ela utiliza o HttpListener para escutar as requisições, e o JavaScriptSerializer para serializar e desserializar objetos JSON. Além disso, ela interage com os repositórios de clientes, produtos e pedidos para realizar operações de CRUD e validação de dados.
namespace PIM_Nutricao.Services
{
    public class ApiServer : IDisposable
    {
        private readonly HttpListener listener = new HttpListener();
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();
        private readonly ClienteRepository clienteRepository = new ClienteRepository();
        private readonly ProdutoRepository produtoRepository = new ProdutoRepository();
        private readonly PedidoRepository pedidoRepository = new PedidoRepository();
        private readonly string pastaWeb;
        private Thread serverThread;
        private bool executando;

        public string Url { get; private set; }

        public ApiServer(string url)
        {
            Url = url.EndsWith("/") ? url : url + "/";
            pastaWeb = ResolverPastaWeb();
            listener.Prefixes.Add(Url);
        }

        public void Iniciar()
        {
            if (executando)
            {
                return;
            }

            executando = true;
            listener.Start();
            serverThread = new Thread(ProcessarRequisicoes);
            serverThread.IsBackground = true;
            serverThread.Start();
        }

        public void Parar()
        {
            executando = false;

            if (listener.IsListening)
            {
                listener.Stop();
            }
        }

        public void Dispose()
        {
            Parar();
            listener.Close();
        }

        private void ProcessarRequisicoes()
        {
            while (executando)
            {
                try
                {
                    HttpListenerContext contexto = listener.GetContext();
                    ThreadPool.QueueUserWorkItem(delegate { Responder(contexto); });
                }
                catch (HttpListenerException)
                {
                    if (executando)
                    {
                        throw;
                    }
                }
                catch (ObjectDisposedException)
                {
                    return;
                }
            }
        }

        private void Responder(HttpListenerContext contexto)
        {
            try
            {
                AdicionarCors(contexto.Response);

                if (contexto.Request.HttpMethod == "OPTIONS")
                {
                    EnviarJson(contexto.Response, new { ok = true });
                    return;
                }

                string caminho = contexto.Request.Url.AbsolutePath.ToLowerInvariant();

                if (contexto.Request.HttpMethod == "GET" && (caminho == "/" || caminho == "/index.html"))
                {
                    EnviarArquivo(contexto.Response, Path.Combine(pastaWeb, "index.html"));
                    return;
                }

                if (contexto.Request.HttpMethod == "GET" && caminho == "/api/produtos")
                {
                    ListarProdutos(contexto.Response);
                    return;
                }

                if (contexto.Request.HttpMethod == "POST" && caminho == "/api/pedidos")
                {
                    CriarPedido(contexto.Request, contexto.Response);
                    return;
                }

                if (contexto.Request.HttpMethod == "GET")
                {
                    string arquivo = ObterCaminhoArquivoSeguro(contexto.Request.Url.AbsolutePath);
                    if (arquivo != null && File.Exists(arquivo))
                    {
                        EnviarArquivo(contexto.Response, arquivo);
                        return;
                    }
                }

                contexto.Response.StatusCode = 404;
                EnviarJson(contexto.Response, new { erro = "Rota nao encontrada." });
            }
            catch (Exception ex)
            {
                contexto.Response.StatusCode = 500;
                EnviarJson(contexto.Response, new { erro = ex.Message });
            }
        }

        private void ListarProdutos(HttpListenerResponse resposta)
        {
            var produtos = produtoRepository.ListarProdutosDados()
                .Select(produto => new
                {
                    produtoId = produto.ProdutoId,
                    nomeProduto = produto.NomeProduto,
                    descricao = produto.Descricao,
                    preco = produto.Preco,
                    categoria = produto.Categoria,
                    qtdEstoque = produto.QtdEstoque,
                    calorias = produto.Calorias,
                    proteinas = produto.Proteinas,
                    carboidratos = produto.Carboidratos,
                    gordurasTotais = produto.GordurasTotais
                })
                .ToList(); //Isso faz com que a consulta seja executada imediatamente e os resultados sejam armazenados em memória, evitando múltiplas consultas ao banco de dados.

            EnviarJson(resposta, produtos);
        }

        private void CriarPedido(HttpListenerRequest requisicao, HttpListenerResponse resposta)
        {
            string corpo;
            using (StreamReader leitor = new StreamReader(requisicao.InputStream, requisicao.ContentEncoding))
            {
                corpo = leitor.ReadToEnd();
            }

            PedidoRequest dados = serializer.Deserialize<PedidoRequest>(corpo);
            ValidarPedido(dados);

            Cliente cliente = new Cliente(
                SomenteNumeros(dados.Cpf),
                dados.Nome,
                dados.Email ?? "",
                dados.Telefone ?? "",
                DateTime.Today,
                dados.ObjetivoNutricional ?? "Pedido pelo site"
            );

            clienteRepository.CadastrarOuAtualizarCliente(cliente);

            List<Produto> produtos = produtoRepository.ListarProdutosDados();
            Pedido pedido = new Pedido
            {
                Cliente = cliente,
                DataHora = DateTime.Now,
                StatusPedido = "Em andamento",
                FormaPagamento = string.IsNullOrWhiteSpace(dados.FormaPagamento) ? "Pix" : dados.FormaPagamento
            };

            foreach (ItemPedidoRequest item in dados.Itens)
            {
                Produto produto = produtos.FirstOrDefault(p => p.ProdutoId == item.ProdutoId);

                if (produto == null)
                {
                    throw new ArgumentException("Produto " + item.ProdutoId + " nao encontrado.");
                }

                if (item.Quantidade <= 0)
                {
                    throw new ArgumentException("A quantidade deve ser maior que zero.");
                }

                pedido.Itens.Add(new ItemPedido
                {
                    Produto = produto,
                    Quantidade = item.Quantidade,
                    PrecoNoMomento = produto.CalcularPrecoFinal()
                });
            }

            int pedidoId = pedidoRepository.CadastrarPedido(pedido);
            resposta.StatusCode = 201;
            EnviarJson(resposta, new
            {
                pedidoId,
                total = pedido.CalcularValorTotal(),
                mensagem = "Pedido recebido com sucesso."
            });
        }

        private void ValidarPedido(PedidoRequest dados)
        {
            if (dados == null)
            {
                throw new ArgumentException("Informe os dados do pedido.");
            }

            if (string.IsNullOrWhiteSpace(dados.Nome))
            {
                throw new ArgumentException("Informe o nome do cliente.");
            }

            if (SomenteNumeros(dados.Cpf).Length != 11)
            {
                throw new ArgumentException("Informe um CPF com 11 numeros.");
            }

            if (dados.Itens == null || dados.Itens.Count == 0)
            {
                throw new ArgumentException("Inclua pelo menos um item no pedido.");
            }
        }

        private string SomenteNumeros(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return "";
            }

            return new string(valor.Where(char.IsDigit).ToArray());
        }

        private void AdicionarCors(HttpListenerResponse resposta)
        {
            resposta.Headers.Add("Access-Control-Allow-Origin", "*");
            resposta.Headers.Add("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
            resposta.Headers.Add("Access-Control-Allow-Headers", "Content-Type");
        }

        private void EnviarJson(HttpListenerResponse resposta, object dados)
        {
            string json = serializer.Serialize(dados);
            byte[] bytes = Encoding.UTF8.GetBytes(json);

            resposta.ContentType = "application/json; charset=utf-8";
            resposta.ContentEncoding = Encoding.UTF8;
            resposta.ContentLength64 = bytes.Length;
            resposta.OutputStream.Write(bytes, 0, bytes.Length);
            resposta.OutputStream.Close();
        }

        private string ObterCaminhoArquivoSeguro(string caminhoUrl)
        {
            string relativo = Uri.UnescapeDataString(caminhoUrl.TrimStart('/')).Replace('/', Path.DirectorySeparatorChar);
            string arquivo = Path.GetFullPath(Path.Combine(pastaWeb, relativo));
            string raiz = Path.GetFullPath(pastaWeb).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

            if (!arquivo.StartsWith(raiz, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return arquivo;
        }

        private string ResolverPastaWeb()
        {
            // Primeiro a pasta Web do PROJETO (onde ficam as imagens de verdade)
            string pastaProjeto = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Web"));
            if (Directory.Exists(pastaProjeto))
            {
                return pastaProjeto;
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Web");
        }

        private void EnviarArquivo(HttpListenerResponse resposta, string arquivo)
        {
            if (!File.Exists(arquivo))
            {
                resposta.StatusCode = 404;
                EnviarJson(resposta, new { erro = "Arquivo nao encontrado." });
                return;
            }

            byte[] bytes = File.ReadAllBytes(arquivo);
            resposta.ContentType = ObterContentType(arquivo);
            resposta.ContentLength64 = bytes.Length;
            resposta.OutputStream.Write(bytes, 0, bytes.Length);
            resposta.OutputStream.Close();
        }

        private string ObterContentType(string arquivo)
        {
            switch (Path.GetExtension(arquivo).ToLowerInvariant())
            {
                case ".html":
                    return "text/html; charset=utf-8";
                case ".css":
                    return "text/css; charset=utf-8";
                case ".js":
                    return "application/javascript; charset=utf-8";
                case ".png":
                    return "image/png";
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".svg":
                    return "image/svg+xml";
                default:
                    return "application/octet-stream";
            }
        }

        private class PedidoRequest
        {
            public string Nome { get; set; }
            public string Cpf { get; set; }
            public string Email { get; set; }
            public string Telefone { get; set; }
            public string ObjetivoNutricional { get; set; }
            public string FormaPagamento { get; set; }
            public List<ItemPedidoRequest> Itens { get; set; }
        }

        private class ItemPedidoRequest
        {
            public int ProdutoId { get; set; }
            public int Quantidade { get; set; }
        }
    }
}
