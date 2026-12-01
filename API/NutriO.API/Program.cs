// Nutri-O API v2 - Corrigido
// Program.cs oque fraz? bem ela é o ponto de entrada da aplicação, responsável por configurar e iniciar o servidor web que hospeda a API. Ele define as rotas, os endpoints e os manipuladores de requisições para clientes, produtos, pedidos e autenticação. Além disso, ele configura o Supabase como banco de dados e gerencia a comunicação com ele para realizar operações de CRUD (Create, Read, Update, Delete) nos modelos de Cliente, Produto e Pedido.
using NutriO.API.Models;
using Supabase;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var supabaseUrl = "https://upyczxtrdhbgornwgfuj.supabase.co";
var supabaseKey = "sb_publishable_ecdskHCaZHhAye_6xK1GyA_VbGdUKzc";

var supabase = new Client(supabaseUrl, supabaseKey);
await supabase.InitializeAsync();

builder.Services.AddSingleton(supabase);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

app.MapGet("/", () => "Nutri-O API v2 rodando!");

// ═══════════════════════════════════════════════════════════
// PRODUTOS
// ═══════════════════════════════════════════════════════════

app.MapGet("/produtos", async (Client db) =>
{
    var result = await db.From<Produto>().Get();
    return Results.Ok(result.Models.Select(p => new {
        p.ProdutoId,
        p.NomeProduto,
        p.Descricao,
        p.Preco,
        p.Categoria,
        p.QtdEstoque,
        p.Calorias,
        p.Proteinas,
        p.Carboidratos,
        p.GordurasTotais,
        p.ImagemUrl
    }));
});

app.MapGet("/produtos/{id}", async (Client db, int id) =>
{
    var result = await db.From<Produto>().Where(p => p.ProdutoId == id).Get();
    var p = result.Models.FirstOrDefault();
    if (p == null) return Results.NotFound();
    return Results.Ok(new
    {
        p.ProdutoId,
        p.NomeProduto,
        p.Descricao,
        p.Preco,
        p.Categoria,
        p.QtdEstoque,
        p.Calorias,
        p.Proteinas,
        p.Carboidratos,
        p.GordurasTotais,
        p.ImagemUrl
    });
});

app.MapPost("/produtos", async (Client db, ProdutoRequest req) =>
{
    // Grava no MESMO projeto Supabase usado para ler/editar/excluir (antes ia para outro projeto)
    try
    {
        var produto = new Produto
        {
            NomeProduto = req.NomeProduto,
            Descricao = req.Descricao,
            Preco = req.Preco,
            Categoria = req.Categoria,
            QtdEstoque = req.QtdEstoque,
            Calorias = req.Calorias,
            Proteinas = req.Proteinas,
            Carboidratos = req.Carboidratos,
            GordurasTotais = req.GordurasTotais,
            ImagemUrl = req.ImagemUrl
        };
        var resultado = await db.From<Produto>().Insert(produto);
        var criado = resultado.Models.FirstOrDefault();
        return Results.Ok(new { nome = req.NomeProduto, id = criado?.ProdutoId });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.MapPut("/produtos/{id}", async (Client db, int id, ProdutoRequest req) =>
{
    var produto = new Produto
    {
        ProdutoId = id,
        NomeProduto = req.NomeProduto,
        Descricao = req.Descricao,
        Preco = req.Preco,
        Categoria = req.Categoria,
        QtdEstoque = req.QtdEstoque,
        Calorias = req.Calorias,
        Proteinas = req.Proteinas,
        Carboidratos = req.Carboidratos,
        GordurasTotais = req.GordurasTotais,
        ImagemUrl = req.ImagemUrl
    };
    await db.From<Produto>().Where(p => p.ProdutoId == id).Update(produto);
    return Results.Ok(new { id, atualizado = true });
});

app.MapDelete("/produtos/{id}", async (Client db, int id) =>
{
    await db.From<Produto>().Where(p => p.ProdutoId == id).Delete();
    return Results.Ok(new { id, deletado = true });
});

// ═══════════════════════════════════════════════════════════
// CLIENTES
// ═══════════════════════════════════════════════════════════

app.MapGet("/clientes", async (Client db) =>
{
    var result = await db.From<Cliente>().Get();
    return Results.Ok(result.Models.Select(c => new {
        c.Cpf,
        c.Nome,
        c.Email,
        c.Telefone,
        c.DataNascimento,
        c.ObjetivoNutricional
    }));
});

app.MapPost("/clientes", async (Client db, ClienteRequest req) =>
{
    // Grava no MESMO projeto Supabase usado para ler/editar/excluir (antes ia para outro projeto)
    try
    {
        var cliente = new Cliente
        {
            Cpf = req.Cpf,
            Nome = req.Nome,
            Email = req.Email,
            Telefone = req.Telefone,
            DataNascimento = req.DataNascimento,
            ObjetivoNutricional = req.ObjetivoNutricional,
            Senha = string.IsNullOrEmpty(req.Senha) ? "123456" : req.Senha
        };
        await db.From<Cliente>().Insert(cliente);
        return Results.Ok(new { cpf = req.Cpf, nome = req.Nome });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.MapPut("/clientes/{cpf}", async (Client db, string cpf, ClienteRequest req) =>
{
    var cliente = new Cliente
    {
        Cpf = cpf,
        Nome = req.Nome,
        Email = req.Email,
        Telefone = req.Telefone,
        DataNascimento = req.DataNascimento,
        ObjetivoNutricional = req.ObjetivoNutricional,
        Senha = req.Senha
    };
    await db.From<Cliente>().Where(c => c.Cpf == cpf).Update(cliente);
    return Results.Ok(new { cpf, atualizado = true });
});

app.MapDelete("/clientes/{cpf}", async (Client db, string cpf) =>
{
    await db.From<Cliente>().Where(c => c.Cpf == cpf).Delete();
    return Results.Ok(new { cpf, deletado = true });
});

// ═══════════════════════════════════════════════════════════
// AUTENTICAÇÃO (app mobile)
// ═══════════════════════════════════════════════════════════

// POST /auth/login - Login simplificado para o app
app.MapPost("/auth/login", async (Client db, LoginRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Senha))
        return Results.BadRequest(new { erro = "Email e senha sao obrigatorios." });

    var resultado = await db.From<Cliente>()
        .Where(c => c.Email == req.Email).Get();

    var cliente = resultado.Models.FirstOrDefault();

    if (cliente == null || cliente.Senha != req.Senha)
        return Results.BadRequest(new { erro = "Email ou senha incorretos." });

    return Results.Ok(new
    {
        token = cliente.Cpf,
        cliente = new
        {
            cliente.Cpf,
            cliente.Nome,
            cliente.Email,
            cliente.Telefone,
            cliente.DataNascimento,
            cliente.ObjetivoNutricional
        }
    });
});

// POST /auth/register - Cadastro simplificado para o app
app.MapPost("/auth/register", async (Client db, RegisterRequest req) =>
{
    var cpfLimpo = new string((req.Cpf ?? "").Where(char.IsDigit).ToArray());

    if (cpfLimpo.Length != 11)
        return Results.BadRequest(new { erro = "CPF invalido. Precisa ter 11 digitos." });
    if (string.IsNullOrWhiteSpace(req.Nome))
        return Results.BadRequest(new { erro = "Nome obrigatorio." });
    if (string.IsNullOrWhiteSpace(req.Email) || !req.Email.Contains("@"))
        return Results.BadRequest(new { erro = "Email invalido." });
    if (string.IsNullOrWhiteSpace(req.Senha) || req.Senha.Length < 6)
        return Results.BadRequest(new { erro = "Senha precisa ter pelo menos 6 caracteres." });
    if (req.Senha != req.ConfirmarSenha)
        return Results.BadRequest(new { erro = "As senhas nao sao iguais." });

    var existente = await db.From<Cliente>().Where(c => c.Cpf == cpfLimpo).Get();
    if (existente.Models.FirstOrDefault() != null)
        return Results.BadRequest(new { erro = "Ja existe um cliente com este CPF." });

    var cliente = new Cliente
    {
        Cpf = cpfLimpo,
        Nome = req.Nome,
        Email = req.Email,
        Telefone = req.Telefone ?? "",
        DataNascimento = req.DataNascimento,
        ObjetivoNutricional = req.ObjetivoNutricional ?? "",
        Senha = req.Senha
    };

    await db.From<Cliente>().Insert(cliente);

    return Results.Ok(new
    {
        token = cliente.Cpf,
        cliente = new
        {
            cliente.Cpf,
            cliente.Nome,
            cliente.Email,
            cliente.Telefone,
            cliente.DataNascimento,
            cliente.ObjetivoNutricional
        }
    });
});

// GET /clientes/me - Perfil do cliente logado (precisa do header Authorization: Bearer <cpf>)
app.MapGet("/clientes/me", async (Client db, HttpContext contexto) =>
{
    var cpf = ExtrairCpfDoToken(contexto);
    if (cpf == null)
        return Results.Unauthorized();

    var resultado = await db.From<Cliente>().Where(c => c.Cpf == cpf).Get();
    var cliente = resultado.Models.FirstOrDefault();

    if (cliente == null)
        return Results.NotFound(new { erro = "Cliente nao encontrado." });

    return Results.Ok(new
    {
        cliente.Cpf,
        cliente.Nome,
        cliente.Email,
        cliente.Telefone,
        cliente.DataNascimento,
        cliente.ObjetivoNutricional
    });
});


// ═══════════════════════════════════════════════════════════
// PEDIDOS
// ═══════════════════════════════════════════════════════════

app.MapGet("/pedidos", async (Client db) =>
{
    var result = await db.From<Pedido>().Get();
    return Results.Ok(result.Models.Select(p => new {
        p.PedidoId,
        p.DataHora,
        p.ValorTotal,
        p.StatusPedido,
        p.FormaPagamento,
        p.FkClienteCpf
    }));
});

app.MapGet("/pedidos/resumo", async (Client db) =>
{
    var pedidos = await db.From<Pedido>().Get();
    var clientes = await db.From<Cliente>().Get();

    var resultado = pedidos.Models.Select(p => new {
        p.PedidoId,
        p.DataHora,
        p.ValorTotal,
        p.StatusPedido,
        p.FormaPagamento,
        p.FkClienteCpf,
        Cliente = clientes.Models
            .FirstOrDefault(c => c.Cpf == p.FkClienteCpf)?.Nome ?? p.FkClienteCpf
    });

    return Results.Ok(resultado);
});

app.MapPost("/pedidos", async (Client db, PedidoRequest req) =>
{
    // Grava no MESMO projeto Supabase usado para ler/editar/excluir (antes ia para outro projeto)
    try
    {
        var pedido = new Pedido
        {
            DataHora = DateTime.UtcNow,
            ValorTotal = req.ValorTotal,
            StatusPedido = req.StatusPedido,
            FormaPagamento = req.FormaPagamento,
            FkClienteCpf = req.FkClienteCpf
        };
        var resultado = await db.From<Pedido>().Insert(pedido);
        var criado = resultado.Models.FirstOrDefault();
        if (criado == null)
            return Results.Problem("Erro ao criar pedido.");

        return Results.Ok(new
        {
            pedidoId = criado.PedidoId,
            dataHora = criado.DataHora.ToString("o"),
            valorTotal = criado.ValorTotal
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.MapPut("/pedidos/{id}/status", async (Client db, int id, StatusUpdate body) =>
{
    var resultado = await db.From<Pedido>().Where(p => p.PedidoId == id).Get();
    var pedido = resultado.Models.FirstOrDefault();
    if (pedido == null) return Results.NotFound(new { erro = "Pedido nao encontrado." });
    pedido.StatusPedido = body.Status;
    await db.From<Pedido>().Where(p => p.PedidoId == id).Update(pedido);
    return Results.Ok(new { id, novoStatus = body.Status });
});

app.MapDelete("/pedidos/{id}", async (Client db, int id) =>
{
    await db.From<ItensPedido>().Where(i => i.FkPedidosId == id).Delete();
    await db.From<Pedido>().Where(p => p.PedidoId == id).Delete();
    return Results.Ok(new { id, deletado = true });
});


// ═══════════════════════════════════════════════════════════
// PEDIDOS DO APP MOBILE
// ═══════════════════════════════════════════════════════════

// GET /pedidos/meus - Lista os pedidos do cliente logado
app.MapGet("/pedidos/meus", async (Client db, HttpContext contexto) =>
{
    var cpf = ExtrairCpfDoToken(contexto);
    if (cpf == null) return Results.Unauthorized();

    var pedidos = await db.From<Pedido>().Get();
    var meus = pedidos.Models
        .Where(p => p.FkClienteCpf == cpf)
        .OrderByDescending(p => p.DataHora)
        .Select(p => new {
            p.PedidoId,
            p.DataHora,
            p.ValorTotal,
            p.StatusPedido,
            p.FormaPagamento,
            Cliente = cpf
        });

    return Results.Ok(meus);
});

// GET /pedidos/{id} - Detalhe de um pedido com itens
app.MapGet("/pedidos/{id:int}", async (Client db, int id, HttpContext contexto) =>
{
    var cpf = ExtrairCpfDoToken(contexto);
    if (cpf == null) return Results.Unauthorized();

    var pedidosResult = await db.From<Pedido>().Where(p => p.PedidoId == id).Get();
    var pedido = pedidosResult.Models.FirstOrDefault();
    if (pedido == null) return Results.NotFound(new { erro = "Pedido nao encontrado." });

    if (pedido.FkClienteCpf != cpf) return Results.Unauthorized();

    var itensResult = await db.From<ItensPedido>().Where(i => i.FkPedidosId == id).Get();
    var produtosResult = await db.From<Produto>().Get();

    var itens = itensResult.Models.Select(i => {
        var produto = produtosResult.Models.FirstOrDefault(p => p.ProdutoId == i.FkProdutoId);
        return new
        {
            i.ItemId,
            i.FkProdutoId,
            NomeProduto = produto?.NomeProduto ?? "Produto removido",
            i.Quantidade,
            i.PrecoNoMomento,
            Subtotal = i.Quantidade * i.PrecoNoMomento
        };
    });

    return Results.Ok(new
    {
        pedido.PedidoId,
        pedido.DataHora,
        pedido.StatusPedido,
        pedido.FormaPagamento,
        pedido.ValorTotal,
        Itens = itens
    });
});

// ═══════════════════════════════════════════════════════════
// PEDIDO DO APP (usa token do cliente logado)
// ═══════════════════════════════════════════════════════════

app.MapPost("/pedidos/app", async (Client db, PedidoAppRequest req, HttpContext contexto) =>
{
    var cpf = ExtrairCpfDoToken(contexto);
    if (cpf == null) return Results.Unauthorized();

    if (req.Itens == null || req.Itens.Count == 0)
        return Results.BadRequest(new { erro = "Nenhum item no pedido." });

    var produtos = await db.From<Produto>().Get();
    decimal total = 0;
    var itensParaCriar = new List<(Produto produto, int qtd)>();

    foreach (var item in req.Itens)
    {
        var produto = produtos.Models.FirstOrDefault(p => p.ProdutoId == item.ProdutoId);
        if (produto == null)
            return Results.BadRequest(new { erro = $"Produto {item.ProdutoId} nao encontrado." });

        if (produto.QtdEstoque < item.Quantidade)
            return Results.BadRequest(new { erro = $"Estoque insuficiente para {produto.NomeProduto}." });

        total += produto.Preco * item.Quantidade;
        itensParaCriar.Add((produto, item.Quantidade));
    }

    var pedido = new Pedido
    {
        DataHora = DateTime.UtcNow,
        ValorTotal = total,
        StatusPedido = "Em andamento",
        FormaPagamento = req.FormaPagamento ?? "Pix",
        FkClienteCpf = cpf
    };

    var resultPedido = await db.From<Pedido>().Insert(pedido);
    var pedidoCriado = resultPedido.Models.FirstOrDefault();
    if (pedidoCriado == null)
        return Results.Problem("Erro ao criar pedido.");

    foreach (var (produto, qtd) in itensParaCriar)
    {
        var item = new ItensPedido
        {
            Quantidade = qtd,
            PrecoNoMomento = produto.Preco,
            FkPedidosId = pedidoCriado.PedidoId,
            FkProdutoId = produto.ProdutoId
        };
        await db.From<ItensPedido>().Insert(item);

        produto.QtdEstoque -= qtd;
        await db.From<Produto>().Where(p => p.ProdutoId == produto.ProdutoId).Update(produto);
    }

    return Results.Ok(new
    {
        pedidoId = pedidoCriado.PedidoId,
        total = total,
        mensagem = "Pedido recebido com sucesso."
    });
});

// ═══════════════════════════════════════════════════════════
// PEDIDO COMPLETO (SITE)
// ═══════════════════════════════════════════════════════════

app.MapPost("/pedidos/completo", async (Client db, PedidoSiteRequest req) =>
{
    var cpfLimpo = new string((req.Cpf ?? "").Where(char.IsDigit).ToArray());
    if (cpfLimpo.Length != 11)
        return Results.BadRequest(new { erro = $"CPF invalido. Precisa ter 11 digitos, veio com {cpfLimpo.Length}." });
    if (string.IsNullOrWhiteSpace(req.Nome))
        return Results.BadRequest(new { erro = "Nome obrigatorio." });
    if (req.Itens == null || req.Itens.Count == 0)
        return Results.BadRequest(new { erro = "Nenhum item no pedido." });

    var cliente = new Cliente
    {
        Cpf = cpfLimpo,
        Nome = req.Nome,
        Email = req.Email ?? "",
        Telefone = req.Telefone ?? "",
        ObjetivoNutricional = req.ObjetivoNutricional ?? "Pedido pelo site",
        Senha = "123456"
    };
    await db.From<Cliente>().Upsert(cliente);

    var produtos = await db.From<Produto>().Get();
    decimal total = 0;
    var itensParaCriar = new List<(Produto produto, int qtd)>();

    foreach (var item in req.Itens)
    {
        var produto = produtos.Models.FirstOrDefault(p => p.ProdutoId == item.ProdutoId);
        if (produto == null)
            return Results.BadRequest(new { erro = $"Produto {item.ProdutoId} nao encontrado." });

        if (produto.QtdEstoque < item.Quantidade)
            return Results.BadRequest(new { erro = $"Estoque insuficiente para {produto.NomeProduto}." });

        total += produto.Preco * item.Quantidade;
        itensParaCriar.Add((produto, item.Quantidade));
    }

    var pedido = new Pedido
    {
        DataHora = DateTime.UtcNow,
        ValorTotal = total,
        StatusPedido = "Em andamento",
        FormaPagamento = req.FormaPagamento ?? "Pix",
        FkClienteCpf = cpfLimpo
    };
    var resultPedido = await db.From<Pedido>().Insert(pedido);
    var pedidoCriado = resultPedido.Models.FirstOrDefault();

    if (pedidoCriado == null)
        return Results.Problem("Erro ao criar pedido.");

    foreach (var (produto, qtd) in itensParaCriar)
    {
        var item = new ItensPedido
        {
            Quantidade = qtd,
            PrecoNoMomento = produto.Preco,
            FkPedidosId = pedidoCriado.PedidoId,
            FkProdutoId = produto.ProdutoId
        };
        await db.From<ItensPedido>().Insert(item);

        produto.QtdEstoque -= qtd;
        await db.From<Produto>().Where(p => p.ProdutoId == produto.ProdutoId).Update(produto);
    }

    return Results.Ok(new
    {
        pedidoId = pedidoCriado.PedidoId,
        total = total,
        mensagem = "Pedido recebido com sucesso."
    });
});

// ═══════════════════════════════════════════════════════════
// ITENS PEDIDO (WINFORMS)
// ═══════════════════════════════════════════════════════════

app.MapPost("/itens", async (Client db, ItemPedidoRequest req) =>
{
    var produtoResult = await db.From<Produto>()
        .Where(p => p.ProdutoId == req.FkProdutoId).Get();
    var produto = produtoResult.Models.FirstOrDefault();

    if (produto == null)
        return Results.NotFound(new { erro = "Produto nao encontrado." });

    if (produto.QtdEstoque < req.Quantidade)
        return Results.BadRequest(new { erro = $"Estoque insuficiente. Disponivel: {produto.QtdEstoque}, solicitado: {req.Quantidade}" });

    var item = new ItensPedido
    {
        Quantidade = req.Quantidade,
        PrecoNoMomento = req.PrecoNoMomento,
        FkPedidosId = req.FkPedidosId,
        FkProdutoId = req.FkProdutoId
    };
    var result = await db.From<ItensPedido>().Insert(item);
    var i = result.Models.FirstOrDefault();

    produto.QtdEstoque -= req.Quantidade;
    await db.From<Produto>().Where(p => p.ProdutoId == produto.ProdutoId).Update(produto);

    return Results.Ok(new { i!.ItemId, i.FkPedidosId, i.Quantidade, estoqueRestante = produto.QtdEstoque });
});


// Sim isso é uma Função auxiliar para ler o token do header Authorization: Bearer <cpf>
static string? ExtrairCpfDoToken(HttpContext contexto)
{
    var header = contexto.Request.Headers["Authorization"].ToString();
    if (string.IsNullOrEmpty(header) || !header.StartsWith("Bearer "))
        return null;

    var token = header.Substring("Bearer ".Length).Trim();
    return string.IsNullOrEmpty(token) ? null : token;
}

app.Run();

// ═══════════════════════════════════════════════════════════
// DTOs
// ═══════════════════════════════════════════════════════════

record PedidoSiteRequest(
    string Nome,
    string Cpf,
    string? Email,
    string? Telefone,
    string? ObjetivoNutricional,
    [property: System.Text.Json.Serialization.JsonPropertyName("formaPagamento")] string? FormaPagamento,
    List<ItemSiteRequest> Itens,
    JsonElement? Endereco,
    string? Observacoes,
    [property: System.Text.Json.Serialization.JsonPropertyName("aceitouPrivacidade")] bool AceitouPrivacidade = false
);

record EnderecoSiteRequest(
    string? Rua, string? Numero, string? Bairro, string? Cep, string? Complemento
);

record ItemSiteRequest(int ProdutoId, int Quantidade);

record ProdutoRequest(
    [property: System.Text.Json.Serialization.JsonPropertyName("nome_produto")] string NomeProduto,
    string Descricao,
    decimal Preco,
    string Categoria,
    [property: System.Text.Json.Serialization.JsonPropertyName("qtd_estoque")] int QtdEstoque,
    decimal Calorias,
    decimal Proteinas,
    decimal Carboidratos,
    [property: System.Text.Json.Serialization.JsonPropertyName("gorduras_totais")] decimal GordurasTotais,
    [property: System.Text.Json.Serialization.JsonPropertyName("imagem_url")] string? ImagemUrl
);

record ItemPedidoRequest(
    [property: System.Text.Json.Serialization.JsonPropertyName("quantidade")] int Quantidade,
    [property: System.Text.Json.Serialization.JsonPropertyName("preco_no_momento")] decimal PrecoNoMomento,
    [property: System.Text.Json.Serialization.JsonPropertyName("fk_pedidos_id")] int FkPedidosId,
    [property: System.Text.Json.Serialization.JsonPropertyName("fk_produto_id")] int FkProdutoId
);

record PedidoRequest(
    [property: System.Text.Json.Serialization.JsonPropertyName("valor_total")] decimal ValorTotal,
    [property: System.Text.Json.Serialization.JsonPropertyName("status_pedido")] string? StatusPedido,
    [property: System.Text.Json.Serialization.JsonPropertyName("forma_pagamento")] string? FormaPagamento,
    [property: System.Text.Json.Serialization.JsonPropertyName("fk_cliente_cpf")] string? FkClienteCpf
);

record ClienteRequest(
    string Cpf,
    string Nome,
    string Email,
    string Telefone,
    [property: System.Text.Json.Serialization.JsonPropertyName("data_nascimento")] DateTime? DataNascimento,
    [property: System.Text.Json.Serialization.JsonPropertyName("objetivo_nutricional")] string? ObjetivoNutricional,
    string? Senha
);

record StatusUpdate(string Status);


record LoginRequest(string Email, string Senha);

record RegisterRequest(
    string Nome,
    string Cpf,
    string Email,
    string Telefone,
    [property: System.Text.Json.Serialization.JsonPropertyName("dataNascimento")] DateTime? DataNascimento,
    [property: System.Text.Json.Serialization.JsonPropertyName("objetivoNutricional")] string? ObjetivoNutricional,
    string Senha,
    string ConfirmarSenha
);

record PedidoAppRequest(
    [property: System.Text.Json.Serialization.JsonPropertyName("formaPagamento")] string? FormaPagamento,
    List<ItemSiteRequest> Itens
);