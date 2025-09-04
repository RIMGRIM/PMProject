using OfficeOpenXml;
using PMProject.Infrastructure.Importing.Abstractions;
using PMProject.Infrastructure.Importing.Options;


namespace PMProject.Infrastructure.Importing.Core;


public class TemplateResolver(IEnumerable<IExcelImporter> importers, ImportOptions importOptions)
{
private readonly List<IExcelImporter> _importers = importers.ToList();
private readonly ImportOptions _options = importOptions;


public (IExcelImporter importer, TemplateOptions options, ColumnMap map) Resolve(ExcelPackage pkg)
{
// 針對每個模板（options）請各 Importer 打分，取最高者
IExcelImporter? best = null; int bestScore = 0; TemplateOptions? bestOpt = null; ColumnMap? bestMap = null;


foreach (var kv in _options.Templates)
{
var templateKey = kv.Key;
var opt = kv.Value;
var sheet = pkg.Workbook.Worksheets.FirstOrDefault();
if (sheet is null) continue;
var map = new ColumnMap(sheet, opt);


foreach (var imp in _importers.Where(i => string.Equals(i.TemplateKey, templateKey, StringComparison.OrdinalIgnoreCase)))
{
var score = imp.Score(pkg, opt, map);
if (score > bestScore)
{
best = imp; bestScore = score; bestOpt = opt; bestMap = map;
}
}
}


if (best is null || bestOpt is null || bestMap is null)
throw new InvalidOperationException("無法解析此檔案：沒有任一 Importer 匹配。");


return (best, bestOpt, bestMap);
}
}