namespace Finzla.TransactionService.Domain.Entities;

public class MerchantDailySummary
{
    public Guid Id { get; set; }
    public string MerchantName { get; set; } = string.Empty;
    public DateOnly SummaryDate { get; set; }
    public decimal TotalAmount { get; set; }
    public int TransactionCount { get; set; }
    public decimal AverageAmount { get; set; }
    public DateTime LastUpdatedAt { get; set; }
}
