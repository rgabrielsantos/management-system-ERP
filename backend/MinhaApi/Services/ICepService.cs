using MinhaApi.DTO;

namespace MinhaApi.Services;

public interface ICepService
{
    /// <summary>
    /// Consulta o CEP (8 dígitos) nos serviços públicos. Devolve null quando o
    /// CEP não existe e lança <see cref="CepIndisponivelException"/> quando
    /// nenhum serviço respondeu.
    /// </summary>
    Task<CepResultado?> BuscarAsync(string cep, CancellationToken ct = default);
}

public class CepIndisponivelException : Exception
{
    public CepIndisponivelException(Exception? causa = null)
        : base("Não foi possível consultar o CEP agora. Confira o número ou preencha o endereço manualmente.", causa) { }
}
