using MinhaApi.Models;

namespace MinhaApi.Repositories;

public interface IEnderecoRepository
{
    Endereco? GetById(int id);
    void Add(Endereco endereco);
    void Update(Endereco endereco);
    void Delete(int id);
}
