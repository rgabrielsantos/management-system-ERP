using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaApi.Models;
using MinhaApi.Services;
using MinhaApi.DTO;

[Authorize]
[ApiController]
[Route("api/[controller]")]
[Route("api/funcionarios")]

public class FuncionarioController
 : ControllerBase
{
    private readonly IFuncionarioService _service;
    private readonly LocalImageStorage _imagens;

    public FuncionarioController(IFuncionarioService service, LocalImageStorage imagens)
    {
        _service = service;
        _imagens = imagens;
    }

    [HttpGet]

    public IActionResult GetAll()
    {
        var funcionarios = _service.GetAll().Select(ComFotoPublica);
        return Ok(funcionarios);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var funcionario = _service.GetById(id);
        if (funcionario == null) return NotFound();
        return Ok(ComFotoPublica(funcionario));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] FuncionarioForm form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var funcionario = new Funcionario
            {
                Nome = form.Nome.Trim(),
                Data_inicio = form.DataInicio,
                Ativo = form.Ativo,
                FotoUrl = await _imagens.SalvarAsync(form.Foto, cancellationToken),
                Endereco = form.Endereco
            };
            var criado = _service.Create(funcionario);

            return CreatedAtAction(nameof(GetById), new { id = criado.Id_funcionario }, ComFotoPublica(criado));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] FuncionarioForm form, CancellationToken cancellationToken)
    {
        var existente = _service.GetById(id);
        if (existente == null) return NotFound();

        try
        {
            existente.Nome = form.Nome.Trim();
            existente.Data_inicio = form.DataInicio;
            existente.Ativo = form.Ativo;
            existente.FotoUrl = await _imagens.SalvarAsync(form.Foto, cancellationToken) ?? existente.FotoUrl;
            existente.Endereco = form.Endereco;
            var atualizado = _service.Update(id, existente);

            return Ok(atualizado == null ? null : ComFotoPublica(atualizado));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    private Funcionario ComFotoPublica(Funcionario funcionario)
    {
        if (!string.IsNullOrWhiteSpace(funcionario.FotoUrl))
            funcionario.FotoUrl = $"{Request.Scheme}://{Request.Host}{funcionario.FotoUrl}";
        return funcionario;
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deletado = _service.Delete(id);

        if (!deletado) return NotFound();

        return NoContent();
    }
}
