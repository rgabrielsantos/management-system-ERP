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

    // inicio/fim opcionais; fim é inclusivo (vai até 23:59:59 do dia). Ordena da mais antiga para a mais nova.
    private List<Vendas> Filtrar(DateTime? inicio, DateTime? fim)
    {
        var vendas = _service.GetAll();
        if (inicio.HasValue) vendas = vendas.Where(v => v.Data_venda >= inicio.Value.Date);
        if (fim.HasValue) vendas = vendas.Where(v => v.Data_venda < fim.Value.Date.AddDays(1));
        return vendas.OrderBy(v => v.Data_venda).ThenBy(v => v.Id_venda).ToList();
    }

    private static bool PeriodoInvalido(DateTime? inicio, DateTime? fim)
        => inicio.HasValue && fim.HasValue && inicio.Value.Date > fim.Value.Date;

    [HttpGet]
    public IActionResult GetAll()
    {
        var produtos = _service.GetAll();
        return Ok(produtos);
    }

    // GET /api/vendas/exportar?formato=xlsx&inicio=2026-11-01&fim=2026-11-30   (xlsx, csv ou pdf)
    [HttpGet("exportar")]
    public IActionResult Exportar(
        [FromQuery] string formato = "xlsx",
        [FromQuery] DateTime? inicio = null,
        [FromQuery] DateTime? fim = null)
    {
        if (PeriodoInvalido(inicio, fim))
            return BadRequest(new { mensagem = "A data inicial não pode ser depois da data final." });

        if (string.Equals(formato, "pdf", StringComparison.OrdinalIgnoreCase))
            return ResumoPdf(inicio, fim);

        if (!_export.FormatoValido(formato))
            return BadRequest(new { mensagem = "Formato inválido. Use xlsx, csv ou pdf." });

        if (string.Equals(formato, "xlsx", StringComparison.OrdinalIgnoreCase))
        {
            var planilha = _export.RelatorioVendasXlsx(Filtrar(inicio, fim), inicio, fim);
            return File(planilha.Bytes, planilha.ContentType, planilha.NomeArquivo);
        }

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

    // GET /api/vendas/resumo/pdf?inicio=2026-11-01&fim=2026-11-30
    [HttpGet("resumo/pdf")]
    public IActionResult ResumoPdf(
        [FromQuery] DateTime? inicio = null,
        [FromQuery] DateTime? fim = null)
    {
        if (PeriodoInvalido(inicio, fim))
            return BadRequest(new { mensagem = "A data inicial não pode ser depois da data final." });

        var vendas = Filtrar(inicio, fim);
        var pdf = _pdf.ResumoVendas(vendas, inicio, fim);
        return File(pdf, "application/pdf", $"vendas-{Formatadores.PeriodoArquivo(inicio, fim)}.pdf");
    }

    // GET /api/vendas/5/comprovante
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
            return BadRequest(new { mensagem = ex.Message });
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
            return BadRequest(new { mensagem = ex.Message });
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
