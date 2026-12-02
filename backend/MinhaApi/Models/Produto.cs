using System.Text.Json.Serialization;

namespace MinhaApi.Models;

public class Produto
{
    public int Id{get; set;}

    public string Nome{get; set;} = string.Empty;

    public decimal Preco{get; set;}

    public int Estoque{get; set;}

    public bool Ativo{get; set;} = true;

    [JsonPropertyName("fornecedorId")]
    public int? FornecedorId { get; set; }

    [JsonPropertyName("fotoUrl")]
    public string? FotoUrl { get; set; }
}
