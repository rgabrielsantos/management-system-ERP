
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaApi.Models;
using MinhaApi.Services;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[Route("api/clientes")]
public class ClienteController :
ControllerBase
{
    private readonly IClienteService _service;
    private readonly IExportService _export;

    public ClienteController(IClienteService service, IExportService export)
    {
        _service = service;
        _export = export;
    }

    [HttpGet]

    public IActionResult GetAll()
    {
        var clientes = _service.GetAll();
        return Ok(clientes);
    }

        // GET /api/cliente/exportar?formato=xlsx   (ou csv)
    [HttpGet("exportar")]
    public IActionResult Exportar([FromQuery] string formato = "xlsx")
    {
        if (!_export.FormatoValido(formato))
            return BadRequest(new { message = "Formato inválido. Use xlsx ou csv." });

        var dados = _service.GetAll().Select(c => new
        {
            c.Id,
            c.Nome,
            c.Email,
            Cpf = Formatadores.Cpf(c.Cpf),
            Endereco = Formatadores.Endereco(c.Endereco),
            c.Ativo
        });

        var arquivo = _export.Gerar(dados, "clientes", formato);
        return File(arquivo.Bytes, arquivo.ContentType, arquivo.NomeArquivo);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var cliente = _service.GetById(id);
        if (cliente == null) return NotFound();
        return Ok(cliente);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Cliente cliente)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        Cliente? criado;
        try { criado = _service.Create(cliente); }
        catch (ArgumentException e) { return BadRequest(new { mensagem = e.Message }); }

        return CreatedAtAction(nameof(GetById),
        new
        {
            id = criado
        }, criado);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Cliente cliente)
    {
        Cliente? atualizado;
        try { atualizado = _service.Update(id, cliente); }
        catch (ArgumentException e) { return BadRequest(new { mensagem = e.Message }); }

        if (atualizado == null) return NotFound();

        return Ok(atualizado);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deletado = _service.Delete(id);

        if (!deletado) return NotFound();

        return NoContent();
    }
}
