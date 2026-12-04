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

    /// <summary>
    /// O que aconteceu com o comprovante por e-mail ao registrar a venda:
    /// "enviando", "sem-email" (cliente sem e-mail), "desativado" ou "fila-cheia".
    /// Null em respostas que não envolvem envio (ex.: edição).
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("emailComprovante")]
    public string? EmailComprovante { get; set; }

    /// <summary>Para onde o comprovante está sendo enviado (quando "enviando").</summary>
    [System.Text.Json.Serialization.JsonPropertyName("emailDestino")]
    public string? EmailDestino { get; set; }
}
