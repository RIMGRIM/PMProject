using OfficeOpenXml;
using PMProject.Domain.Entities;
using PMProject.Infrastructure.Importing.Abstractions;
using PMProject.Infrastructure.Importing.Core;
using PMProject.Infrastructure.Importing.Options;


namespace PMProject.Infrastructure.Importing.Importers;


public class ApprovedListImporter : IExcelImporter
{
public string TemplateKey => "ApprovedList";


public int Score(ExcelPackage pkg, TemplateOptions options, ColumnMap map)
{
// 以工作表名線索 + 必填欄位齊備程度 打分
var sheet = pkg.Workbook.Worksheets.First();
var nameHit = options.SheetNameHints.Any(h => sheet.Name.Contains(h, StringComparison.OrdinalIgnoreCase)) ? 50 : 0;
map.AllRequiredPresent(out var missing);
var columnScore = Math.Max(0, 50 - (missing.Count * 10));
return nameHit + columnScore; // 0~100
}


public ImportResult<object> Parse(ExcelPackage pkg, TemplateOptions options, ColumnMap map)
{
var result = new ImportResult<object>();
var sheet = pkg.Workbook.Worksheets.First();
if (!map.AllRequiredPresent(out var missing))
{
foreach (var m in missing) result.Errors.Add(new ImportError(0, $"缺少必填欄位：{m}"));
return result;
}


int rowStart = 2; // 第二列開始
int rowEnd = sheet.Dimension?.Rows ?? 1;


int cTaxId = map.FindColumnIndex(sheet, "TaxId");
int cName = map.FindColumnIndex(sheet, "CompanyName");
int cDate = map.FindColumnIndex(sheet, "ApprovedDate");
int cAmt = map.FindColumnIndex(sheet, "Amount");


for (int r = rowStart; r <= rowEnd; r++)
{
var taxId = sheet.Cells[r, cTaxId].Text?.Trim();
var company = sheet.Cells[r, cName].Text?.Trim();
var date = ParseHelpers.ReadDate(sheet.Cells[r, cDate]);
var amount = ParseHelpers.ReadDecimal(sheet.Cells[r, cAmt]);


if (string.IsNullOrWhiteSpace(taxId)) { result.Warnings.Add(new ImportWarning(r, "TaxId 空白，略過")); continue; }
if (date is null) { result.Warnings.Add(new ImportWarning(r, "核准日無效，略過")); continue; }


result.Rows.Add(new ApprovedCarbonReport
{
TaxId = taxId!,
CompanyName = company ?? string.Empty,
ApprovedDate = date.Value.Date,
Amount = amount ?? 0m
});
}


return result;
}
}