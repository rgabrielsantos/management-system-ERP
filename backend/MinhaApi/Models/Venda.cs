using System.Text.Json.Serialization;

namespace MinhaApi.Models;

public class Vendas
{
     [JsonPropertyName("id")]
     public int Id_venda { get; set; }
     [JsonPropertyName("clienteId")]
     public int Id_cliente { get; set; }
     [JsonPropertyName("produtoId")]
     public int Id_produto { get; set; }
     [JsonPropertyName("valorFinal")]
     public decimal Valor_final { get; set; }
     [JsonPropertyName("dataVenda")]
     public DateTime Data_venda { get; set; }
     public int Quantidade { get; set; }

     public string nomeProduto { get; set; } = string.Empty;
     public string nomeCliente { get; set; } = string.Empty;



}
