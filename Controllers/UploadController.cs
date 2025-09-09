using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using PMProject.Infrastructure.Importing.Core;
using PMProject.Infrastructure.Importing.Abstractions;
using PMProject.Infrastructure.Finish;

namespace PMProject.Controllers;

public class UploadController(TemplateResolver resolver, ImportService importService, FinishImportService finishService) : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    [RequestSizeLimit(50_000_000)]
    public async Task<IActionResult> Index(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest("檔案為空");

        // 將上傳的檔案讀成 ExcelPackage（pkg）
        using var stream = file.OpenReadStream();
        using var pkg = new ExcelPackage(stream);

        var (importer, options, map) = resolver.Resolve(pkg);
        var parsed = importer.Parse(pkg, options, map);
        if (parsed.HasErrors)
            return BadRequest(string.Join("; ", parsed.Errors.Select(e => e.Message)));

        // 依內容型別自動選擇寫入哪個 DB
        if (parsed.Rows.OfType<ExpenseEntry>().Any())
        {
            var rows = parsed.Rows.OfType<ExpenseEntry>();
            var saved = await finishService.UpsertExpensesAsync(rows, ct);
            TempData["ResultMsg"] = $"完成：寫入 FinishDB..F20250815 共 {saved} 筆；警告 {parsed.Warnings.Count} 則。";
        }
        else
        {
            var rows = parsed.Rows.OfType<PMProject.Domain.Entities.ApprovedCarbonReport>();
            var saved = await importService.UpsertApprovedReportsAsync(rows, ct);
            TempData["ResultMsg"] = $"完成：寫入主系統 {saved} 筆；警告 {parsed.Warnings.Count} 則。";
        }

        return RedirectToAction(nameof(Index));
    }
}
