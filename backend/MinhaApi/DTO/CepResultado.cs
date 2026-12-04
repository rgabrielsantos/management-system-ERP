namespace MinhaApi.DTO;

/// <summary>Dados devolvidos pela busca de CEP para preencher o formulário.</summary>
public sealed record CepResultado(
    string Cep,
    string Logradouro,
    string Complemento,
    string Bairro,
    string Cidade,
    string Uf);
