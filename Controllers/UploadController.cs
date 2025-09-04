using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using PMProject.Infrastructure.Importing.Core;
using PMProject.Infrastructure.Importing.Abstractions;


namespace PMProject.Controllers;


public class UploadController(TemplateResolver resolver, ImportService importService) : Controller
{
[HttpGet]
public IActionResult Index() => View();


[HttpPost]
[RequestSizeLimit(50_000_000)]
public async Task<IActionResult> Index(IFormFile file, CancellationToken ct)
{
if (file is null || file.Length == 0) return BadRequest("檔案為空");
using var stream = file.OpenReadStream();
using var pkg = new ExcelPackage(stream);


var (importer, options, map) = resolver.Resolve(pkg);
var parsed = importer.Parse(pkg, options, map);
if (parsed.HasErrors) return BadRequest(string.Join("; ", parsed.Errors.Select(e => e.Message)));


// 目前僅支援 ApprovedCarbonReport，若未來有多模型可用模式比對或範型改造
var rows = parsed.Rows.OfType<PMProject.Domain.Entities.ApprovedCarbonReport>();
var saved = await importService.UpsertApprovedReportsAsync(rows, ct);


TempData["ResultMsg"] = $"成功處理 {saved} 筆，警告 {parsed.Warnings.Count} 則。";
return RedirectToAction(nameof(Index));
}
}