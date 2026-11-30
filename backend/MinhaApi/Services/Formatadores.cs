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
}