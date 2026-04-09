using Finzla.TransactionService.Domain.Entities;
using Finzla.TransactionService.Domain.Interfaces;
using Finzla.TransactionService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Finzla.TransactionService.Infrastructure.Repositories;

public class TransactionRepository(AppDbContext context) : ITransactionRepository
{
    private readonly AppDbContext _context = context;

    public async Task<bool> ExistsAsync(string externalTransactionId, CancellationToken ct = default)
    {
        return await _context.Transactions
            .AnyAsync(t => t.ExternalTransactionId == externalTransactionId, ct);
    }

    public async Task AddAsync(Transaction transaction, CancellationToken ct = default)
    {
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<MerchantDailySummary?> GetMerchantDailySummaryAsync(
        string merchantName, DateOnly date, CancellationToken ct = default)
    {
        return await _context.MerchantDailySummaries
            .FirstOrDefaultAsync(s => s.MerchantName == merchantName && s.SummaryDate == date, ct);
    }

    public async Task UpsertMerchantDailySummaryAsync(MerchantDailySummary summary, CancellationToken ct = default)
    {
        var existing = await GetMerchantDailySummaryAsync(summary.MerchantName, summary.SummaryDate, ct);

        if (existing is null)
        {
            _context.MerchantDailySummaries.Add(summary);
        }
        else
        {
            existing.TotalAmount = summary.TotalAmount;
            existing.TransactionCount = summary.TransactionCount;
            existing.AverageAmount = summary.AverageAmount;
            existing.LastUpdatedAt = summary.LastUpdatedAt;
        }

        await _context.SaveChangesAsync(ct);
    }
}
