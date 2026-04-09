using Finzla.TransactionService.Api.DTOs;
using Finzla.TransactionService.Domain.Entities;
using Finzla.TransactionService.Domain.Interfaces;

namespace Finzla.TransactionService.Services;

public class TransactionProcessingService(
    ITransactionRepository repository,
    ILogger<TransactionProcessingService> logger)
{
    private readonly ITransactionRepository _repository = repository;
    private readonly ILogger<TransactionProcessingService> _logger = logger;

    public async Task<ProcessingResult> ProcessAsync(TransactionWebhookRequest request, CancellationToken ct = default)
    {
        if (await _repository.ExistsAsync(request.TransactionId, ct))
        {
            _logger.LogInformation("Duplicate transaction {TransactionId} ignored", request.TransactionId);
            return ProcessingResult.Duplicate;
        }

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            ExternalTransactionId = request.TransactionId,
            Amount = request.Amount,
            Currency = request.Currency,
            MerchantName = request.MerchantName,
            TransactionType = request.TransactionType,
            TransactionDate = request.TransactionDate,
            IngestedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(transaction, ct);

        await UpdateMerchantDailySummaryAsync(transaction, ct);

        _logger.LogInformation("Processed transaction {TransactionId}", request.TransactionId);
        return ProcessingResult.Created;
    }

    private async Task UpdateMerchantDailySummaryAsync(Transaction transaction, CancellationToken ct)
    {
        var summaryDate = DateOnly.FromDateTime(transaction.TransactionDate);
        var existing = await _repository.GetMerchantDailySummaryAsync(
            transaction.MerchantName, summaryDate, ct);

        var summary = existing ?? new MerchantDailySummary
        {
            Id = Guid.NewGuid(),
            MerchantName = transaction.MerchantName,
            SummaryDate = summaryDate
        };

        if (existing is null)
        {
            summary.TotalAmount = transaction.Amount;
            summary.TransactionCount = 1;
            summary.AverageAmount = transaction.Amount;
        }
        else
        {
            summary.TotalAmount += transaction.Amount;
            summary.TransactionCount += 1;
            summary.AverageAmount = summary.TotalAmount / summary.TransactionCount;
        }

        summary.LastUpdatedAt = DateTime.UtcNow;

        await _repository.UpsertMerchantDailySummaryAsync(summary, ct);
    }
}

public enum ProcessingResult
{
    Created,
    Duplicate
}
