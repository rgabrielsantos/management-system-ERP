namespace MinhaApi.Services;

public static class Formatadores
{
    public static string SoNumeros(string? s)
        => s is null ? "" : new string(s.Where(c => c is >= '0' and <= '9').ToArray());

    // 12345678901 -> 123.456.789-01
    public static string Cpf(string? cpf)
    {
        var d = SoNumeros(cpf);
        return d.Length == 11
            ? $"{d[..3]}.{d[3..6]}.{d[6..9]}-{d[9..]}"
            : cpf ?? "";
    }

    // 12345678901 -> ***.***.***-01
    public static string CpfMascarado(string? cpf)
    {
        var d = SoNumeros(cpf);
        return d.Length == 11 ? $"***.***.***-{d[9..]}" : "";
    }

    // 01001000 -> 01001-000
    public static string Cep(string? cep)
    {
        var d = SoNumeros(cep);
        return d.Length == 8 ? $"{d[..5]}-{d[5..]}" : cep ?? "";
    }

    // "Rua X, 10 - Apto 2, Centro, Salvador/BA, 40000-000"
    public static string Endereco(MinhaApi.Models.Endereco? e)
    {
        if (e is null) return "";
        var numero = string.IsNullOrWhiteSpace(e.Complemento) ? e.Numero : $"{e.Numero} - {e.Complemento}";
        return $"{e.Logradouro}, {numero}, {e.Bairro}, {e.Cidade}/{e.Uf}, {Cep(e.Cep)}";
    }
}
