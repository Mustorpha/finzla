using System.ComponentModel.DataAnnotations;

namespace Finzla.TransactionService.Api.DTOs;

public class TransactionWebhookRequest
{
    [Required]
    public string TransactionId { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = string.Empty;

    [Required]
    public string MerchantName { get; set; } = string.Empty;

    [Required]
    public string TransactionType { get; set; } = string.Empty;

    [Required]
    public DateTime TransactionDate { get; set; }
}
