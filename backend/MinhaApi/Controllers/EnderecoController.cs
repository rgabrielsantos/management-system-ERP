using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaApi.Services;

[Authorize]
[ApiController]
[Route("api/enderecos")]
public class EnderecoController : ControllerBase
{
    private readonly IEnderecoService _service;
    private readonly ICepService _cep;

    public EnderecoController(IEnderecoService service, ICepService cep)
    {
        _service = service;
        _cep = cep;
    }

    // GET /api/enderecos/5
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var endereco = _service.GetById(id);
        if (endereco == null) return NotFound();
        return Ok(endereco);
    }

    // GET /api/enderecos/cep/01001000   (aceita também 01001-000)
    [HttpGet("cep/{cep}")]
    public async Task<IActionResult> BuscarCep(string cep, CancellationToken ct)
    {
        try
        {
            var resultado = await _cep.BuscarAsync(cep, ct);
            if (resultado == null) return NotFound(new { mensagem = "CEP não encontrado." });
            return Ok(resultado);
        }
        catch (ArgumentException e)
        {
            return BadRequest(new { mensagem = e.Message });
        }
        catch (CepIndisponivelException e)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { mensagem = e.Message });
        }
    }
}
