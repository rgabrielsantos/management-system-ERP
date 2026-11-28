using MinhaApi.Models;

namespace MinhaApi.Services;

public interface IPdfService
{
    byte[] ComprovanteVenda(Vendas venda, Cliente? cliente);
    byte[] ResumoVendas(IReadOnlyList<Vendas> vendas, DateTime? inicio, DateTime? fim);
}