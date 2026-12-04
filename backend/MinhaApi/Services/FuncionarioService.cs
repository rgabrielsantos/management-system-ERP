using MinhaApi.Repositories;
using MinhaApi.Models;
namespace MinhaApi.Services;

public class FuncionarioService
 : IFuncionarioService
{

    private readonly IFuncionarioRepository _repo;
    private readonly IEnderecoService _enderecos;

    public FuncionarioService(IFuncionarioRepository repo, IEnderecoService enderecos)
    {
        _repo = repo;
        _enderecos = enderecos;
    }

    public IEnumerable<Funcionario> GetAll()
    {
        var funcionarios = _repo.GetAll();
        return funcionarios;
    }

    public Funcionario? GetById(int id)
    {
        var funcionario = _repo.GetById(id);
        return funcionario;
    }

    public Funcionario Create(Funcionario f)
    {
        if (f.Nome == null) throw new ArgumentException("O campo nome é  obrigatorio!!");

        // O endereço é gravado antes para o funcionário já nascer vinculado a ele.
        f.Endereco = _enderecos.Salvar(null, f.Endereco);
        f.Id_endereco = f.Endereco?.Id;

        _repo.Add(f);
        return f;
    }

    public Funcionario? Update(int id, Funcionario f)
    {
        var atual = _repo.GetById(id);
        if (atual == null) return null;
        f.Id_funcionario = id;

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
