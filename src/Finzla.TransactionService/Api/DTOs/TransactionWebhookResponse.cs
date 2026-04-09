namespace Finzla.TransactionService.Api.DTOs;

public class TransactionWebhookResponse
{
    public string Status { get; set; } = string.Empty;
    public string TransactionId { get; set; } = string.Empty;
    public MerchantSummaryDto? MerchantDailySummary { get; set; }
}

public class MerchantSummaryDto
{
    public string MerchantName { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int TransactionCount { get; set; }
    public decimal AverageAmount { get; set; }
}
