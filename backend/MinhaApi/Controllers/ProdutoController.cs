using MinhaApi.Models;
using MinhaApi.Services;
using MinhaApi.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[Route("api/produtos")]
public class ProdutoController
    : ControllerBase
{
    private readonly IProdutoService _service;
    private readonly IExportService _export;
    private readonly LocalImageStorage _imagens;

    public ProdutoController(IProdutoService service, IExportService export, LocalImageStorage imagens)
    {
        _service = service;
        _export = export;
        _imagens = imagens;
    }

    // GET /api/produto
    [HttpGet]
    public IActionResult GetAll()
    {
        var produtos = _service.GetAll().Select(ComFotoPublica);
        return Ok(produtos);
    }

        // GET /api/produto/exportar?formato=xlsx   (ou csv)
    [HttpGet("exportar")]
    public IActionResult Exportar([FromQuery] string formato = "xlsx")
    {
        if (!_export.FormatoValido(formato))
            return BadRequest(new { message = "Formato inválido. Use xlsx ou csv." });

        var dados = _service.GetAll().Select(p => new
        {
            p.Id,
            p.Nome,
            p.Preco,
            p.Estoque,
            p.Ativo
        });

        var arquivo = _export.Gerar(dados, "produtos", formato);
        return File(arquivo.Bytes, arquivo.ContentType, arquivo.NomeArquivo);
    }

    // GET /api/produto/1
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var produto = _service.GetById(id);
        if (produto == null)
            return NotFound();
        return Ok(ComFotoPublica(produto));
    }

    // POST /api/produto
[HttpPost]
public async Task<IActionResult> Create([FromForm] ProdutoForm form, CancellationToken cancellationToken)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    try
    {
        var criado = new Produto
        {
            Nome = form.Nome.Trim(),
            FornecedorId = form.FornecedorId,
            Preco = form.Preco,
            Estoque = form.Estoque,
            Ativo = form.Ativo,
            FotoUrl = await _imagens.SalvarAsync(form.Foto, cancellationToken)
        };
        _service.Create(criado);

        return CreatedAtAction(nameof(GetById), new { id = criado.Id }, ComFotoPublica(criado));
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}

// PUT /api/produto/1
[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, [FromForm] ProdutoForm form, CancellationToken cancellationToken)
{
    var existente = _service.GetById(id);
    if (existente == null) return NotFound();

    try
    {
        existente.Nome = form.Nome.Trim();
        existente.FornecedorId = form.FornecedorId;
        existente.Preco = form.Preco;
        existente.Estoque = form.Estoque;
        existente.Ativo = form.Ativo;
        existente.FotoUrl = await _imagens.SalvarAsync(form.Foto, cancellationToken) ?? existente.FotoUrl;
        var atualizado = _service.Update(id, existente);

        return Ok(atualizado == null ? null : ComFotoPublica(atualizado));
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}

private Produto ComFotoPublica(Produto produto)
{
    if (!string.IsNullOrWhiteSpace(produto.FotoUrl))
        produto.FotoUrl = $"{Request.Scheme}://{Request.Host}{produto.FotoUrl}";
    return produto;
}

// DELETE /api/produto/1
[HttpDelete("{id}")]
public IActionResult Delete(int id)
{
    var deletado = _service.Delete(id);

    if (!deletado)
        return NotFound();

    return NoContent();
}

}
