using Microsoft.EntityFrameworkCore;
using PMProject.Data;
using PMProject.Domain.Entities;


namespace PMProject.Infrastructure.Importing.Core;


public class ImportService(PMDbContext db)
{
/// <summary>
/// 以 TaxId + ApprovedDate（取日期，不含時間） 去重；已存在則更新 Amount/CompanyName。
/// </summary>
public async Task<int> UpsertApprovedReportsAsync(IEnumerable<ApprovedCarbonReport> rows, CancellationToken ct = default)
{
var count = 0;
foreach (var row in rows)
{
var dateOnly = row.ApprovedDate.Date;
var existing = await db.ApprovedCarbonReports
.FirstOrDefaultAsync(x => x.TaxId == row.TaxId && x.ApprovedDate.Date == dateOnly, ct);


if (existing is null)
{
db.ApprovedCarbonReports.Add(row);
}
else
{
existing.CompanyName = row.CompanyName;
existing.Amount = row.Amount;
}
count++;
}
await db.SaveChangesAsync(ct);
return count;
}
}