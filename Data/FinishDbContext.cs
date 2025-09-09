// 路徑：Data/FinishDbContext.cs
using Microsoft.EntityFrameworkCore;
using PMProject.Infrastructure.Finish;

namespace PMProject.Data
{
    public class FinishDbContext : DbContext
    {
        public FinishDbContext(DbContextOptions<FinishDbContext> options) : base(options) { }

        public DbSet<ExpenseEntry> ExpenseEntries => Set<ExpenseEntry>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 對應到固定資料表 F20250815
            modelBuilder.Entity<ExpenseEntry>().ToTable("F20250815");
            modelBuilder.Entity<ExpenseEntry>().HasKey(x => x.Id);
            modelBuilder.Entity<ExpenseEntry>().Property(x => x.Account).HasMaxLength(64).IsRequired();
            modelBuilder.Entity<ExpenseEntry>().Property(x => x.Amount).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<ExpenseEntry>().HasIndex(x => new { x.Account, x.SpendDate });
            modelBuilder.Entity<ExpenseEntry>().Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        }
    }
}
