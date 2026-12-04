using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace MinhaApi.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _cfg;

    public EmailService(IOptions<EmailSettings> opt) => _cfg = opt.Value;

    public bool Ativo =>
        _cfg.Ativo && !string.IsNullOrWhiteSpace(_cfg.Host) && !string.IsNullOrWhiteSpace(_cfg.Remetente);

    public async Task EnviarAsync(
        string para, string assunto, string corpoHtml, EmailAnexo? anexo = null, string? corpoTexto = null)
    {
        if (!Ativo)
            throw new InvalidOperationException(
                "Envio de e-mail desativado ou incompleto (confira Email:Ativo, Email:Host e Email:Remetente).");

        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress(_cfg.NomeRemetente, _cfg.Remetente));
        msg.To.Add(MailboxAddress.Parse(para));
        msg.Subject = assunto;

        var corpo = new BodyBuilder { HtmlBody = corpoHtml, TextBody = corpoTexto };
        if (anexo is not null)
            corpo.Attachments.Add(anexo.Nome, anexo.Conteudo, ContentType.Parse(anexo.MimeType));
        msg.Body = corpo.ToMessageBody();

        using var smtp = new SmtpClient { Timeout = 15_000 };
        // Auto: porta 587 -> STARTTLS, porta 465 -> SSL direto
        await smtp.ConnectAsync(_cfg.Host, _cfg.Porta, SecureSocketOptions.Auto);

        if (!string.IsNullOrEmpty(_cfg.Usuario))
            await smtp.AuthenticateAsync(_cfg.Usuario, _cfg.Senha);

        await smtp.SendAsync(msg);
        await smtp.DisconnectAsync(true);
    }
}