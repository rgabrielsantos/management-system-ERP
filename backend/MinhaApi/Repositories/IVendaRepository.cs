using MinhaApi.Models;

namespace MinhaApi.Repositories;

public interface IVendaRepository
{
    void Add(Vendas venda);
    bool AddComBaixaEstoque(Vendas venda);
    bool UpdateComAjusteEstoque(Vendas venda);

    IEnumerable<Vendas> GetAll();
    Vendas? GetById(int id);
}
