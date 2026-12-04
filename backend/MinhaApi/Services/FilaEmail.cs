using System.Threading.Channels;
using Microsoft.Extensions.Options;

namespace MinhaApi.Services;

/// <summary>
/// E-mail aguardando envio. O anexo é gerado só na hora de enviar (fora da requisição),
/// para a API responder rápido.
/// </summary>
public record EmailPendente(
    string Para,
    ConteudoEmail Conteudo,
    Func<EmailAnexo?>? GerarAnexo,
    string Descricao);

public interface IFilaEmail
{
    /// <summary>Coloca o e-mail na fila. Devolve false se a fila estiver cheia.</summary>
    bool Enfileirar(EmailPendente email);
}

public class FilaEmail : IFilaEmail
{
    // Limite para não acumular memória se o SMTP ficar fora do ar por muito tempo.
    private readonly Channel<EmailPendente> _canal = Channel.CreateBounded<EmailPendente>(
        new BoundedChannelOptions(200) { FullMode = BoundedChannelFullMode.DropWrite, SingleReader = true });

    public bool Enfileirar(EmailPendente email) => _canal.Writer.TryWrite(email);

    public ChannelReader<EmailPendente> Leitor => _canal.Reader;
}

/// <summary>
/// Envia os e-mails da fila em segundo plano, com até 3 tentativas
/// (espera 10 s e depois 60 s) quando o servidor SMTP falha.
/// Se a API for encerrada, o que ainda estiver na fila não é enviado.
/// </summary>
public class EnvioEmailWorker : BackgroundService
{
    private static readonly TimeSpan[] Esperas = [TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(60)];

    private readonly FilaEmail _fila;
    private readonly IEmailService _email;
    private readonly EmailSettings _cfg;
    private readonly ILogger<EnvioEmailWorker> _log;

    public EnvioEmailWorker(FilaEmail fila, IEmailService email, IOptions<EmailSettings> cfg, ILogger<EnvioEmailWorker> log)
    {
        _fila = fila;
        _email = email;
        _cfg = cfg.Value;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken parar)
    {
        if (_email.Ativo)
            _log.LogInformation("Envio de e-mail ativo: {Host}:{Porta}, remetente {Remetente}.", _cfg.Host, _cfg.Porta, _cfg.Remetente);
        else if (_cfg.Ativo)
            _log.LogWarning("Email:Ativo = true, mas falta configurar Email:Host e/ou Email:Remetente. Nenhum e-mail será enviado.");
        else
            _log.LogInformation("Envio de e-mail desativado (Email:Ativo = false).");

        await foreach (var pendente in _fila.Leitor.ReadAllAsync(parar))
            await EnviarComTentativas(pendente, parar);
    }

    private async Task EnviarComTentativas(EmailPendente pendente, CancellationToken parar)
    {
        EmailAnexo? anexo;
        try
        {
            anexo = pendente.GerarAnexo?.Invoke();
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Falha ao gerar o anexo de {Descricao}; e-mail não enviado.", pendente.Descricao);
            return;
        }

        for (int tentativa = 1; ; tentativa++)
        {
            try
            {
                await _email.EnviarAsync(pendente.Para, pendente.Conteudo.Assunto, pendente.Conteudo.Html, anexo, pendente.Conteudo.Texto);
                _log.LogInformation("E-mail de {Descricao} enviado (tentativa {Tentativa}).", pendente.Descricao, tentativa);
                return;
            }
            catch (Exception ex) when (!parar.IsCancellationRequested && tentativa <= Esperas.Length)
            {
                _log.LogWarning(ex, "Falha ao enviar e-mail de {Descricao} (tentativa {Tentativa}); nova tentativa em {Espera}.",
                    pendente.Descricao, tentativa, Esperas[tentativa - 1]);
                await Task.Delay(Esperas[tentativa - 1], parar);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Não foi possível enviar o e-mail de {Descricao} após {Tentativa} tentativas.", pendente.Descricao, tentativa);
                return;
            }
        }
    }
}
