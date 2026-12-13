using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;


    public AuthController(IAuthService authService)
        => _authService = authService;


    // Etapa 1: e-mail + senha -> envia o código por e-mail
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var response = await _authService.LoginAsync(request);
            return Ok(response);             // 200 (ExigeCodigo = true, sem token)
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { mensagem = ex.Message }); // 401
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(503, new { mensagem = ex.Message }); // e-mail não configurado
        }
    }


    // Etapa 2: e-mail + código -> devolve o token
    [HttpPost("verificar-codigo")]
    public IActionResult VerificarCodigo([FromBody] VerificarCodigoRequest request)
    {
        try
        {
            var response = _authService.VerificarCodigo(request);
            return Ok(response);             // 200 (com token)
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { mensagem = ex.Message }); // 401
        }
    }
}



