using System.Text.Json.Serialization;

namespace MinhaApi.Models;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    public string? Email { get; set; }
    public string Cpf { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    /// <summary>Chave do endereço no banco; na API o endereço vai completo em <see cref="Endereco"/>.</summary>
    [JsonIgnore]
    public int? EnderecoId { get; set; }

    public Endereco? Endereco { get; set; }
}
