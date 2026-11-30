namespace MinhaApi.Services;

public record EmailAnexo(string Nome, byte[] Conteudo, string MimeType);

public interface IEmailService
{
    bool Ativo { get; }
    Task EnviarAsync(string para, string assunto, string corpoHtml, EmailAnexo? anexo = null);
}