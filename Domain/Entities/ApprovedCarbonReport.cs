namespace PMProject.Domain.Entities;


public class ApprovedCarbonReport
{
public int Id { get; set; }
public string TaxId { get; set; } = default!;
public string CompanyName { get; set; } = default!;
public DateTime ApprovedDate { get; set; }
public decimal Amount { get; set; }
public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}