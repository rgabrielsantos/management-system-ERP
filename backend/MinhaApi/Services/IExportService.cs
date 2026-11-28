namespace MinhaApi.Services;

public record ArquivoExportado(byte[] Bytes, string ContentType, string NomeArquivo);

public interface IExportService
{
    bool FormatoValido(string? formato);

    // Cada propriedade pública de T vira uma coluna (xlsx ou csv)
    ArquivoExportado Gerar<T>(IEnumerable<T> dados, string nomeBase, string? formato);
}