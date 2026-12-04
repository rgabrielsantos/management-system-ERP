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

    /// <summary>Chave do endereço no banco; na API o endereço vai completo em <see cref="Endereco"/>.</summary>
    [JsonIgnore]
    public int? Id_endereco { get; set; }

    public Endereco? Endereco { get; set; }
}
