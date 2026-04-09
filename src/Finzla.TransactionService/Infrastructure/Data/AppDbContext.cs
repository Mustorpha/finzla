using Finzla.TransactionService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Finzla.TransactionService.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<MerchantDailySummary> MerchantDailySummaries => Set<MerchantDailySummary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.HasIndex(t => t.ExternalTransactionId).IsUnique();
            entity.Property(t => t.Amount).HasPrecision(18, 2);
            entity.Property(t => t.Currency).HasMaxLength(3);
            entity.Property(t => t.MerchantName).HasMaxLength(256);
            entity.Property(t => t.TransactionType).HasMaxLength(50);
        });

        modelBuilder.Entity<MerchantDailySummary>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.HasIndex(s => new { s.MerchantName, s.SummaryDate }).IsUnique();
            entity.Property(s => s.TotalAmount).HasPrecision(18, 2);
            entity.Property(s => s.AverageAmount).HasPrecision(18, 2);
            entity.Property(s => s.MerchantName).HasMaxLength(256);
        });
    }
}
