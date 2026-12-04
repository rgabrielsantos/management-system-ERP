using Microsoft.AspNetCore.Http;
using MinhaApi.Models;
using System.ComponentModel.DataAnnotations;

namespace MinhaApi.DTO;

public sealed class ProdutoForm
{
    [Required, StringLength(150)] public string Nome { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int? FornecedorId { get; set; }
    [Range(0, double.MaxValue)] public decimal Preco { get; set; }
    [Range(0, int.MaxValue)] public int Estoque { get; set; }
    public bool Ativo { get; set; } = true;
    public IFormFile? Foto { get; set; }
}

public sealed class FuncionarioForm
{
    [Required, StringLength(150)] public string Nome { get; set; } = string.Empty;
    public DateOnly DataInicio { get; set; }
    public bool Ativo { get; set; } = true;
    public IFormFile? Foto { get; set; }

    /// <summary>Vem nos campos "endereco.cep", "endereco.logradouro"...; ausente = sem endereço.</summary>
    public Endereco? Endereco { get; set; }
}
