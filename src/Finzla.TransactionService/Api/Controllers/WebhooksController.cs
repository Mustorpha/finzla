using Finzla.TransactionService.Api.DTOs;
using Finzla.TransactionService.Domain.Interfaces;
using Finzla.TransactionService.Services;
using Microsoft.AspNetCore.Mvc;

namespace Finzla.TransactionService.Api.Controllers;

[ApiController]
[Route("webhooks")]
public class WebhooksController(
    TransactionProcessingService processingService,
    ITransactionRepository repository) : ControllerBase
{
    private readonly TransactionProcessingService _processingService = processingService;
    private readonly ITransactionRepository _repository = repository;

    [HttpPost("transactions")]
    public async Task<IActionResult> IngestTransaction(
        [FromBody] TransactionWebhookRequest request,
        CancellationToken ct)
    {
        var result = await _processingService.ProcessAsync(request, ct);

        var summaryDate = DateOnly.FromDateTime(request.TransactionDate);
        var summary = await _repository.GetMerchantDailySummaryAsync(
            request.MerchantName, summaryDate, ct);

        var response = new TransactionWebhookResponse
        {
            Status = result == ProcessingResult.Created ? "created" : "duplicate",
            TransactionId = request.TransactionId,
            MerchantDailySummary = summary is not null ? new MerchantSummaryDto
            {
                MerchantName = summary.MerchantName,
                Date = summary.SummaryDate.ToString("yyyy-MM-dd"),
                TotalAmount = summary.TotalAmount,
                TransactionCount = summary.TransactionCount,
                AverageAmount = summary.AverageAmount
            } : null
        };

        return result == ProcessingResult.Created
            ? Created("", response)
            : Ok(response);
    }
}
