using System.Globalization;
using MinhaApi.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MinhaApi.Services;

public class PdfService : IPdfService
{
    private static readonly CultureInfo Pt = new("pt-BR");

    private static string Moeda(decimal v) => v.ToString("C", Pt);
    private static string DataHora(DateTime d) => d.ToString("dd/MM/yyyy HH:mm", Pt);

    private static IContainer CelulaCabecalho(IContainer c) =>
        c.DefaultTextStyle(x => x.SemiBold())
         .PaddingVertical(4)
         .BorderBottom(1).BorderColor(Colors.Black);

    private static IContainer Celula(IContainer c) =>
        c.PaddingVertical(4)
         .BorderBottom(1).BorderColor(Colors.Grey.Lighten2);

    // ───────────── Comprovante de uma venda ─────────────
    public byte[] ComprovanteVenda(Vendas venda, Cliente? cliente)
    {
        var qtd = venda.Quantidade;
        var unitario = qtd > 0 ? venda.Valor_final / qtd : venda.Valor_final;

        return Document.Create(doc => doc.Page(page =>
        {
            page.Size(PageSizes.A5);
            page.Margin(28);
            page.DefaultTextStyle(t => t.FontSize(10));

            page.Header().Column(h =>
            {
                h.Item().Text("Comprovante de venda").FontSize(18).Bold();
                h.Item().Text($"Nº {venda.Id_venda}  •  {DataHora(venda.Data_venda)}")
                    .FontColor(Colors.Grey.Darken1);
            });

            page.Content().PaddingVertical(14).Column(col =>
            {
                col.Spacing(12);

                col.Item().Column(c =>
                {
                    c.Item().Text("Cliente").Bold();
                    c.Item().Text(venda.nomeCliente);
                    if (!string.IsNullOrWhiteSpace(cliente?.Email))
                        c.Item().Text(cliente!.Email);
                    var cpf = Formatadores.CpfMascarado(cliente?.Cpf);
                    if (cpf != "")
                        c.Item().Text($"CPF: {cpf}");
                    if (cliente?.Endereco is not null)
                        c.Item().Text(Formatadores.Endereco(cliente.Endereco));
                });

                col.Item().Table(t =>
                {
                    t.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(5);
                        c.RelativeColumn(1.2f);
                        c.RelativeColumn(2.2f);
                        c.RelativeColumn(2.2f);
                    });

                    t.Header(h =>
                    {
                        h.Cell().Element(CelulaCabecalho).Text("Produto");
                        h.Cell().Element(CelulaCabecalho).AlignRight().Text("Qtd");
                        h.Cell().Element(CelulaCabecalho).AlignRight().Text("Unitário");
                        h.Cell().Element(CelulaCabecalho).AlignRight().Text("Subtotal");
                    });

                    t.Cell().Element(Celula).Text(venda.nomeProduto);
                    t.Cell().Element(Celula).AlignRight().Text(qtd.ToString());
                    t.Cell().Element(Celula).AlignRight().Text(Moeda(unitario));
                    t.Cell().Element(Celula).AlignRight().Text(Moeda(venda.Valor_final));
                });

                col.Item().AlignRight()
                    .Text($"Total: {Moeda(venda.Valor_final)}").FontSize(14).Bold();
            });

            page.Footer().AlignCenter().Column(f =>
            {
                f.Item().AlignCenter().Text($"Emitido em {DataHora(DateTime.Now)}")
                    .FontSize(8).FontColor(Colors.Grey.Medium);
                f.Item().AlignCenter().Text("Documento sem valor fiscal")
                    .FontSize(8).FontColor(Colors.Grey.Medium);
            });
        })).GeneratePdf();
    }

    // ───────────── Resumo de vendas ─────────────
    public byte[] ResumoVendas(IReadOnlyList<Vendas> vendas, DateTime? inicio, DateTime? fim)
    {
        var total = vendas.Sum(v => v.Valor_final);
        var ticket = vendas.Count > 0 ? total / vendas.Count : 0m;

        var top = vendas
            .GroupBy(v => v.nomeProduto)
            .Select(g => new
            {
                Nome = g.Key,
                Qtd = g.Sum(x => x.Quantidade),
                Total = g.Sum(x => x.Valor_final)
            })
            .OrderByDescending(x => x.Total)
            .Take(5)
            .ToList();

        var periodo = Formatadores.Periodo(inicio, fim);

        void Kpi(IContainer c, string titulo, string valor) =>
            c.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(k =>
            {
                k.Item().Text(titulo).FontSize(9).FontColor(Colors.Grey.Darken1);
                k.Item().Text(valor).FontSize(15).Bold();
            });

        return Document.Create(doc => doc.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(36);
            page.DefaultTextStyle(t => t.FontSize(10));

            page.Header().Column(h =>
            {
                h.Item().Text("Resumo de vendas").FontSize(20).Bold();
                h.Item().Text($"{periodo}  •  gerado em {DataHora(DateTime.Now)}")
                    .FontColor(Colors.Grey.Darken1);
            });

            page.Content().PaddingVertical(14).Column(col =>
            {
                col.Spacing(16);

                col.Item().Row(r =>
                {
                    r.Spacing(10);
                    r.RelativeItem().Element(c => Kpi(c, "Vendas", vendas.Count.ToString()));
                    r.RelativeItem().Element(c => Kpi(c, "Faturamento", Moeda(total)));
                    r.RelativeItem().Element(c => Kpi(c, "Ticket médio", Moeda(ticket)));
                });

                if (top.Count > 0)
                {
                    col.Item().Text("Produtos mais vendidos").FontSize(12).Bold();
                    col.Item().Table(t =>
                    {
                        t.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(5);
                            c.RelativeColumn(1.5f);
                            c.RelativeColumn(2.5f);
                        });
                        t.Header(h =>
                        {
                            h.Cell().Element(CelulaCabecalho).Text("Produto");
                            h.Cell().Element(CelulaCabecalho).AlignRight().Text("Qtd");
                            h.Cell().Element(CelulaCabecalho).AlignRight().Text("Faturamento");
                        });
                        foreach (var p in top)
                        {
                            t.Cell().Element(Celula).Text(p.Nome);
                            t.Cell().Element(Celula).AlignRight().Text(p.Qtd.ToString());
                            t.Cell().Element(Celula).AlignRight().Text(Moeda(p.Total));
                        }
                    });
                }

                col.Item().Text("Vendas do período").FontSize(12).Bold();
                if (vendas.Count == 0)
                {
                    col.Item().Text("Nenhuma venda encontrada.").FontColor(Colors.Grey.Darken1);
                }
                else
                {
                    col.Item().Table(t =>
                    {
                        t.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(1);
                            c.RelativeColumn(2.4f);
                            c.RelativeColumn(3);
                            c.RelativeColumn(3);
                            c.RelativeColumn(1);
                            c.RelativeColumn(2);
                        });
                        t.Header(h =>
                        {
                            h.Cell().Element(CelulaCabecalho).Text("Nº");
                            h.Cell().Element(CelulaCabecalho).Text("Data");
                            h.Cell().Element(CelulaCabecalho).Text("Cliente");
                            h.Cell().Element(CelulaCabecalho).Text("Produto");
                            h.Cell().Element(CelulaCabecalho).AlignRight().Text("Qtd");
                            h.Cell().Element(CelulaCabecalho).AlignRight().Text("Valor");
                        });
                        foreach (var v in vendas.OrderBy(v => v.Data_venda))
                        {
                            t.Cell().Element(Celula).Text(v.Id_venda.ToString());
                            t.Cell().Element(Celula).Text(DataHora(v.Data_venda));
                            t.Cell().Element(Celula).Text(v.nomeCliente);
                            t.Cell().Element(Celula).Text(v.nomeProduto);
                            t.Cell().Element(Celula).AlignRight().Text(v.Quantidade.ToString());
                            t.Cell().Element(Celula).AlignRight().Text(Moeda(v.Valor_final));
                        }
                    });
                }
            });

            page.Footer().AlignCenter().Text(x =>
            {
                x.DefaultTextStyle(s => s.FontSize(8).FontColor(Colors.Grey.Medium));
                x.Span("Página ");
                x.CurrentPageNumber();
                x.Span(" de ");
                x.TotalPages();
            });
        })).GeneratePdf();
    }
}