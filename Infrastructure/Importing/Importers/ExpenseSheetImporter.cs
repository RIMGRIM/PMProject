using OfficeOpenXml;
using PMProject.Infrastructure.Importing.Abstractions;
using PMProject.Infrastructure.Importing.Core;
using PMProject.Infrastructure.Importing.Options;
using PMProject.Infrastructure.Finish;


namespace PMProject.Infrastructure.Importing.Importers;


public class ExpenseSheetImporter : IExcelImporter
{
public string TemplateKey => "ExpenseSheet";


public int Score(ExcelPackage pkg, TemplateOptions options, ColumnMap map)
{
var sheet = pkg.Workbook.Worksheets.First();
var nameHit = options.SheetNameHints.Any(h => sheet.Name.Contains(h, StringComparison.OrdinalIgnoreCase)) ? 50 : 0;
map.AllRequiredPresent(out var missing);
var columnScore = Math.Max(0, 50 - (missing.Count * 15));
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


int rowStart = 2; // 假設第1列為標題
int rowEnd = sheet.Dimension?.Rows ?? 1;


int cAcc = map.FindColumnIndex(sheet, "Account");
int cDate = map.FindColumnIndex(sheet, "SpendDate");
int cAmt = map.FindColumnIndex(sheet, "SpendAmount");


for (int r = rowStart; r <= rowEnd; r++)
{
var acc = sheet.Cells[r, cAcc].Text?.Trim();
var dt = ParseHelpers.ReadDate(sheet.Cells[r, cDate]);
var amt = ParseHelpers.ReadDecimal(sheet.Cells[r, cAmt]);


if (string.IsNullOrWhiteSpace(acc)) { result.Warnings.Add(new ImportWarning(r, "會員帳號空白，略過")); continue; }
if (dt is null) { result.Warnings.Add(new ImportWarning(r, "支出日期無效，略過")); continue; }
if (amt is null) { result.Warnings.Add(new ImportWarning(r, "支出金額無效，略過")); continue; }


result.Rows.Add(new ExpenseEntry
{
Account = acc!,
SpendDate = dt.Value.Date,
Amount = amt.Value
});
}


return result;
}
}