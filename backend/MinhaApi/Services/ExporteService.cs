using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using MinhaApi.Models;

namespace MinhaApi.Services;

public class ExportService : IExportService
{
    private static readonly CultureInfo Pt = new("pt-BR");

    public bool FormatoValido(string? formato)
        => formato is not null &&
           (formato.Equals("xlsx", StringComparison.OrdinalIgnoreCase) ||
            formato.Equals("csv", StringComparison.OrdinalIgnoreCase));

    public ArquivoExportado Gerar<T>(IEnumerable<T> dados, string nomeBase, string? formato)
    {
        var carimbo = DateTime.Now.ToString("yyyyMMdd-HHmm");

        switch (formato?.ToLowerInvariant())
        {
            case "xlsx":
                return new ArquivoExportado(
                    ParaXlsx(dados),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"{nomeBase}-{carimbo}.xlsx");
            case "csv":
                return new ArquivoExportado(
                    ParaCsv(dados),
                    "text/csv; charset=utf-8",
                    $"{nomeBase}-{carimbo}.csv");
            default:
                throw new ArgumentException("Formato inválido. Use xlsx ou csv.");
        }
    }

    // "ValorFinal" -> "Valor Final"
    private static string Titulo(string nome)
        => Regex.Replace(nome, "(?<=[a-z])(?=[A-Z])", " ");

    // ───────────── Excel (ClosedXML) ─────────────
    private static byte[] ParaXlsx<T>(IEnumerable<T> dados)
    {
        var props = typeof(T).GetProperties();

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Dados");

        for (int c = 0; c < props.Length; c++)
        {
            var cab = ws.Cell(1, c + 1);
            cab.Value = Titulo(props[c].Name);
            cab.Style.Font.Bold = true;
            cab.Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        int linha = 2;
        foreach (var item in dados)
        {
            for (int c = 0; c < props.Length; c++)
            {
                var valor = props[c].GetValue(item);
                if (valor is bool b) valor = b ? "Sim" : "Não";

                var cell = ws.Cell(linha, c + 1);
                cell.Value = XLCellValue.FromObject(valor);

                if (valor is decimal) cell.Style.NumberFormat.Format = "#,##0.00";
                else if (valor is DateTime) cell.Style.NumberFormat.Format = "dd/mm/yyyy hh:mm";
            }
            linha++;
        }

        ws.SheetView.FreezeRows(1);
        ws.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    // ───────────── Relatório de vendas (Excel) ─────────────
    private const string FormatoMoeda = "\"R$\" #,##0.00";
    private const string FormatoDataHora = "dd/mm/yyyy hh:mm";

    public ArquivoExportado RelatorioVendasXlsx(IReadOnlyList<Vendas> vendas, DateTime? inicio, DateTime? fim)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Vendas");

        ws.Cell(1, 1).Value = "Relatório de vendas";
        ws.Cell(1, 1).Style.Font.SetBold().Font.SetFontSize(16);
        ws.Cell(2, 1).Value = $"Período: {Formatadores.Periodo(inicio, fim)}  •  Gerado em {DateTime.Now.ToString("dd/MM/yyyy HH:mm", Pt)}";
        ws.Cell(2, 1).Style.Font.SetFontColor(XLColor.Gray);

        string[] colunas = ["Nº", "Data", "Cliente", "Produto", "Quantidade", "Valor unitário", "Valor total"];
        const int linhaCabecalho = 4;
        for (int c = 0; c < colunas.Length; c++)
            ws.Cell(linhaCabecalho, c + 1).Value = colunas[c];

        if (vendas.Count == 0)
        {
            ws.Range(linhaCabecalho, 1, linhaCabecalho, colunas.Length).Style.Font.SetBold();
            ws.Cell(linhaCabecalho + 1, 1).Value = "Nenhuma venda no período.";
        }
        else
        {
            int linha = linhaCabecalho + 1;
            foreach (var v in vendas)
            {
                ws.Cell(linha, 1).Value = v.Id_venda;
                ws.Cell(linha, 2).Value = v.Data_venda;
                ws.Cell(linha, 3).Value = v.nomeCliente;
                ws.Cell(linha, 4).Value = v.nomeProduto;
                ws.Cell(linha, 5).Value = v.Quantidade;
                ws.Cell(linha, 6).Value = v.Quantidade > 0 ? Math.Round(v.Valor_final / v.Quantidade, 2) : v.Valor_final;
                ws.Cell(linha, 7).Value = v.Valor_final;
                linha++;
            }

            // Tabela do Excel: botões de filtro e linha de totais com fórmulas (somam só o que estiver filtrado)
            var tabela = ws.Range(linhaCabecalho, 1, linha - 1, colunas.Length).CreateTable("Vendas");
            tabela.Theme = XLTableTheme.TableStyleMedium2;
            tabela.ShowTotalsRow = true;
            tabela.Field("Nº").TotalsRowLabel = "Total";
            tabela.Field("Cliente").TotalsRowFunction = XLTotalsRowFunction.Count;
            tabela.Field("Quantidade").TotalsRowFunction = XLTotalsRowFunction.Sum;
            tabela.Field("Valor total").TotalsRowFunction = XLTotalsRowFunction.Sum;

            ws.Column(2).Style.NumberFormat.Format = FormatoDataHora;
            ws.Column(6).Style.NumberFormat.Format = FormatoMoeda;
            ws.Column(7).Style.NumberFormat.Format = FormatoMoeda;
            ws.SheetView.FreezeRows(linhaCabecalho);
        }

        ws.Columns(1, colunas.Length).AdjustToContents(linhaCabecalho, linhaCabecalho + vendas.Count + 1);

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return new ArquivoExportado(
            ms.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"vendas-{Formatadores.PeriodoArquivo(inicio, fim)}.xlsx");
    }

    // ───────────── CSV (sem biblioteca) ─────────────
    private static string Formatar(object? v) => v switch
    {
        null => "",
        bool b => b ? "Sim" : "Não",
        DateTime d => d.ToString("dd/MM/yyyy HH:mm", Pt),
        decimal m => m.ToString("0.00", Pt),
        IFormattable f => f.ToString(null, Pt),
        _ => v.ToString() ?? ""
    };

    private static string CampoCsv(object? v)
    {
        var s = Formatar(v);

        // texto começando com = + - @ pode virar fórmula no Excel: neutraliza
        if (v is string && s.Length > 0 && (s[0] == '=' || s[0] == '+' || s[0] == '-' || s[0] == '@'))
            s = "'" + s;

        if (s.Contains(';') || s.Contains('"') || s.Contains('\n') || s.Contains('\r'))
            s = "\"" + s.Replace("\"", "\"\"") + "\"";

        return s;
    }

    private static byte[] ParaCsv<T>(IEnumerable<T> dados)
    {
        var props = typeof(T).GetProperties();
        var sb = new StringBuilder();

        sb.AppendLine(string.Join(';', props.Select(p => CampoCsv(Titulo(p.Name)))));
        foreach (var item in dados)
            sb.AppendLine(string.Join(';', props.Select(p => CampoCsv(p.GetValue(item)))));

        // UTF-8 com BOM para o Excel mostrar os acentos
        var bom = new UTF8Encoding(true).GetPreamble();
        return bom.Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }
}