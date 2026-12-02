using MinhaApi.Repositories;
using MinhaApi.Models;
using Microsoft.AspNetCore.Mvc;
namespace MinhaApi.Services;

public class DepartamentoService
 : IDepartamentoService
{

    private readonly IDepartamentoRepository _repo;

    public DepartamentoService(IDepartamentoRepository repo) => _repo = repo;

    public IEnumerable<Departamento> GetAll()
    {
        var departamentos = _repo.GetAll();
        return departamentos;
    }

    public Departamento? GetById(int id)
    {
        var departamento = _repo.GetById(id);
        return departamento;
    }

    public Departamento Create(Departamento departamento)
    {
        if (string.IsNullOrWhiteSpace(departamento.Nome)) throw new ArgumentException("O campo nome é obrigatório.");
        if (departamento.Id_funcionario <= 0) throw new ArgumentException("Selecione um funcionário responsável.");
        _repo.Add(departamento);
        return departamento;
    }

    public Departamento? Update(int id, Departamento d)
    {
        if (_repo.GetById(id) == null) return null;
        d.Id_departamento = id;
        _repo.Update(d);
        return d;
    }
    public bool Delete(int id)
    {
        if (_repo.GetById(id) == null) return false;
        _repo.Delete(id);
        return true;
    }
}
