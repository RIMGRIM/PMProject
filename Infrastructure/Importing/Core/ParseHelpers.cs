using OfficeOpenXml;
using System.Globalization;


namespace PMProject.Infrastructure.Importing.Core;


public static class ParseHelpers
{
public static DateTime? ReadDate(ExcelRange cell)
{
if (cell?.Value is DateTime dt) return dt;
var txt = cell?.Text?.Trim();
if (DateTime.TryParse(txt, out var parsed)) return parsed;
// Excel 以序列數儲存日期
if (double.TryParse(txt, NumberStyles.Any, CultureInfo.InvariantCulture, out var oa))
{
try { return DateTime.FromOADate(oa); } catch { }
}
return null;
}


public static decimal? ReadDecimal(ExcelRange cell)
{
if (cell?.Value is double d) return (decimal)d;
if (cell?.Value is decimal m) return m;
if (decimal.TryParse(cell?.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out var v)) return v;
if (decimal.TryParse(cell?.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return v;
return null;
}
}