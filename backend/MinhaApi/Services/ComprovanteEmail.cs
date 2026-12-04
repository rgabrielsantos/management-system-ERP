using System.Globalization;
using System.Net;
using MinhaApi.Models;

namespace MinhaApi.Services;

public record ConteudoEmail(string Assunto, string Html, string Texto);

/// <summary>
/// Monta o e-mail enviado ao cliente quando a venda é confirmada:
/// saudação, mensagem de agradecimento, resumo da compra e aviso do PDF anexo.
/// </summary>
public static class ComprovanteEmail
{
    private static readonly CultureInfo Pt = new("pt-BR");

    /// <summary>"Bom dia", "Boa tarde" ou "Boa noite" conforme a hora.</summary>
    public static string Saudacao(DateTime agora) => agora.Hour switch
    {
        < 12 => "Bom dia",
        < 18 => "Boa tarde",
        _ => "Boa noite"
    };

    public static string PrimeiroNome(string nome)
    {
        var partes = nome.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return partes.Length > 0 ? partes[0] : "cliente";
    }

    public static ConteudoEmail Montar(Cliente cliente, Vendas venda, string nomeLoja, DateTime agora)
    {
        string H(string? s) => WebUtility.HtmlEncode(s ?? "");
        string Moeda(decimal v) => v.ToString("C", Pt);

        var saudacao = $"{Saudacao(agora)}, {PrimeiroNome(cliente.Nome)}!";
        var unitario = venda.Quantidade > 0 ? venda.Valor_final / venda.Quantidade : venda.Valor_final;
        var data = venda.Data_venda.ToString("dd/MM/yyyy 'às' HH:mm", Pt);
        var assunto = $"Comprovante da sua compra nº {venda.Id_venda} - {nomeLoja}";

        // Linhas do resumo: (rótulo, valor)
        (string Rotulo, string Valor)[] resumo =
        [
            ("Pedido", $"nº {venda.Id_venda}"),
            ("Data", data),
            ("Produto", venda.nomeProduto),
            ("Quantidade", venda.Quantidade.ToString(Pt)),
            ("Valor unitário", Moeda(unitario)),
        ];

        var linhasHtml = string.Concat(resumo.Select(l => $@"
              <tr>
                <td style=""padding:8px 0;color:#64748b;border-bottom:1px solid #e2e8f0"">{H(l.Rotulo)}</td>
                <td style=""padding:8px 0;text-align:right;border-bottom:1px solid #e2e8f0"">{H(l.Valor)}</td>
              </tr>"));

        // HTML com estilos inline e tabelas: é o que os clientes de e-mail (Gmail, Outlook) entendem.
        var html = $@"<!DOCTYPE html>
<html lang=""pt-BR"">
<body style=""margin:0;padding:0;background:#f1f5f9;font-family:Arial,Helvetica,sans-serif;color:#0f172a"">
  <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background:#f1f5f9;padding:24px 12px"">
    <tr><td align=""center"">
      <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""max-width:560px;background:#ffffff;border-radius:12px;overflow:hidden"">
        <tr><td style=""background:#2563eb;color:#ffffff;padding:20px 28px;font-size:18px;font-weight:bold"">{H(nomeLoja)}</td></tr>
        <tr><td style=""padding:28px"">
          <p style=""margin:0 0 12px;font-size:20px;font-weight:bold"">{H(saudacao)}</p>
          <p style=""margin:0 0 20px;line-height:1.5"">Obrigado pela sua compra! Ela foi confirmada com sucesso e o comprovante segue em anexo, em PDF.</p>
          <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""font-size:14px"">{linhasHtml}
            <tr>
              <td style=""padding:12px 0 0;font-size:16px;font-weight:bold"">Total</td>
              <td style=""padding:12px 0 0;text-align:right;font-size:16px;font-weight:bold"">{H(Moeda(venda.Valor_final))}</td>
            </tr>
          </table>
          <p style=""margin:24px 0 0;line-height:1.5"">Se tiver qualquer dúvida sobre o pedido, é só responder este e-mail.</p>
          <p style=""margin:16px 0 0"">Atenciosamente,<br><b>{H(nomeLoja)}</b></p>
        </td></tr>
        <tr><td style=""padding:14px 28px;background:#f8fafc;color:#94a3b8;font-size:12px"">Este e-mail foi enviado automaticamente na confirmação da venda. Documento sem valor fiscal.</td></tr>
      </table>
    </td></tr>
  </table>
</body>
</html>";

        // Versão em texto puro: aparece em leitores sem HTML e ajuda a não cair no spam.
        var texto = $@"{saudacao}

Obrigado pela sua compra! Ela foi confirmada com sucesso e o comprovante segue em anexo, em PDF.

{string.Join(Environment.NewLine, resumo.Select(l => $"{l.Rotulo}: {l.Valor}"))}
Total: {Moeda(venda.Valor_final)}

Se tiver qualquer dúvida sobre o pedido, é só responder este e-mail.

Atenciosamente,
{nomeLoja}

Este e-mail foi enviado automaticamente na confirmação da venda. Documento sem valor fiscal.";

        return new ConteudoEmail(assunto, html, texto);
    }
}
