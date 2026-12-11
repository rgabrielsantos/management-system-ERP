using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using MinhaApi.DTO;
using MinhaApi.Hubs;
using MinhaApi.Models;
using MinhaApi.Repositories;
using MinhaApi.Services;

public class VendaService : IVendaService
{
    private readonly IVendaRepository _repo;
    private readonly IProdutoRepository _produtoRepo;
    private readonly IClienteRepository _clienteRepo;
    private readonly IEmailService _email;
    private readonly IFilaEmail _fila;
    private readonly EmailSettings _emailCfg;
    private readonly IPdfService _pdf;
    private readonly ILogger<VendaService> _logger;
    private readonly IHubContext<VendasHub> _hubContext;

    public VendaService(
        IVendaRepository repo,
        IProdutoRepository produtoRepo,
        IClienteRepository clienteRepo,
        IEmailService email,
        IFilaEmail fila,
        IOptions<EmailSettings> emailCfg,
        IPdfService pdf,
        ILogger<VendaService> logger,
        IHubContext<VendasHub> hubContext)
    {
        _repo = repo;
        _produtoRepo = produtoRepo;
        _clienteRepo = clienteRepo;
        _email = email;
        _fila = fila;
        _emailCfg = emailCfg.Value;
        _pdf = pdf;
        _logger = logger;
        _hubContext = hubContext;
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
        var (statusEmail, destino) = AgendarComprovanteEmail(cliente, retorno);

        // Notifica o dashboard em tempo real sem travar a resposta da venda
        _ = NotificarNovaVendaAsync(retorno);

        return new VendaResponse
        {
            nomeCliente = retorno.nomeCliente,
            Data_venda = retorno.Data_venda,
            Id_venda = retorno.Id_venda,
            nomeProduto = retorno.nomeProduto,
            Valor_final = retorno.Valor_final,
            EmailComprovante = statusEmail,
            EmailDestino = destino,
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

    // A venda já está gravada: o e-mail vai para a fila e é enviado em segundo plano
    // (com novas tentativas). Nada aqui pode derrubar a resposta da venda.
    private (string Status, string? Destino) AgendarComprovanteEmail(Cliente cliente, Vendas venda)
    {
        if (!_email.Ativo) return ("desativado", null);
        if (string.IsNullOrWhiteSpace(cliente.Email)) return ("sem-email", null);

        try
        {
            var conteudo = ComprovanteEmail.Montar(cliente, venda, _emailCfg.NomeRemetente, DateTime.Now);
            var pdf = _pdf;
            var agendado = _fila.Enfileirar(new EmailPendente(
                cliente.Email,
                conteudo,
                () => new EmailAnexo($"comprovante-venda-{venda.Id_venda}.pdf", pdf.ComprovanteVenda(venda, cliente), "application/pdf"),
                $"comprovante da venda {venda.Id_venda} (cliente {cliente.Id})"));

            if (agendado) return ("enviando", cliente.Email);
            _logger.LogWarning("Fila de e-mail cheia: comprovante da venda {IdVenda} não foi enviado.", venda.Id_venda);
            return ("fila-cheia", null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao preparar o e-mail da venda {IdVenda}.", venda.Id_venda);
            return ("fila-cheia", null);
        }
    }

    private async Task NotificarNovaVendaAsync(Vendas venda)
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("NovaVendaRegistrada", new
            {
                id = venda.Id_venda,
                valorTotal = venda.Valor_final,
                data = venda.Data_venda
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha ao notificar venda #{IdVenda} via SignalR.", venda.Id_venda);
        }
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