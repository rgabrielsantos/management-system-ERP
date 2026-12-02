using System.Text.Json.Serialization;

namespace MinhaApi.Models;

public class Funcionario
{
    [JsonPropertyName("id")]
    public int Id_funcionario { get; set; }
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("dataInicio")]
    public DateOnly Data_inicio { get; set; }
    public bool Ativo { get; set; } = true;

    [JsonPropertyName("fotoUrl")]
    public string? FotoUrl { get; set; }
}
