using System.Text.Json.Serialization;

namespace MinhaApi.Models;

public class Departamento
{
    [JsonPropertyName("id")]
    public int Id_departamento { get; set; }

    [JsonPropertyName("funcionarioId")]
    public int Id_funcionario { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    [JsonPropertyName("ativo")]
    public bool Status { get; set; } = true;
}
