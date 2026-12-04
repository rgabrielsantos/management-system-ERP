using MinhaApi.Models;

namespace MinhaApi.Services;

public interface IEnderecoService
{
    Endereco? GetById(int id);

    /// <summary>
    /// Valida e grava o endereço de um cliente/fornecedor. Atualiza o endereço
    /// atual quando ele existe; senão cria um novo. Devolve o endereço gravado
    /// (com Id) ou null quando <paramref name="endereco"/> é null.
    /// Lança <see cref="ArgumentException"/> se algum campo for inválido.
    /// </summary>
    Endereco? Salvar(int? enderecoAtualId, Endereco? endereco);

    /// <summary>Remove um endereço que já não está vinculado a ninguém.</summary>
    void Excluir(int id);
}
