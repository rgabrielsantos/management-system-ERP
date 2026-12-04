using MinhaApi.Models;
using MinhaApi.Repositories;

namespace MinhaApi.Services;

public class EnderecoService : IEnderecoService
{
    private static readonly HashSet<string> Ufs =
    [
        "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA",
        "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO"
    ];

    private readonly IEnderecoRepository _repo;

    public EnderecoService(IEnderecoRepository repo) => _repo = repo;

    public Endereco? GetById(int id) => _repo.GetById(id);

    public Endereco? Salvar(int? enderecoAtualId, Endereco? endereco)
    {
        if (endereco is null) return null;

        Normalizar(endereco);
        Validar(endereco);

        // O Id que veio do cliente HTTP é ignorado: só o endereço já vinculado
        // ao registro pode ser atualizado.
        if (enderecoAtualId is int id)
        {
            endereco.Id = id;
            _repo.Update(endereco);
        }
        else
        {
            _repo.Add(endereco);
        }
        return endereco;
    }

    public void Excluir(int id) => _repo.Delete(id);

    private static void Normalizar(Endereco e)
    {
        e.Cep = Formatadores.SoNumeros(e.Cep);
        e.Logradouro = e.Logradouro?.Trim() ?? "";
        e.Numero = e.Numero?.Trim() ?? "";
        e.Complemento = string.IsNullOrWhiteSpace(e.Complemento) ? null : e.Complemento.Trim();
        e.Bairro = e.Bairro?.Trim() ?? "";
        e.Cidade = e.Cidade?.Trim() ?? "";
        e.Uf = e.Uf?.Trim().ToUpperInvariant() ?? "";
    }

    private static void Validar(Endereco e)
    {
        if (e.Cep.Length != 8) throw new ArgumentException("O CEP precisa ter 8 números.");
        Obrigatorio(e.Logradouro, "logradouro", 150);
        Obrigatorio(e.Numero, "número", 10);
        Obrigatorio(e.Bairro, "bairro", 100);
        Obrigatorio(e.Cidade, "cidade", 100);
        if (e.Complemento?.Length > 100) throw new ArgumentException("O complemento passa de 100 caracteres.");
        if (!Ufs.Contains(e.Uf)) throw new ArgumentException("UF inválida.");
    }

    private static void Obrigatorio(string valor, string campo, int maximo)
    {
        if (valor.Length == 0) throw new ArgumentException($"Informe o {campo} do endereço.");
        if (valor.Length > maximo) throw new ArgumentException($"O {campo} passa de {maximo} caracteres.");
    }
}
