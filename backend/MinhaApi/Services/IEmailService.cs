namespace MinhaApi.Services;

public record EmailAnexo(string Nome, byte[] Conteudo, string MimeType);

public interface IEmailService
{
    /// <summary>True quando Email:Ativo está ligado e Host/Remetente estão configurados.</summary>
    bool Ativo { get; }

    /// <param name="corpoTexto">Versão em texto puro (opcional), para leitores sem HTML.</param>
    Task EnviarAsync(string para, string assunto, string corpoHtml, EmailAnexo? anexo = null, string? corpoTexto = null);
}