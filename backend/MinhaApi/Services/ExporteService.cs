using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ClosedXML.Excel;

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