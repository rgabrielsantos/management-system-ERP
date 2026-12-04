using System.Text.Json.Serialization;

namespace MinhaApi.Models;

public class Fornecedores
{
    [JsonPropertyName("id")]
    public int Id_fornecedor { get; set; }

    [JsonPropertyName("produtoId")]
    public int? Id_produto { get; set; }

    public string Cnpj { get; set; } = string.Empty;

    [JsonPropertyName("dataCadastro")]
    public DateOnly Data_cadastro { get; set; }

    public string? Email { get; set; }

    public string? Telefone { get; set; }

    public bool Ativo { get; set; } = true;

    public string Nome { get; set; } = string.Empty;

    /// <summary>Chave do endereço no banco; na API o endereço vai completo em <see cref="Endereco"/>.</summary>
    [JsonIgnore]
    public int? Id_endereco { get; set; }

    public Endereco? Endereco { get; set; }
}
