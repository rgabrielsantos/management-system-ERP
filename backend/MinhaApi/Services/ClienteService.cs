using MinhaApi.Models;
using MinhaApi.Repositories;
using MinhaApi.Services;
public class ClienteService :
IClienteService
{
    private readonly IClienteRepository _repo;
    private readonly IEnderecoService _enderecos;

    public ClienteService(IClienteRepository repo, IEnderecoService enderecos)
    {
        _repo = repo;
        _enderecos = enderecos;
    }

    public IEnumerable<Cliente> GetAll() => _repo.GetAll();
    public Cliente? GetById(int id) => _repo.GetById(id);
    public Cliente? Create(Cliente cliente)
    {
        if (cliente.Id < 0) throw new ArgumentException("Id Invalido");

        // O endereço é gravado antes para o cliente já nascer vinculado a ele.
        cliente.Endereco = _enderecos.Salvar(null, cliente.Endereco);
        cliente.EnderecoId = cliente.Endereco?.Id;

        _repo.Add(cliente);
        return cliente;
    }
    public Cliente? Update(int id, Cliente cliente)
    {
        var atual = _repo.GetById(id);
        if (atual == null) return null;
        cliente.Id = id;

        cliente.Endereco = _enderecos.Salvar(atual.EnderecoId, cliente.Endereco);
        cliente.EnderecoId = cliente.Endereco?.Id;
        _repo.Update(cliente);

        // Endereço removido no formulário: apaga depois de desvincular (FK).
        if (cliente.EnderecoId == null && atual.EnderecoId is int antigo)
            _enderecos.Excluir(antigo);

        return cliente;
    }
    public bool Delete(int id)
    {
        if (_repo.GetById(id) == null) return false;
        _repo.Delete(id);
        return true;
    }
}
