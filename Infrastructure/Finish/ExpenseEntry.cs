namespace PMProject.Infrastructure.Finish;


public class ExpenseEntry
{
public int Id { get; set; }
public string Account { get; set; } = string.Empty; // 會員帳號
public DateTime SpendDate { get; set; } // 支出日期
public decimal Amount { get; set; } // 支出金額
public DateTime CreatedAt { get; set; }

}