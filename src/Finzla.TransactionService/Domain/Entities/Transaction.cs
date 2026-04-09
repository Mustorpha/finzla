namespace Finzla.TransactionService.Domain.Entities;

public class Transaction
{
    public Guid Id { get; set; }
    public string ExternalTransactionId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string MerchantName { get; set; } = string.Empty;
    public string TransactionType { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
    public DateTime IngestedAt { get; set; }
}
