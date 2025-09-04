using OfficeOpenXml;
using System.Text.RegularExpressions;
using PMProject.Infrastructure.Importing.Options;


namespace PMProject.Infrastructure.Importing.Core;


public class ColumnMap
{
private readonly Dictionary<string, string> _headerToKey = new(StringComparer.OrdinalIgnoreCase);
private readonly HashSet<string> _required;


public ColumnMap(ExcelWorksheet sheet, TemplateOptions options)
{
_required = options.RequiredColumns.ToHashSet(StringComparer.OrdinalIgnoreCase);
var aliases = BuildAliases(options);
var headerRow = 1; // 假設第一列為標題
var cols = sheet.Dimension?.Columns ?? 0;
for (int c = 1; c <= cols; c++)
{
var header = sheet.Cells[headerRow, c].Text.Trim();
if (string.IsNullOrWhiteSpace(header)) continue;
var key = ResolveKey(header, aliases);
if (key != null) _headerToKey[header] = key;}
}


public bool Has(string key) => _headerToKey.Values.Contains(key, StringComparer.OrdinalIgnoreCase);


public bool AllRequiredPresent(out List<string> missing)
{
missing = _required.Where(r => !_headerToKey.Values.Contains(r, StringComparer.OrdinalIgnoreCase)).ToList();
return missing.Count == 0;
}


public int FindColumnIndex(ExcelWorksheet sheet, string key)
{
var headerRow = 1;
var cols = sheet.Dimension?.Columns ?? 0;
for (int c = 1; c <= cols; c++)
{
var header = sheet.Cells[headerRow, c].Text.Trim();
if (_headerToKey.TryGetValue(header, out var mapped) && string.Equals(mapped, key, StringComparison.OrdinalIgnoreCase))
return c;
}
return -1;
}


private static Dictionary<string, string> BuildAliases(TemplateOptions options)
{
var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
foreach (var kv in options.ColumnAliases)
{
dict[kv.Key] = kv.Key; // 本名
foreach (var alias in kv.Value)
dict[alias] = kv.Key; // 別名→本名
}
return dict;
}


private static string? ResolveKey(string header, Dictionary<string, string> aliases)
{
// 去除空白/全半形差異
var norm = Regex.Replace(header, "\\s+", string.Empty);
foreach (var kv in aliases)
{
var target = Regex.Replace(kv.Key, "\\s+", string.Empty);
if (string.Equals(norm, target, StringComparison.OrdinalIgnoreCase))
return kv.Value; // 回傳本名 Key
}
return null;
}
}