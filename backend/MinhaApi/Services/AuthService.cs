using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MinhaApi.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _repo;
    private readonly IConfiguration _config;
    private readonly IEmailService _email;

    public AuthService(IUsuarioRepository repo, IConfiguration config, IEmailService email)
    {
        _repo = repo;
        _config = config;
        _email = email;
    }

    // Etapa 1: confere a senha e envia o código por e-mail
    public async Task<LoginResponse> LoginAsync(LoginRequest req)
    {
        // 1. Busca o usuário ativo pelo e-mail
        var usuario = _repo.BuscarPorEmail(req.Email)
            ?? throw new UnauthorizedAccessException("Credenciais inválidas.");


        // 2. Compara a senha digitada com o hash do banco
        bool senhaOk = BCrypt.Net.BCrypt.Verify(req.Senha, usuario.SenhaHash);
        if (!senhaOk)
            throw new UnauthorizedAccessException("Credenciais inválidas.");


        // 2FA é opcional: com Auth:Exigir2FA = false (padrão) o login devolve o token direto.
        if (!_config.GetValue<bool>("Auth:Exigir2FA"))
            return MontarResposta(usuario);

        if (!_email.Ativo)
            throw new InvalidOperationException("O envio de e-mail não está configurado.");


        // 3. Código de 6 dígitos (ex.: 048213)
        var codigo = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");


        // 4. Guarda só o hash, válido por 10 minutos
        _repo.SalvarCodigo(usuario.Id, BCrypt.Net.BCrypt.HashPassword(codigo), DateTime.UtcNow.AddMinutes(10));


        // 5. Envia por e-mail
        await _email.EnviarAsync(
            usuario.Email,
            "Seu código de acesso",
            $"<p>Olá, {usuario.Nome}!</p><p>Seu código de acesso é: <strong style='font-size:22px'>{codigo}</strong></p><p>Ele vale por 10 minutos.</p>",
            null,
            $"Seu código de acesso é: {codigo} (vale por 10 minutos)");


        return new LoginResponse { ExigeCodigo = true, Email = usuario.Email };
    }

    // Etapa 2: confere o código e só então devolve o token
    public LoginResponse VerificarCodigo(VerificarCodigoRequest req)
    {
        var usuario = _repo.BuscarPorEmail(req.Email)
            ?? throw new UnauthorizedAccessException("Código inválido ou expirado.");
        if (usuario.CodigoHash == null
            || usuario.CodigoExpira == null
            || usuario.CodigoExpira < DateTime.UtcNow
            || usuario.CodigoTentativas >= 5)
            throw new UnauthorizedAccessException("Código inválido ou expirado.");


        if (!BCrypt.Net.BCrypt.Verify(req.Codigo, usuario.CodigoHash))
        {
            _repo.AddTentativa(usuario.Id);
            throw new UnauthorizedAccessException("Código inválido ou expirado.");
        }


        _repo.LimparCodigo(usuario.Id); // o código só vale uma vez


        return MontarResposta(usuario);
    }

    private LoginResponse MontarResposta(Usuario usuario) => new()
    {
        Token = GerarToken(usuario),
        Nome = usuario.Nome,
        Email = usuario.Email
    };

    private string GerarToken(Usuario u)
    {
        // 1. Chave secreta em bytes
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));


        // 2. Algoritmo da assinatura: HMAC-SHA256
        var creds = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);


        // 3. Claims: o que vai no Payload
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Name,  u.Nome),
            new Claim(ClaimTypes.Email, u.Email)
        };


        // 4. Expiração lida do appsettings
        var expira = DateTime.UtcNow.AddMinutes(
            double.Parse(_config["Jwt:ExpiresInMinutes"]!));


        // 5. Monta o token
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expira,
            signingCredentials: creds);


        // 6. Converte para a string "xxx.yyy.zzz"
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
} // fim da classe AuthService