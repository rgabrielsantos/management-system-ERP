using System.Globalization;

namespace MinhaApi.Services;

public static class Formatadores
{
    private static string Dia(DateTime d) => d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    // "01/11/2026 a 30/11/2026", "A partir de 01/11/2026", "Todo o período"...
    public static string Periodo(DateTime? inicio, DateTime? fim) => (inicio, fim) switch
    {
        (null, null) => "Todo o período",
        (DateTime i, null) => $"A partir de {Dia(i)}",
        (null, DateTime f) => $"Até {Dia(f)}",
        (DateTime i, DateTime f) when i.Date == f.Date => Dia(i),
        (DateTime i, DateTime f) => $"{Dia(i)} a {Dia(f)}"
    };

    // Trecho para nome de arquivo: "2026-11-01_a_2026-11-30", "2026-11-01" ou "completo"
    public static string PeriodoArquivo(DateTime? inicio, DateTime? fim)
    {
        static string D(DateTime d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return (inicio, fim) switch
        {
            (null, null) => "completo",
            (DateTime i, null) => $"desde_{D(i)}",
            (null, DateTime f) => $"ate_{D(f)}",
            (DateTime i, DateTime f) when i.Date == f.Date => D(i),
            (DateTime i, DateTime f) => $"{D(i)}_a_{D(f)}"
        };
    }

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
