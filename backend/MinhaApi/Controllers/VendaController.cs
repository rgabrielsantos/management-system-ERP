using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaApi.DTO;
using MinhaApi.Models;
using MinhaApi.Services;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[Route("api/vendas")]
public class VendaController : ControllerBase
{
    private readonly IVendaService _service;
    private readonly IClienteService _clientes;
    private readonly IExportService _export;
    private readonly IPdfService _pdf;

    public VendaController(
        IVendaService service,
        IClienteService clientes,
        IExportService export,
        IPdfService pdf)
    {
        _service = service;
        _clientes = clientes;
        _export = export;
        _pdf = pdf;
    }

    // inicio/fim opcionais; fim é inclusivo (vai até 23:59:59 do dia)
    private IEnumerable<Vendas> Filtrar(DateTime? inicio, DateTime? fim)
    {
        var vendas = _service.GetAll();
        if (inicio.HasValue) vendas = vendas.Where(v => v.Data_venda >= inicio.Value.Date);
        if (fim.HasValue) vendas = vendas.Where(v => v.Data_venda < fim.Value.Date.AddDays(1));
        return vendas;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var produtos = _service.GetAll();
        return Ok(produtos);
    }

    // GET /api/venda/exportar?formato=xlsx&inicio=2026-11-01&fim=2026-11-30
    [HttpGet("exportar")]
    public IActionResult Exportar(
        [FromQuery] string formato = "xlsx",
        [FromQuery] DateTime? inicio = null,
        [FromQuery] DateTime? fim = null)
    {
        if (!_export.FormatoValido(formato))
            return BadRequest(new { message = "Formato inválido. Use xlsx ou csv." });

        var dados = Filtrar(inicio, fim).Select(v => new
        {
            Id = v.Id_venda,
            Data = v.Data_venda,
            Cliente = v.nomeCliente,
            Produto = v.nomeProduto,
            v.Quantidade,
            ValorFinal = v.Valor_final
        });

        var arquivo = _export.Gerar(dados, "vendas", formato);
        return File(arquivo.Bytes, arquivo.ContentType, arquivo.NomeArquivo);
    }

    // GET /api/venda/resumo/pdf?inicio=2026-11-01&fim=2026-11-30
    [HttpGet("resumo/pdf")]
    public IActionResult ResumoPdf(
        [FromQuery] DateTime? inicio = null,
        [FromQuery] DateTime? fim = null)
    {
        var vendas = Filtrar(inicio, fim).ToList();
        var pdf = _pdf.ResumoVendas(vendas, inicio, fim);
        return File(pdf, "application/pdf", $"resumo-vendas-{DateTime.Now:yyyyMMdd-HHmm}.pdf");
    }

    // GET /api/venda/5/comprovante
    [HttpGet("{id}/comprovante")]
    public IActionResult Comprovante(int id)
    {
        var venda = _service.GetById(id);
        if (venda == null) return NotFound();

        var cliente = _clientes.GetById(venda.Id_cliente);
        var pdf = _pdf.ComprovanteVenda(venda, cliente);
        return File(pdf, "application/pdf", $"comprovante-venda-{id}.pdf");
    }

    [HttpPost]
    public IActionResult Create([FromBody] VendaRequest vendas)
    {
        if (!ModelState.IsValid) return BadRequest();

        try
        {
            var criado = _service.Create(vendas);
            return Ok(criado);
        }
        catch (ArgumentException ex)
        {
            // Cliente/produto inexistente, estoque, quantidade inválida -> 400 (antes dava 500)
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] VendaRequest venda)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var atualizada = _service.Update(id, venda);
            return atualizada == null ? NotFound() : Ok(atualizada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var vendas = _service.GetById(id);
        if (vendas == null) return NotFound();
        return Ok(vendas);
    }
}
