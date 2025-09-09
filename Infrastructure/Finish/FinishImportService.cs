using Microsoft.EntityFrameworkCore;
using PMProject.Data;

namespace PMProject.Infrastructure.Finish;

public class FinishImportService(FinishDbContext db)
{
    /// <summary>
    /// 寫入 FinishDB..F20250815；如需去重，這裡以 (Account, SpendDate) 為鍵做 upsert。
    /// </summary>
    public async Task<int> UpsertExpensesAsync(IEnumerable<ExpenseEntry> rows, CancellationToken ct = default)
    {
        int count = 0;
        foreach (var row in rows)
        {
            var existed = await db.ExpenseEntries
                .FirstOrDefaultAsync(x => x.Account == row.Account, ct);

            if (existed is null)
            {
                row.SpendDate = row.SpendDate.Date;
                db.ExpenseEntries.Add(row);
            }
            else
            {
                existed.SpendDate = row.SpendDate.Date;
                existed.Amount = row.Amount;
                existed.CreatedAt = DateTime.Now;
            }
            count++;
        }
        await db.SaveChangesAsync(ct);
        return count;
    }
}
