using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using MinhaApi.DTO;

namespace MinhaApi.Services;

/// <summary>
/// Busca de CEP com ViaCEP e, se ele estiver fora do ar, BrasilAPI.
/// Os CEPs encontrados ficam 24 h em cache na memória.
/// </summary>
public class CepService : ICepService
{
    private static readonly TimeSpan TempoCache = TimeSpan.FromHours(24);

    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CepService> _log;

    public CepService(HttpClient http, IMemoryCache cache, ILogger<CepService> log)
    {
        _http = http;
        _cache = cache;
        _log = log;
    }

    public async Task<CepResultado?> BuscarAsync(string cep, CancellationToken ct = default)
    {
        cep = Formatadores.SoNumeros(cep);
        if (cep.Length != 8) throw new ArgumentException("O CEP precisa ter 8 números.");

        var chave = $"cep:{cep}";
        if (_cache.TryGetValue(chave, out CepResultado? emCache)) return emCache;

        Exception? ultimaFalha = null;
        foreach (var consulta in new Func<string, CancellationToken, Task<Consulta>>[] { ViaCepAsync, BrasilApiAsync })
        {
            try
            {
                var resposta = await consulta(cep, ct);
                if (resposta.Encontrado is not null) _cache.Set(chave, resposta.Encontrado, TempoCache);
                return resposta.Encontrado;
            }
            catch (Exception e) when (e is HttpRequestException or JsonException or TaskCanceledException && !ct.IsCancellationRequested)
            {
                _log.LogWarning(e, "Falha ao consultar CEP {Cep}; tentando o próximo serviço.", cep);
                ultimaFalha = e;
            }
        }
        throw new CepIndisponivelException(ultimaFalha);
    }

    /// <summary>Resultado de um serviço que respondeu: Encontrado é null se o CEP não existe.</summary>
    private sealed record Consulta(CepResultado? Encontrado);

    private async Task<Consulta> ViaCepAsync(string cep, CancellationToken ct)
    {
        using var resposta = await _http.GetAsync($"https://viacep.com.br/ws/{cep}/json/", ct);
        resposta.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(await resposta.Content.ReadAsStreamAsync(ct));
        var raiz = json.RootElement;

        // ViaCEP responde 200 com { "erro": true } (ou "true") para CEP inexistente.
        if (raiz.TryGetProperty("erro", out var erro) &&
            (erro.ValueKind == JsonValueKind.True || erro.ValueKind == JsonValueKind.String))
            return new Consulta(null);

        return new Consulta(new CepResultado(
            cep,
            Texto(raiz, "logradouro"),
            Texto(raiz, "complemento"),
            Texto(raiz, "bairro"),
            Texto(raiz, "localidade"),
            Texto(raiz, "uf")));
    }

    private async Task<Consulta> BrasilApiAsync(string cep, CancellationToken ct)
    {
        // A BrasilAPI também responde 404 quando os serviços dela falham, então
        // um 404 aqui não prova que o CEP não existe: conta como indisponível.
        using var resposta = await _http.GetAsync($"https://brasilapi.com.br/api/cep/v1/{cep}", ct);
        resposta.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(await resposta.Content.ReadAsStreamAsync(ct));
        var raiz = json.RootElement;

        return new Consulta(new CepResultado(
            cep,
            Texto(raiz, "street"),
            "",
            Texto(raiz, "neighborhood"),
            Texto(raiz, "city"),
            Texto(raiz, "state")));
    }

    private static string Texto(JsonElement raiz, string nome)
        => raiz.TryGetProperty(nome, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()!.Trim() : "";
}
