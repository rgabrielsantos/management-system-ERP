using System.Text.Json.Serialization;

namespace MinhaApi.DTO;
public class VendaRequest
{
    [JsonPropertyName("clienteId")]
    public int Id_cliente { get; set; }
    [JsonPropertyName("produtoId")]
    public int Id_produto { get; set; }
    public int Quantidade { get; set; }
}
