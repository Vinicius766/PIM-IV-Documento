using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using PIM_Nutricao.Models;
using PIM_Nutricao.Repositories;
using PIM_Nutricao.Services;

namespace PIM_Nutricao
{
    public class MainForm : Form
    {
        private ClienteRepository clienteRepository = new ClienteRepository();
        private ProdutoRepository produtoRepository = new ProdutoRepository();
        private PedidoRepository pedidoRepository = new PedidoRepository();
        private PedidoService pedidoService = new PedidoService();
        private ApiServer apiServer;

        private DataGridView gridClientes;
        private MaskedTextBox txtCpf;
        private TextBox txtNome;
        private TextBox txtEmail;
        private TextBox txtTelefone;
        private DateTimePicker dtpNascimento;
        private TextBox txtObjetivo;
        private ErrorProvider errorProvider;
        private ToolTip toolTip;

        private DataGridView gridProdutos;
        private TextBox txtProdutoId;
        private TextBox txtProdutoNome;
        private TextBox txtProdutoDescricao;
        private TextBox txtProdutoPreco;
        private TextBox txtProdutoCategoria;
        private TextBox txtProdutoEstoque;
        private TextBox txtCalorias;
        private TextBox txtProteinas;
        private TextBox txtCarboidratos;
        private TextBox txtGorduras;
        private PictureBox picProdutoImagem;
        private Button btnEscolherImagem;
        private Button btnLimparImagem;
        private byte[] produtoImagemAtual;
        private string produtoImagemUrlAtual;
        private CheckBox chkPromocional;
        private TextBox txtDesconto;
        private Label lblPrecoFinal;

        private ComboBox cmbClientePedido;
        private ComboBox cmbProdutoPedido;
        private TextBox txtQuantidadePedido;
        private ComboBox cmbStatusPedido;
        private ComboBox cmbPagamentoPedido;
        private DataGridView gridItensPedido;
        private DataGridView gridPedidos;
        private DataGridView gridDetalhePedido;
        private Label lblDetalhePedido;
        private bool recarregandoPedidos;
        private Label lblTotalPedido;
        private Label lblAtualizacaoPedidos;
        private Timer atualizacaoPedidosTimer;
        private List<ItemPedidoTela> itensPedido = new List<ItemPedidoTela>();

        public MainForm()
        {
            Text = "Nutri-o Delivery - Sistema PIM III";
            Width = 1120;
            Height = 720;
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized; // abre em tela cheia
            Font = new Font("Segoe UI", 9F);

            errorProvider = new ErrorProvider();
            toolTip = new ToolTip();

            TabControl abas = new TabControl();
            abas.Dock = DockStyle.Fill;
            abas.TabPages.Add(CriarAbaClientes());
            abas.TabPages.Add(CriarAbaProdutos());
            abas.TabPages.Add(CriarAbaPedidos());

            Controls.Add(abas);
            Load += MainForm_Load;
            FormClosed += MainForm_FormClosed;

            atualizacaoPedidosTimer = new Timer();
            atualizacaoPedidosTimer.Interval = 5000;
            atualizacaoPedidosTimer.Tick += AtualizacaoPedidosTimer_Tick;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                IniciarApi();
                AtualizarTudo();
                AtualizarTextoAtualizacaoPedidos();
                atualizacaoPedidosTimer.Start();
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void IniciarApi()
        {
            try
            {
                apiServer = new ApiServer("http://localhost:5000/");
                apiServer.Iniciar();
            }
            catch (Exception ex)
            {
                MostrarInfo("O sistema abriu, mas a API do site nao iniciou.\n\n" + ex.Message);
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (atualizacaoPedidosTimer != null)
            {
                atualizacaoPedidosTimer.Stop();
                atualizacaoPedidosTimer.Dispose();
            }

            if (apiServer != null)
            {
                apiServer.Dispose();
            }
        }

        private TabPage CriarAbaClientes()
        {
            TabPage aba = new TabPage("Clientes");
            SplitContainer painel = CriarSplitContainer();

            FlowLayoutPanel formulario = CriarFormulario();
            formulario.Controls.Add(new Label { Text = "CPF", Width = 260 });
            txtCpf = new MaskedTextBox { Mask = "000.000.000-00", Width = 260 };
            txtCpf.Leave += TxtCpf_Leave;
            formulario.Controls.Add(txtCpf);
            toolTip.SetToolTip(txtCpf, "CPF: apenas numeros, 11 digitos");
            txtNome = CriarTextBox(formulario, "Nome");
            txtEmail = CriarTextBox(formulario, "E-mail");
            txtTelefone = CriarTextBox(formulario, "Telefone");

            formulario.Controls.Add(new Label { Text = "Data de nascimento", Width = 260 });
            dtpNascimento = new DateTimePicker { Width = 260, Format = DateTimePickerFormat.Short };
            formulario.Controls.Add(dtpNascimento);

            txtObjetivo = CriarTextBox(formulario, "Objetivo nutricional");

            Button btnSalvar = CriarBotao("Salvar cliente");
            btnSalvar.Click += BtnSalvarCliente_Click;
            formulario.Controls.Add(btnSalvar);

            Button btnExcluir = CriarBotao("Excluir cliente");
            btnExcluir.Click += BtnExcluirCliente_Click;
            formulario.Controls.Add(btnExcluir);

            Button btnLimpar = CriarBotao("Limpar campos");
            btnLimpar.Click += delegate { LimparCliente(); };
            formulario.Controls.Add(btnLimpar);

            gridClientes = CriarGrid();
            gridClientes.SelectionChanged += GridClientes_SelectionChanged;

            painel.Panel1.Controls.Add(formulario);
            painel.Panel2.Controls.Add(gridClientes);
            aba.Controls.Add(painel);
            return aba;
        }

        private TabPage CriarAbaProdutos()
        {
            TabPage aba = new TabPage("Produtos");
            SplitContainer painel = CriarSplitContainer();

            FlowLayoutPanel formulario = CriarFormulario();
            txtProdutoId = CriarTextBox(formulario, "ID do produto");
            txtProdutoNome = CriarTextBox(formulario, "Nome do produto");
            txtProdutoDescricao = CriarTextBox(formulario, "Descricao");
            txtProdutoPreco = CriarTextBox(formulario, "Preco");
            txtProdutoCategoria = CriarTextBox(formulario, "Categoria");
            txtProdutoEstoque = CriarTextBox(formulario, "Quantidade em estoque");
            txtCalorias = CriarTextBox(formulario, "Calorias");
            txtProteinas = CriarTextBox(formulario, "Proteinas");
            txtCarboidratos = CriarTextBox(formulario, "Carboidratos");
            txtGorduras = CriarTextBox(formulario, "Gorduras totais");

            picProdutoImagem = new PictureBox { Width = 260, Height = 160, BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };
            formulario.Controls.Add(new Label { Text = "Imagem do produto", Width = 260 });
            formulario.Controls.Add(picProdutoImagem);
            btnEscolherImagem = new Button { Text = "Escolher imagem", Width = 120 };
            btnEscolherImagem.Click += BtnEscolherImagem_Click;
            formulario.Controls.Add(btnEscolherImagem);
            btnLimparImagem = new Button { Text = "Limpar imagem", Width = 120 };
            btnLimparImagem.Click += BtnLimparImagem_Click;
            formulario.Controls.Add(btnLimparImagem);

            chkPromocional = new CheckBox { Text = "Produto promocional", Width = 260 };
            chkPromocional.CheckedChanged += delegate { AtualizarPrecoFinalPromocional(); };
            formulario.Controls.Add(chkPromocional);

            txtDesconto = CriarTextBox(formulario, "Desconto (%)");
            txtDesconto.TextChanged += delegate { AtualizarPrecoFinalPromocional(); };
            txtProdutoPreco.TextChanged += delegate { AtualizarPrecoFinalPromocional(); };
            lblPrecoFinal = new Label { Text = "Preco final: R$ 0,00", Width = 260, Height = 24 };
            formulario.Controls.Add(lblPrecoFinal);

            ConfigurarTextBoxInteiro(txtProdutoId);
            ConfigurarTextBoxDecimal(txtProdutoPreco);
            ConfigurarTextBoxInteiro(txtProdutoEstoque);
            ConfigurarTextBoxDecimal(txtCalorias);
            ConfigurarTextBoxDecimal(txtProteinas);
            ConfigurarTextBoxDecimal(txtCarboidratos);
            ConfigurarTextBoxDecimal(txtGorduras);
            ConfigurarTextBoxDecimal(txtDesconto);

            Button btnSalvar = CriarBotao("Salvar produto");
            btnSalvar.Click += BtnSalvarProduto_Click;
            formulario.Controls.Add(btnSalvar);

            Button btnExcluir = CriarBotao("Excluir produto");
            btnExcluir.Click += BtnExcluirProduto_Click;
            formulario.Controls.Add(btnExcluir);

            Button btnLimpar = CriarBotao("Limpar campos");
            btnLimpar.Click += delegate { LimparProduto(); };
            formulario.Controls.Add(btnLimpar);

            gridProdutos = CriarGrid();
            gridProdutos.SelectionChanged += GridProdutos_SelectionChanged;

            painel.Panel1.Controls.Add(formulario);
            painel.Panel2.Controls.Add(gridProdutos);
            aba.Controls.Add(painel);
            return aba;
        }

        private TabPage CriarAbaPedidos()
        {
            TabPage aba = new TabPage("Pedidos");

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 3;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 28)); // itens do novo pedido
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40)); // pedidos cadastrados
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 32)); // detalhes do selecionado

            FlowLayoutPanel formulario = CriarFormulario();
            formulario.Width = 320;

            formulario.Controls.Add(new Label { Text = "Cliente", Width = 260 });
            cmbClientePedido = new ComboBox { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            formulario.Controls.Add(cmbClientePedido);

            formulario.Controls.Add(new Label { Text = "Produto", Width = 260 });
            cmbProdutoPedido = new ComboBox { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            formulario.Controls.Add(cmbProdutoPedido);

            txtQuantidadePedido = CriarTextBox(formulario, "Quantidade");

            Button btnAdicionarItem = CriarBotao("Adicionar item");
            btnAdicionarItem.Click += BtnAdicionarItem_Click;
            formulario.Controls.Add(btnAdicionarItem);

            formulario.Controls.Add(new Label { Text = "Status do pedido", Width = 260 });
            cmbStatusPedido = new ComboBox { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatusPedido.Items.AddRange(new object[] { "Em andamento", "Em preparo", "Saiu para entrega", "Finalizado" });
            cmbStatusPedido.SelectedIndex = 0;
            formulario.Controls.Add(cmbStatusPedido);

            formulario.Controls.Add(new Label { Text = "Forma de pagamento", Width = 260 });
            cmbPagamentoPedido = new ComboBox { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPagamentoPedido.Items.AddRange(new object[] { "Pix", "Cartao", "Dinheiro" });
            cmbPagamentoPedido.SelectedIndex = 0;
            formulario.Controls.Add(cmbPagamentoPedido);

            lblTotalPedido = new Label { Text = "Total: R$ 0,00", Width = 260, Height = 26, Font = new Font(Font, FontStyle.Bold) };
            formulario.Controls.Add(lblTotalPedido);

            Button btnSalvarPedido = CriarBotao("Salvar pedido");
            btnSalvarPedido.Click += BtnSalvarPedido_Click;
            formulario.Controls.Add(btnSalvarPedido);

            Button btnLimparPedido = CriarBotao("Limpar pedido");
            btnLimparPedido.Click += delegate { LimparPedido(); };
            formulario.Controls.Add(btnLimparPedido);

            Button btnAtualizarPedidos = CriarBotao("Atualizar pedidos agora");
            btnAtualizarPedidos.Click += delegate
            {
                pedidoRepository.LimparCacheItens(); // busca os itens de novo
                AtualizarPedidos();
                AtualizarTextoAtualizacaoPedidos();
            };
            formulario.Controls.Add(btnAtualizarPedidos);

            Button btnAtualizarStatus = CriarBotao("Alterar status selecionado");
            btnAtualizarStatus.Click += BtnAtualizarStatusPedido_Click;
            formulario.Controls.Add(btnAtualizarStatus);

            Button btnExcluirPedido = CriarBotao("Excluir pedido selecionado");
            btnExcluirPedido.Click += BtnExcluirPedido_Click;
            formulario.Controls.Add(btnExcluirPedido);

            lblAtualizacaoPedidos = new Label
            {
                Text = "Pedidos atualizam automaticamente a cada 5 segundos.",
                Width = 260,
                Height = 42,
                ForeColor = Color.DimGray
            };
            formulario.Controls.Add(lblAtualizacaoPedidos);

            gridItensPedido = CriarGrid();
            gridPedidos = CriarGrid();
            gridPedidos.SelectionChanged += GridPedidos_SelectionChanged;
            gridPedidos.DataBindingComplete += delegate { FormatarGridPedidos(); };

            // Detalhes do pedido selecionado: resumo em texto + tabela com os itens
            gridDetalhePedido = CriarGrid();
            lblDetalhePedido = new Label
            {
                Dock = DockStyle.Top,
                Height = 58,
                Padding = new Padding(4, 4, 4, 0),
                Text = "Clique em um pedido da lista acima para ver o que foi pedido."
            };
            Panel painelDetalhe = new Panel { Dock = DockStyle.Fill };
            painelDetalhe.Controls.Add(gridDetalhePedido); // Fill (adicionado primeiro)
            painelDetalhe.Controls.Add(lblDetalhePedido);  // Top

            layout.Controls.Add(formulario, 0, 0);
            layout.SetRowSpan(formulario, 3);
            layout.Controls.Add(CriarGrupo("Itens do novo pedido (antes de salvar)", gridItensPedido), 1, 0);
            layout.Controls.Add(CriarGrupo("Pedidos cadastrados (mais recentes primeiro)", gridPedidos), 1, 1);
            layout.Controls.Add(CriarGrupo("Detalhes do pedido selecionado", painelDetalhe), 1, 2);

            aba.Controls.Add(layout);
            return aba;
        }

        private void BtnSalvarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente cliente = new Cliente(
                    ApenasDigitos(txtCpf.Text).Trim(),
                    txtNome.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtTelefone.Text.Trim(),
                    dtpNascimento.Value.Date,
                    txtObjetivo.Text.Trim()
                );

                clienteRepository.CadastrarOuAtualizarCliente(cliente);
                AtualizarClientes();
                LimparCliente();
                MostrarInfo("Cliente salvo com sucesso.");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void BtnExcluirCliente_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCpf.Text))
                {
                    MostrarInfo("Selecione um cliente para excluir.");
                    return;
                }

                clienteRepository.ExcluirCliente(ApenasDigitos(txtCpf.Text).Trim());
                AtualizarClientes();
                LimparCliente();
                MostrarInfo("Cliente excluido com sucesso.");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void BtnSalvarProduto_Click(object sender, EventArgs e)
        {
            try
            {
                Produto produto = CriarProdutoDoFormulario();

                // Se uma nova imagem foi escolhida, salva na pasta Web/imagens/
                if (produto.Imagem != null && produto.Imagem.Length > 0)
                {
                    string caminhoImagem = SalvarImagemProduto(produto.Imagem, produto.NomeProduto);
                    if (caminhoImagem != null)
                    {
                        produto.ImagemUrl = caminhoImagem;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(produtoImagemUrlAtual))
                {
                    // Mantém a imagem antiga se nenhuma nova foi escolhida
                    produto.ImagemUrl = produtoImagemUrlAtual;
                }

                produtoRepository.CadastrarOuAtualizarProduto(produto);
                AtualizarProdutos();
                LimparProduto();
                MostrarInfo("Produto salvo com sucesso.");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void BtnExcluirProduto_Click(object sender, EventArgs e)
        {
            try
            {
                int produtoId = LerInteiro(txtProdutoId.Text, "ID do produto");
                produtoRepository.ExcluirProduto(produtoId);
                AtualizarProdutos();
                LimparProduto();
                MostrarInfo("Produto excluido com sucesso.");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void BtnAdicionarItem_Click(object sender, EventArgs e)
        {
            try
            {
                Produto produto = cmbProdutoPedido.SelectedItem as Produto;
                if (produto == null)
                {
                    MostrarInfo("Cadastre e selecione um produto antes de adicionar.");
                    return;
                }

                int quantidade = LerInteiro(txtQuantidadePedido.Text, "Quantidade");
                if (quantidade <= 0)
                {
                    MostrarInfo("A quantidade deve ser maior que zero.");
                    return;
                }

                itensPedido.Add(new ItemPedidoTela
                {
                    ProdutoId = produto.ProdutoId,
                    Produto = produto.NomeProduto,
                    Quantidade = quantidade,
                    PrecoUnitario = produto.CalcularPrecoFinal(),
                    Subtotal = quantidade * produto.CalcularPrecoFinal(),
                    ProdutoOriginal = produto
                });

                AtualizarItensPedido();
                txtQuantidadePedido.Clear();
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void BtnSalvarPedido_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente cliente = cmbClientePedido.SelectedItem as Cliente;
                if (cliente == null)
                {
                    MostrarInfo("Cadastre e selecione um cliente antes de salvar o pedido.");
                    return;
                }

                if (itensPedido.Count == 0)
                {
                    MostrarInfo("Adicione pelo menos um item ao pedido.");
                    return;
                }

                Pedido pedido = new Pedido();
                pedido.Cliente = cliente;
                pedido.DataHora = DateTime.Now;
                pedido.StatusPedido = cmbStatusPedido.Text;
                pedido.FormaPagamento = cmbPagamentoPedido.Text;

                foreach (ItemPedidoTela itemTela in itensPedido)
                {
                    pedido.Itens.Add(new ItemPedido
                    {
                        Produto = itemTela.ProdutoOriginal,
                        Quantidade = itemTela.Quantidade,
                        PrecoNoMomento = itemTela.PrecoUnitario
                    });
                }

                int pedidoId = pedidoRepository.CadastrarPedido(pedido);
                AtualizarPedidos();
                LimparPedido();
                MostrarInfo("Pedido " + pedidoId + " salvo com sucesso.");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void BtnExcluirPedido_Click(object sender, EventArgs e)
        {
            try
            {
                if (gridPedidos.CurrentRow == null)
                {
                    MostrarInfo("Selecione um pedido na lista inferior.");
                    return;
                }

                PedidoResumo pedido = gridPedidos.CurrentRow.DataBoundItem as PedidoResumo;
                if (pedido == null)
                {
                    return;
                }

                pedidoRepository.ExcluirPedido(pedido.PedidoId);
                AtualizarPedidos();
                MostrarInfo("Pedido excluido com sucesso.");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void BtnAtualizarStatusPedido_Click(object sender, EventArgs e)
        {
            try
            {
                PedidoResumo pedido = ObterPedidoSelecionado();
                if (pedido == null)
                {
                    MostrarInfo("Selecione um pedido na lista inferior.");
                    return;
                }

                pedidoRepository.AtualizarStatusPedido(pedido.PedidoId, cmbStatusPedido.Text);
                AtualizarPedidos();
                AtualizarTextoAtualizacaoPedidos();
                MostrarInfo("Status do pedido " + pedido.PedidoId + " atualizado para " + cmbStatusPedido.Text + ".");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void AtualizacaoPedidosTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                AtualizarPedidos();
                AtualizarTextoAtualizacaoPedidos();
            }
            catch
            {
                atualizacaoPedidosTimer.Stop();
                if (lblAtualizacaoPedidos != null)
                {
                    lblAtualizacaoPedidos.Text = "Atualizacao automatica pausada. Verifique o banco e clique em atualizar.";
                }
            }
        }

        private void GridClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (gridClientes.CurrentRow == null) return;

            Cliente cliente = gridClientes.CurrentRow.DataBoundItem as Cliente;
            if (cliente == null) return;

            txtCpf.Text = cliente.CPF;
            txtNome.Text = cliente.Nome;
            txtEmail.Text = cliente.Email;
            txtTelefone.Text = cliente.Telefone;
            dtpNascimento.Value = cliente.DataNascimento;
            txtObjetivo.Text = cliente.ObjetivoNutricional;
        }

        private void GridProdutos_SelectionChanged(object sender, EventArgs e)
        {
            if (gridProdutos.CurrentRow == null) return;

            Produto produto = gridProdutos.CurrentRow.DataBoundItem as Produto;
            if (produto == null) return;

            txtProdutoId.Text = produto.ProdutoId.ToString();
            txtProdutoNome.Text = produto.NomeProduto;
            txtProdutoDescricao.Text = produto.Descricao;
            txtProdutoPreco.Text = FormatarDecimal(produto.Preco, "0.00");
            txtProdutoCategoria.Text = produto.Categoria;
            txtProdutoEstoque.Text = produto.QtdEstoque.ToString();
            txtCalorias.Text = FormatarDecimal(produto.Calorias, "0.##");
            txtProteinas.Text = FormatarDecimal(produto.Proteinas, "0.##");
            txtCarboidratos.Text = FormatarDecimal(produto.Carboidratos, "0.##");
            txtGorduras.Text = FormatarDecimal(produto.GordurasTotais, "0.##");
            chkPromocional.Checked = false;
            txtDesconto.Text = "0";
            AtualizarPrecoFinalPromocional();

            // Guarda dados da imagem atual
            produtoImagemAtual = produto.Imagem;
            produtoImagemUrlAtual = produto.ImagemUrl;

            // Tenta carregar a imagem do disco (se existir)
            Image imagemCarregada = null;

            if (!string.IsNullOrWhiteSpace(produto.ImagemUrl))
            {
                string pastaWeb = ResolverPastaWeb();
                if (pastaWeb != null)
                {
                    string caminho = System.IO.Path.Combine(pastaWeb, produto.ImagemUrl.Replace("/", "\\"));
                    if (System.IO.File.Exists(caminho))
                    {
                        try { imagemCarregada = Image.FromFile(caminho); }
                        catch { imagemCarregada = null; }
                    }
                }
            }

            // Se não achou no disco, usa os bytes em memória
            if (imagemCarregada == null && produto.Imagem != null)
            {
                imagemCarregada = BytesToImage(produto.Imagem);
            }

            picProdutoImagem.Image = imagemCarregada;
        }

        private Produto CriarProdutoDoFormulario()
        {
            decimal preco = LerDecimal(txtProdutoPreco.Text, "Preco");
            decimal desconto = LerDecimalOpcional(txtDesconto.Text);

            Produto produto;
            if (chkPromocional.Checked && desconto > 0)
            {
                ProdutoPromocional promocional = new ProdutoPromocional();
                promocional.PercentualDesconto = desconto;
                produto = promocional;
            }
            else
            {
                produto = new Produto();
            }

            int.TryParse(txtProdutoId.Text.Trim(), out int produtoId);
            produto.ProdutoId = produtoId;
            produto.NomeProduto = txtProdutoNome.Text.Trim();
            produto.Descricao = txtProdutoDescricao.Text.Trim();
            produto.Preco = preco;
            produto.Categoria = txtProdutoCategoria.Text.Trim();
            produto.QtdEstoque = LerInteiro(txtProdutoEstoque.Text, "Quantidade em estoque");
            produto.Calorias = LerDecimal(txtCalorias.Text, "Calorias");
            produto.Proteinas = LerDecimal(txtProteinas.Text, "Proteinas");
            produto.Carboidratos = LerDecimal(txtCarboidratos.Text, "Carboidratos");
            produto.GordurasTotais = LerDecimal(txtGorduras.Text, "Gorduras totais");
            produto.Imagem = produtoImagemAtual;

            if (string.IsNullOrWhiteSpace(produto.NomeProduto))
            {
                throw new ArgumentException("O nome do produto e obrigatorio.");
            }

            if (produto is ProdutoPromocional)
            {
                produto.Preco = produto.CalcularPrecoFinal();
            }

            return produto;
        }

        private void AtualizarTudo()
        {
            AtualizarClientes();
            AtualizarProdutos();
            AtualizarPedidos();
        }

        private void AtualizarClientes()
        {
            try
            {
                List<Cliente> clientes = clienteRepository.ListarClientesDados();
                gridClientes.DataSource = clientes;
                cmbClientePedido.DataSource = null;
                cmbClientePedido.DisplayMember = "Nome";
                cmbClientePedido.ValueMember = "CPF";
                cmbClientePedido.DataSource = clientes;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar clientes: " + ex.Message);
            }
        }

        private void AtualizarProdutos()
        {
            try
            {
                List<Produto> produtos = produtoRepository.ListarProdutosDados();
                gridProdutos.DataSource = produtos;

                if (gridProdutos.Columns["Imagem"] != null)
                    gridProdutos.Columns["Imagem"].Visible = false;

                cmbProdutoPedido.DataSource = null;
                cmbProdutoPedido.DisplayMember = "NomeProduto";
                cmbProdutoPedido.ValueMember = "ProdutoId";
                cmbProdutoPedido.DataSource = produtos;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro produtos: " + ex.Message);
            }
        }

        private void AtualizarPedidos()
        {
            try
            {
                int pedidoSelecionado = ObterPedidoSelecionadoId();
                List<PedidoResumo> pedidos = pedidoRepository.ListarPedidosDados();

                // Enquanto recarrega, ignora as mudancas de selecao "falsas" da tabela
                recarregandoPedidos = true;
                try
                {
                    gridPedidos.DataSource = pedidos;
                    SelecionarPedido(pedidoSelecionado);
                }
                finally
                {
                    recarregandoPedidos = false;
                }

                MostrarDetalhesPedido(ObterPedidoSelecionado());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro pedidos: " + ex.Message);
            }
        }

        private void GridPedidos_SelectionChanged(object sender, EventArgs e)
        {
            if (recarregandoPedidos) return;
            MostrarDetalhesPedido(ObterPedidoSelecionado());
        }

        // Preenche a area "Detalhes do pedido selecionado"
        private void MostrarDetalhesPedido(PedidoResumo pedido)
        {
            if (gridDetalhePedido == null) return;

            if (pedido == null)
            {
                lblDetalhePedido.Text = "Clique em um pedido da lista acima para ver o que foi pedido.";
                gridDetalhePedido.DataSource = null;
                return;
            }

            lblDetalhePedido.Text =
                "Pedido nº " + pedido.PedidoId + "  |  Cliente: " + pedido.Cliente +
                "  |  CPF: " + pedido.ClienteCpf + "\n" +
                "Data: " + pedido.Data + " às " + pedido.Hora +
                "  |  Status: " + pedido.StatusPedido +
                "  |  Pagamento: " + pedido.FormaPagamento +
                "  |  Total: R$ " + pedido.ValorTotal.ToString("N2");

            if (pedido.Itens == null)
            {
                gridDetalhePedido.DataSource = null;
                lblDetalhePedido.Text += "\nNao foi possivel carregar os itens. Clique em \"Atualizar pedidos agora\".";
                return;
            }

            // Mesma lista de antes (atualizacao automatica): nao recarrega, para nao piscar
            if (gridDetalhePedido.DataSource == pedido.Itens) return;

            gridDetalhePedido.DataSource = pedido.Itens;
            FormatarColunaDinheiro(gridDetalhePedido, "PrecoNoMomento");
            FormatarColunaDinheiro(gridDetalhePedido, "Subtotal");
        }

        private void FormatarGridPedidos()
        {
            FormatarColunaDinheiro(gridPedidos, "ValorTotal");

            // "O que foi pedido" ganha mais espaco que as outras colunas
            DataGridViewColumn colunaItens = gridPedidos.Columns["ItensTexto"];
            if (colunaItens != null)
            {
                // Mesmo cuidado do CriarGrid: desliga o Fill enquanto ajusta
                var modoAnterior = gridPedidos.AutoSizeColumnsMode;
                gridPedidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                colunaItens.FillWeight = 250;
                colunaItens.MinimumWidth = Math.Max(colunaItens.MinimumWidth, 220);

                gridPedidos.AutoSizeColumnsMode = modoAnterior;
            }
        }

        private void FormatarColunaDinheiro(DataGridView grid, string coluna)
        {
            if (grid.Columns[coluna] != null)
            {
                grid.Columns[coluna].DefaultCellStyle.Format = "N2";
                grid.Columns[coluna].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        // Caixa com titulo em volta de uma tabela (deixa a tela mais facil de entender)
        private GroupBox CriarGrupo(string titulo, Control conteudo)
        {
            GroupBox grupo = new GroupBox
            {
                Text = titulo,
                Dock = DockStyle.Fill,
                Font = new Font(Font, FontStyle.Bold),
                Padding = new Padding(6)
            };
            conteudo.Font = Font; // conteudo com fonte normal (so o titulo em negrito)
            conteudo.Dock = DockStyle.Fill;
            grupo.Controls.Add(conteudo);
            return grupo;
        }

        private PedidoResumo ObterPedidoSelecionado()
        {
            if (gridPedidos == null || gridPedidos.CurrentRow == null) return null;
            return gridPedidos.CurrentRow.DataBoundItem as PedidoResumo;
        }

        private int ObterPedidoSelecionadoId()
        {
            PedidoResumo pedido = ObterPedidoSelecionado();
            return pedido == null ? 0 : pedido.PedidoId;
        }

        private void SelecionarPedido(int pedidoId)
        {
            if (pedidoId <= 0 || gridPedidos == null) return;

            foreach (DataGridViewRow linha in gridPedidos.Rows)
            {
                PedidoResumo pedido = linha.DataBoundItem as PedidoResumo;
                if (pedido != null && pedido.PedidoId == pedidoId)
                {
                    linha.Selected = true;
                    gridPedidos.CurrentCell = linha.Cells[0];
                    return;
                }
            }
        }

        private void AtualizarTextoAtualizacaoPedidos()
        {
            if (lblAtualizacaoPedidos != null)
            {
                lblAtualizacaoPedidos.Text = "Pedidos atualizados em " + DateTime.Now.ToString("HH:mm:ss") + ". Atualizacao automatica ativa.";
            }
        }

        private void AtualizarItensPedido()
        {
            gridItensPedido.DataSource = null;
            gridItensPedido.DataSource = itensPedido;

            if (gridItensPedido.Columns["ProdutoOriginal"] != null)
            {
                gridItensPedido.Columns["ProdutoOriginal"].Visible = false;
            }
            FormatarColunaDinheiro(gridItensPedido, "PrecoUnitario");
            FormatarColunaDinheiro(gridItensPedido, "Subtotal");

            Pedido pedido = new Pedido();
            foreach (ItemPedidoTela itemTela in itensPedido)
            {
                pedido.Itens.Add(new ItemPedido
                {
                    Produto = itemTela.ProdutoOriginal,
                    Quantidade = itemTela.Quantidade,
                    PrecoNoMomento = itemTela.PrecoUnitario
                });
            }

            lblTotalPedido.Text = "Total: R$ " + pedidoService.CalcularTotalPedido(pedido).ToString("0.00");
        }

        private void AtualizarPrecoFinalPromocional()
        {
            decimal preco = LerDecimalOpcional(txtProdutoPreco.Text);
            decimal desconto = LerDecimalOpcional(txtDesconto.Text);

            Produto produto;
            if (chkPromocional.Checked && desconto > 0)
            {
                produto = new ProdutoPromocional
                {
                    Preco = preco,
                    PercentualDesconto = desconto
                };
            }
            else
            {
                produto = new Produto { Preco = preco };
            }

            lblPrecoFinal.Text = "Preco final: R$ " + FormatarDecimal(produto.CalcularPrecoFinal(), "0.00");
        }

        private void LimparCliente()
        {
            txtCpf.Clear();
            txtNome.Clear();
            txtEmail.Clear();
            txtTelefone.Clear();
            dtpNascimento.Value = DateTime.Today;
            txtObjetivo.Clear();
        }

        private void LimparProduto()
        {
            txtProdutoId.Clear();
            txtProdutoNome.Clear();
            txtProdutoDescricao.Clear();
            txtProdutoPreco.Clear();
            txtProdutoCategoria.Clear();
            txtProdutoEstoque.Clear();
            txtCalorias.Clear();
            txtProteinas.Clear();
            txtCarboidratos.Clear();
            txtGorduras.Clear();
            chkPromocional.Checked = false;
            txtDesconto.Clear();
            picProdutoImagem.Image = null;
            produtoImagemAtual = null;
            produtoImagemUrlAtual = null;
            AtualizarPrecoFinalPromocional();
        }

        private void LimparPedido()
        {
            itensPedido.Clear();
            AtualizarItensPedido();
            txtQuantidadePedido.Clear();
            if (cmbStatusPedido.Items.Count > 0) cmbStatusPedido.SelectedIndex = 0;
            if (cmbPagamentoPedido.Items.Count > 0) cmbPagamentoPedido.SelectedIndex = 0;
        }

        private SplitContainer CriarSplitContainer()
        {
            SplitContainer painel = new SplitContainer();
            painel.Dock = DockStyle.Fill;
            painel.FixedPanel = FixedPanel.Panel1;
            painel.SplitterDistance = 320;
            return painel;
        }

        private FlowLayoutPanel CriarFormulario()
        {
            FlowLayoutPanel formulario = new FlowLayoutPanel();
            formulario.Dock = DockStyle.Fill;
            formulario.FlowDirection = FlowDirection.TopDown;
            formulario.WrapContents = false;
            formulario.AutoScroll = true;
            formulario.Padding = new Padding(14);
            return formulario;
        }

        private TextBox CriarTextBox(FlowLayoutPanel formulario, string rotulo)
        {
            formulario.Controls.Add(new Label { Text = rotulo, Width = 260 });
            TextBox textBox = new TextBox { Width = 260 };
            formulario.Controls.Add(textBox);
            return textBox;
        }

        private void ConfigurarTextBoxInteiro(TextBox textBox)
        {
            textBox.KeyPress += delegate (object sender, KeyPressEventArgs e)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };
        }

        private void ConfigurarTextBoxDecimal(TextBox textBox)
        {
            textBox.KeyPress += delegate (object sender, KeyPressEventArgs e)
            {
                bool separadorDecimal = e.KeyChar == ',' || e.KeyChar == '.';
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && !separadorDecimal)
                {
                    e.Handled = true;
                    return;
                }

                if (separadorDecimal && (textBox.Text.Contains(",") || textBox.Text.Contains(".")))
                    e.Handled = true;
            };

            textBox.Leave += delegate
            {
                if (string.IsNullOrWhiteSpace(textBox.Text)) return;
                decimal numero;
                if (TryParseDecimalBrasileiro(textBox.Text, out numero))
                    textBox.Text = FormatarDecimal(numero, "0.##");
            };
        }

        private Button CriarBotao(string texto)
        {
            return new Button
            {
                Text = texto,
                Width = 260,
                Height = 34,
                Margin = new Padding(3, 10, 3, 3)
            };
        }

        private DataGridView CriarGrid()
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ScrollBars = ScrollBars.Both,
                RowHeadersVisible = false,
                BackgroundColor = SystemColors.Window
            };

            // Cada coluna tem largura minima. Se a tela for pequena, em vez de
            // espremer o texto aparece a barra de rolagem horizontal.
            // Obs: mudar MinimumWidth com a tabela em modo "Fill" pode causar
            // NullReferenceException dentro do DataGridView. Por isso desligamos
            // o Fill, ajustamos as colunas e ligamos de novo.
            grid.DataBindingComplete += delegate
            {
                var modoAnterior = grid.AutoSizeColumnsMode;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                foreach (DataGridViewColumn coluna in grid.Columns)
                {
                    int larguraTitulo = TextRenderer.MeasureText(
                        coluna.HeaderText,
                        grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font).Width + 24;

                    coluna.MinimumWidth = Math.Max(coluna.MinimumWidth, Math.Max(80, larguraTitulo));
                }

                grid.AutoSizeColumnsMode = modoAnterior;
            };

            return grid;
        }

        private int LerInteiro(string valor, string campo)
        {
            int numero;
            if (!int.TryParse(valor.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out numero))
                throw new ArgumentException("Informe um numero inteiro valido para " + campo + ".");
            return numero;
        }

        private decimal LerDecimal(string valor, string campo)
        {
            decimal numero;
            if (!TryParseDecimalBrasileiro(valor, out numero))
                throw new ArgumentException("Informe um numero decimal valido para " + campo + ".");
            return numero;
        }

        private decimal LerDecimalOpcional(string valor)
        {
            decimal numero;
            if (!TryParseDecimalBrasileiro(valor, out numero)) return 0;
            return numero;
        }

        private bool TryParseDecimalBrasileiro(string valor, out decimal numero)
        {
            string texto = (valor ?? "").Trim().Replace(".", ",");
            return decimal.TryParse(texto, NumberStyles.Number, new CultureInfo("pt-BR"), out numero);
        }

        private string FormatarDecimal(decimal valor, string formato)
        {
            return valor.ToString(formato, new CultureInfo("pt-BR"));
        }

        private void BtnEscolherImagem_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dlg = new OpenFileDialog())
                {
                    dlg.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp|Todos|*.*";
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        Image img = Image.FromFile(dlg.FileName);
                        picProdutoImagem.Image = img;
                        produtoImagemAtual = ImageToBytes(img);
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void BtnLimparImagem_Click(object sender, EventArgs e)
        {
            picProdutoImagem.Image = null;
            produtoImagemAtual = null;
            produtoImagemUrlAtual = null;
        }

        private byte[] ImageToBytes(Image img)
        {
            if (img == null) return null;
            using (var ms = new System.IO.MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private Image BytesToImage(byte[] data)
        {
            if (data == null) return null;
            try
            {
                using (var ms = new System.IO.MemoryStream(data))
                {
                    return Image.FromStream(ms);
                }
            }
            catch
            {
                return null;
            }
        }

        private void TxtCpf_Leave(object sender, EventArgs e)
        {
            string digitos = ApenasDigitos(txtCpf.Text);
            if (string.IsNullOrWhiteSpace(digitos) || digitos.Length != 11)
                errorProvider.SetError(txtCpf, "CPF invalido. Informe 11 digitos.");
            else
                errorProvider.SetError(txtCpf, "");
        }

        private string ApenasDigitos(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return string.Empty;
            var sb = new System.Text.StringBuilder();
            foreach (char c in texto)
            {
                if (char.IsDigit(c)) sb.Append(c);
            }
            return sb.ToString();
        }

        private void MostrarErro(Exception ex)
        {
            MessageBox.Show("Nao foi possivel concluir a operacao.\n\n" + ex.Message,
                "Nutri-o Delivery", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void MostrarInfo(string mensagem)
        {
            MessageBox.Show(mensagem, "Nutri-o Delivery", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private class ItemPedidoTela
        {
            [System.ComponentModel.Browsable(false)]
            public int ProdutoId { get; set; }

            [System.ComponentModel.DisplayName("Produto")]
            public string Produto { get; set; }

            [System.ComponentModel.DisplayName("Quantidade")]
            public int Quantidade { get; set; }

            [System.ComponentModel.DisplayName("Preço unitário (R$)")]
            public decimal PrecoUnitario { get; set; }

            [System.ComponentModel.DisplayName("Subtotal (R$)")]
            public decimal Subtotal { get; set; }

            [System.ComponentModel.Browsable(false)]
            public Produto ProdutoOriginal { get; set; }
        }

        // ═══════════════════════════════════════════════════════════
        // IMAGENS
        // ═══════════════════════════════════════════════════════════

        private string SalvarImagemProduto(byte[] imagemBytes, string nomeProduto)
        {
            if (imagemBytes == null || imagemBytes.Length == 0)
                return null;

            string pastaWeb = ResolverPastaWeb();
            if (pastaWeb == null)
                throw new Exception("Nao foi possivel localizar a pasta Web.");

            string pastaImagens = System.IO.Path.Combine(pastaWeb, "imagens");
            System.IO.Directory.CreateDirectory(pastaImagens);

            string nomeArquivo = "produto_" + Slugify(nomeProduto) + ".png";
            string caminhoCompleto = System.IO.Path.Combine(pastaImagens, nomeArquivo);

            System.IO.File.WriteAllBytes(caminhoCompleto, imagemBytes);

            return "imagens/" + nomeArquivo;
        }

        private string Slugify(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return "sem_nome";

            var normalizado = texto.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder();
            foreach (char c in normalizado)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)
                    != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            string resultado = sb.ToString().ToLowerInvariant();
            resultado = System.Text.RegularExpressions.Regex.Replace(resultado, @"[^a-z0-9]+", "_");
            resultado = resultado.Trim('_');

            return string.IsNullOrEmpty(resultado) ? "sem_nome" : resultado;
        }

        private string ResolverPastaWeb()
        {
            string[] tentativas = new string[] {
                // Primeiro a pasta Web do PROJETO (onde ficam as imagens de verdade);
                // a copia em bin\Debug\Web fica por ultimo.
                System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Web")),
                System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Web")),
                System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "Web")),
                System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "..", "Web")),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Web")
            };

            foreach (string caminho in tentativas)
            {
                if (System.IO.Directory.Exists(caminho))
                    return caminho;
            }

            return null;
        }
    }
}