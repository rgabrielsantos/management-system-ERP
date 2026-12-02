namespace MinhaApi.DTO;

public class VendaResponse
{
    [System.Text.Json.Serialization.JsonPropertyName("id")]
    public int Id_venda { get; set; }
    [System.Text.Json.Serialization.JsonPropertyName("valorFinal")]
    public decimal Valor_final { get; set; }
    [System.Text.Json.Serialization.JsonPropertyName("dataVenda")]
    public DateTime Data_venda { get; set; }

    public string nomeCliente { get; set; } = string.Empty;
    public string nomeProduto { get; set; } = string.Empty;
}
