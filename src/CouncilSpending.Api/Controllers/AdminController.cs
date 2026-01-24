using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Application.Commands.Admin.TriggerCouncilScrape;
using CouncilSpending.Application.Queries.Admin.GetScrapeJobs;
using CouncilSpending.Application.Interfaces;
using CouncilSpending.Domain.Repositories;

namespace CouncilSpending.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminController> _logger;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICouncilRepository _councilRepository;
    private readonly ISearchService _searchService;

    public AdminController(
        IMediator mediator, 
        ILogger<AdminController> logger,
        ITransactionRepository transactionRepository,
        ICouncilRepository councilRepository,
        ISearchService searchService)
    {
        _mediator = mediator;
        _logger = logger;
        _transactionRepository = transactionRepository;
        _councilRepository = councilRepository;
        _searchService = searchService;
    }

    [HttpPost("scrape/trigger")]
    public async Task<IActionResult> TriggerScrape([FromBody] TriggerScrapeRequest request)
    {
        var userId = User.FindFirst("sub")?.Value 
                     ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value
                     ?? "unknown";

        var command = new TriggerCouncilScrapeCommand
        {
            CouncilId = request.CouncilId,
            Month = request.Month,
            Year = request.Year,
            TriggeredBy = userId
        };

        var result = await _mediator.Send(command);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new
        {
            success = true,
            message = result.Message,
            jobId = result.JobId
        });
    }

    [HttpGet("scrape/jobs")]
    public async Task<IActionResult> GetScrapeJobs(
        [FromQuery] string? status = null,
        [FromQuery] int? councilId = null,
        [FromQuery] int limit = 50)
    {
        var query = new GetScrapeJobsQuery
        {
            Status = status,
            CouncilId = councilId,
            Limit = limit
        };

        var result = await _mediator.Send(query);

        return Ok(result.Jobs);
    }

    /// <summary>
    /// Bulk index all transactions from PostgreSQL to Azure Search
    /// </summary>
    [AllowAnonymous]
    [HttpPost("reindex-all")]
    public async Task<IActionResult> ReindexAll([FromQuery] int batchSize = 10000)
    {
        try
        {
            _logger.LogInformation("Starting bulk reindex of all transactions");

            var councils = await _councilRepository.GetAllAsync();
            var councilDict = councils.ToDictionary(c => c.Id, c => c.DisplayName);

            int totalIndexed = 0;
            int currentPage = 1;
            bool hasMore = true;

            while (hasMore)
            {
                _logger.LogInformation("Processing batch {Page}", currentPage);

                var (transactions, _) = await _transactionRepository.GetFilteredTransactionsAsync(
                    councilIds: null,
                    startDate: null,
                    endDate: null,
                    minAmount: null,
                    maxAmount: null,
                    vendorSearch: null,
                    category: null,
                    fiscalYear: null,
                    sortBy: "date",
                    sortOrder: "asc",
                    page: currentPage,
                    pageSize: batchSize
                );

                if (!transactions.Any())
                {
                    hasMore = false;
                    break;
                }

                var documents = transactions.Select(t => new TransactionSearchDocument
                {
                    Id = t.Id.ToString(),
                    CouncilId = t.CouncilId,
                    CouncilName = councilDict.GetValueOrDefault(t.CouncilId, "Unknown"),
                    ExtractedDate = new DateTimeOffset(DateTime.SpecifyKind(t.ExtractedDate, DateTimeKind.Utc)),
                    ExtractedVendor = t.ExtractedVendor,
                    ExtractedAmount = (double)(t.ExtractedAmount?.Amount ?? 0),
                    ExtractedCategory = t.ExtractedCategory,
                    ExtractedPurpose = t.ExtractedPurpose,
                    FiscalYear = t.ExtractedDate.Month >= 4 ? t.ExtractedDate.Year : t.ExtractedDate.Year - 1
                }).ToList();

                await _searchService.IndexTransactionsBatchAsync(documents);

                totalIndexed += documents.Count;
                _logger.LogInformation("Indexed {Count} transactions. Total: {Total}", documents.Count, totalIndexed);

                if (transactions.Count < batchSize)
                {
                    hasMore = false;
                }

                currentPage++;
            }

            _logger.LogInformation("Bulk reindex completed. Total indexed: {Total}", totalIndexed);

            return Ok(new
            {
                Message = "Reindex completed successfully",
                TotalIndexed = totalIndexed
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during bulk reindex");
            return StatusCode(500, new { Error = ex.Message });
        }
    }
}

public record TriggerScrapeRequest(int CouncilId, string Month, int Year);