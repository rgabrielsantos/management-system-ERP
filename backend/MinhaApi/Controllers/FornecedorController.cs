
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaApi.Models;
using MinhaApi.Services;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[Route("api/fornecedores")]
public class FornecedorController :
ControllerBase
{
    private readonly IFornecedorService _service;

    public FornecedorController(
        IFornecedorService service
    ) => _service = service;

    [HttpGet]

    public IActionResult GetAll()
    {
        var fornecedores = _service.GetAll();
        return Ok(fornecedores);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var fornecedor = _service.GetById(id);
        if (fornecedor == null) return NotFound();
        return Ok(fornecedor);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Fornecedores fornecedores)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        Fornecedores? criado;
        try { criado = _service.Create(fornecedores); }
        catch (ArgumentException e) { return BadRequest(new { mensagem = e.Message }); }

        return CreatedAtAction(nameof(GetById),
        new
        {
            id = criado
        }, criado);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Fornecedores fornecedores)
    {
        Fornecedores? atualizado;
        try { atualizado = _service.Update(id, fornecedores); }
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
