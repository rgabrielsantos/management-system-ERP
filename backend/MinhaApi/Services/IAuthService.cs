public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    LoginResponse VerificarCodigo(VerificarCodigoRequest request);
}