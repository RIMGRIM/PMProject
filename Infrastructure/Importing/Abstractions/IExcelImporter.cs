using OfficeOpenXml;
using PMProject.Infrastructure.Importing.Options;
using PMProject.Infrastructure.Importing.Core;
using PMProject.Infrastructure.Importing.Abstractions;


namespace PMProject.Infrastructure.Importing.Abstractions;


public interface IExcelImporter
{
/// <summary>模板代號（對應 appsettings: Importing:Templates 的鍵名）</summary>
string TemplateKey { get; }


/// <summary>由 TemplateResolver 呼叫，用於打分判斷本 Importer 是否符合（分數越高越匹配）。</summary>
int Score(ExcelPackage pkg, TemplateOptions options, ColumnMap map);


/// <summary>正式解析成領域模型。</summary>
ImportResult<object> Parse(ExcelPackage pkg, TemplateOptions options, ColumnMap map);
}