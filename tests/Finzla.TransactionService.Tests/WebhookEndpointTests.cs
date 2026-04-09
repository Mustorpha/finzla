using System.Net;
using System.Net.Http.Json;
using Finzla.TransactionService.Api.DTOs;
using Finzla.TransactionService.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace Finzla.TransactionService.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"TestDb_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor != null) services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));
        });
    }
}

public class WebhookEndpointTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task PostTransaction_ReturnsCreated_WithDerivedSummary()
    {
        var request = new TransactionWebhookRequest
        {
            TransactionId = "TXN-001",
            Amount = 150.00m,
            Currency = "NGN",
            MerchantName = "ShopRite",
            TransactionType = "purchase",
            TransactionDate = new DateTime(2024, 3, 15, 10, 30, 0, DateTimeKind.Utc)
        };

        var response = await _client.PostAsJsonAsync("/webhooks/transactions", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<TransactionWebhookResponse>();
        Assert.NotNull(body);
        Assert.Equal("created", body.Status);
        Assert.Equal("TXN-001", body.TransactionId);
        Assert.NotNull(body.MerchantDailySummary);
        Assert.Equal("ShopRite", body.MerchantDailySummary.MerchantName);
        Assert.Equal(150.00m, body.MerchantDailySummary.TotalAmount);
        Assert.Equal(1, body.MerchantDailySummary.TransactionCount);
    }

    [Fact]
    public async Task PostDuplicateTransaction_ReturnsOk_WithDuplicateStatus()
    {
        var request = new TransactionWebhookRequest
        {
            TransactionId = "TXN-DUPE-001",
            Amount = 75.50m,
            Currency = "NGN",
            MerchantName = "Jumia",
            TransactionType = "purchase",
            TransactionDate = new DateTime(2024, 3, 15, 14, 0, 0, DateTimeKind.Utc)
        };

        var first = await _client.PostAsJsonAsync("/webhooks/transactions", request);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await _client.PostAsJsonAsync("/webhooks/transactions", request);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);

        var body = await second.Content.ReadFromJsonAsync<TransactionWebhookResponse>();
        Assert.NotNull(body);
        Assert.Equal("duplicate", body.Status);
    }
}
