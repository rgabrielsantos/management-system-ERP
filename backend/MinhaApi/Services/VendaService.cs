using System.Globalization;
using System.Net;
using MinhaApi.Models;
using MinhaApi.Repositories;
using MinhaApi.Services;
using MinhaApi.DTO;

public class VendaService : IVendaService
{
    private readonly IVendaRepository _repo;
    private readonly IProdutoRepository _produtoRepo;
    private readonly IClienteRepository _clienteRepo;
    private readonly IEmailService _email;
    private readonly IPdfService _pdf;
    private readonly ILogger<VendaService> _logger;

    public VendaService(
        IVendaRepository repo,
        IProdutoRepository produto,
        IClienteRepository cliente,
        IEmailService email,
        IPdfService pdf,
        ILogger<VendaService> logger)
    {
        _repo = repo;
        _produtoRepo = produto;
        _clienteRepo = cliente;
        _email = email;
        _pdf = pdf;
        _logger = logger;
    }

    public VendaResponse Create(VendaRequest venda)
    {
        if (venda.Quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero");

        // Guarda o cliente (antes só se conferia se existia) para ter o e-mail
        var cliente = _clienteRepo.GetById(venda.Id_cliente);
        if (cliente == null)
        {
            throw new ArgumentException("Cliente não existe");
        }

        Produto? produto = _produtoRepo.GetById(venda.Id_produto);

        if (produto == null)
        {
            throw new ArgumentException("Produto não existe");
        }

        if (produto.Estoque < venda.Quantidade)
        {
            throw new ArgumentException("Estoque vazio");
        }

        Vendas vendaModel = new Vendas();
        vendaModel.Valor_final = produto.Preco * venda.Quantidade;
        vendaModel.Id_cliente = venda.Id_cliente;
        vendaModel.Id_produto = venda.Id_produto;
        vendaModel.Quantidade = venda.Quantidade;
        vendaModel.Data_venda = DateTime.Now;

        if (!_repo.AddComBaixaEstoque(vendaModel))
            throw new ArgumentException("Estoque insuficiente. Atualize os dados e tente novamente.");

        var retorno = _repo.GetById(vendaModel.Id_venda)
            ?? throw new InvalidOperationException("A venda foi registrada, mas não foi possível carregá-la.");

        // Venda já está gravada: o e-mail nunca pode derrubar a resposta
        EnviarComprovanteEmail(cliente, retorno);

        return new VendaResponse
        {
            nomeCliente = retorno.nomeCliente,
            Data_venda = retorno.Data_venda,
            Id_venda = retorno.Id_venda,
            nomeProduto = retorno.nomeProduto,
            Valor_final = retorno.Valor_final,
        };
    }

    public VendaResponse? Update(int id, VendaRequest venda)
    {
        var existente = _repo.GetById(id);
        if (existente == null) return null;
        if (venda.Quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.");
        if (_clienteRepo.GetById(venda.Id_cliente) == null)
            throw new ArgumentException("Cliente não existe.");
        var produto = _produtoRepo.GetById(venda.Id_produto)
            ?? throw new ArgumentException("Produto não existe.");

        existente.Id_cliente = venda.Id_cliente;
        existente.Id_produto = venda.Id_produto;
        existente.Quantidade = venda.Quantidade;
        existente.Valor_final = produto.Preco * venda.Quantidade;

        if (!_repo.UpdateComAjusteEstoque(existente))
            throw new ArgumentException("Estoque insuficiente. Atualize os dados e tente novamente.");

        var atualizada = _repo.GetById(id)
            ?? throw new InvalidOperationException("A venda foi atualizada, mas não foi possível carregá-la.");
        return new VendaResponse
        {
            Id_venda = atualizada.Id_venda,
            Data_venda = atualizada.Data_venda,
            Valor_final = atualizada.Valor_final,
            nomeCliente = atualizada.nomeCliente,
            nomeProduto = atualizada.nomeProduto
        };
    }

    // Roda em segundo plano: a API responde sem esperar o SMTP.
    // Se o app reiniciar no meio do envio, aquele e-mail se perde (fica só no log).
    private void EnviarComprovanteEmail(Cliente cliente, Vendas venda)
    {
        if (!_email.Ativo || string.IsNullOrWhiteSpace(cliente.Email)) return;

        var email = _email;
        var pdf = _pdf;
        var logger = _logger;

        _ = Task.Run(async () =>
        {
            try
            {
                var bytes = pdf.ComprovanteVenda(venda, cliente);

                var nome = WebUtility.HtmlEncode(cliente.Nome);
                var corpo = $@"
                    <p>Olá, {nome}!</p>
                    <p>Sua compra foi registrada com sucesso. O comprovante está em anexo.</p>
                    <ul>
                      <li><b>Venda nº:</b> {venda.Id_venda}</li>
                      <li><b>Produto:</b> {WebUtility.HtmlEncode(venda.nomeProduto)}</li>
                      <li><b>Quantidade:</b> {venda.Quantidade}</li>
                      <li><b>Total:</b> {venda.Valor_final.ToString("C", new CultureInfo("pt-BR"))}</li>
                    </ul>
                    <p>Obrigado pela preferência.</p>";

                await email.EnviarAsync(
                    cliente.Email,
                    $"Comprovante da venda nº {venda.Id_venda}",
                    corpo,
                    new EmailAnexo($"comprovante-{venda.Id_venda}.pdf", bytes, "application/pdf"));
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Falha ao enviar e-mail da venda {IdVenda} para o cliente {IdCliente}",
                    venda.Id_venda, cliente.Id);
            }
        });
    }

    public IEnumerable<Vendas> GetAll()
    {
        return _repo.GetAll();
    }

    public Vendas? GetById(int id)
    {
        return _repo.GetById(id);
    }
}
