using Finzla.TransactionService.Domain.Entities;

namespace Finzla.TransactionService.Domain.Interfaces;

public interface ITransactionRepository
{
    Task<bool> ExistsAsync(string externalTransactionId, CancellationToken ct = default);
    Task AddAsync(Transaction transaction, CancellationToken ct = default);
    Task UpsertMerchantDailySummaryAsync(MerchantDailySummary summary, CancellationToken ct = default);
    Task<MerchantDailySummary?> GetMerchantDailySummaryAsync(string merchantName, DateOnly date, CancellationToken ct = default);
}
