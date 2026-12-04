
using MinhaApi.Models;
using MinhaApi.Repositories;

namespace MinhaApi.Services;

public class FornecedorService
 : IFornecedorService
{
    private readonly IFornecedorRepository _repo;
    private readonly IEnderecoService _enderecos;

    public FornecedorService(IFornecedorRepository repo, IEnderecoService enderecos)
    {
        _repo = repo;
        _enderecos = enderecos;
    }

    public IEnumerable<Fornecedores> GetAll() => _repo.GetAll();

    public Fornecedores? GetById(int id) => _repo.GetById(id);

    public Fornecedores? Create(Fornecedores f)
    {
        if (f.Id_fornecedor < 0) throw new ArgumentException("Fornecedor não encontrado");

        // O endereço é gravado antes para o fornecedor já nascer vinculado a ele.
        f.Endereco = _enderecos.Salvar(null, f.Endereco);
        f.Id_endereco = f.Endereco?.Id;

        _repo.Add(f);
        return f;
    }

    public Fornecedores? Update(int id, Fornecedores f)
    {
        var atual = _repo.GetById(id);
        if (atual == null) return null;
        f.Id_fornecedor = id;

        f.Endereco = _enderecos.Salvar(atual.Id_endereco, f.Endereco);
        f.Id_endereco = f.Endereco?.Id;
        _repo.Update(f);

        // Endereço removido no formulário: apaga depois de desvincular (FK).
        if (f.Id_endereco == null && atual.Id_endereco is int antigo)
            _enderecos.Excluir(antigo);

        return f;
    }

    public bool Delete(int id)
    {
        if (_repo.GetById(id) == null) return false;
        _repo.Delete(id);

        return true;
    }
}
