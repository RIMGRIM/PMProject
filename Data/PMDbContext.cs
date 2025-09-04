using Microsoft.EntityFrameworkCore;
using PMProject.Domain.Entities;


namespace PMProject.Data;


public class PMDbContext(DbContextOptions<PMDbContext> options) : DbContext(options)
{
public DbSet<ApprovedCarbonReport> ApprovedCarbonReports => Set<ApprovedCarbonReport>();


protected override void OnModelCreating(ModelBuilder modelBuilder)
{
// 去重索引：TaxId + ApprovedDate(只取日期)
modelBuilder.Entity<ApprovedCarbonReport>()
.HasIndex(x => new { x.TaxId, x.ApprovedDate })
.IsUnique(false); // 還是用服務層做日粒度去重
}
}