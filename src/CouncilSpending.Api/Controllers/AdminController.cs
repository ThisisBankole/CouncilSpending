using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Application.Commands.Admin.TriggerCouncilScrape;
using CouncilSpending.Application.Queries.Admin.GetScrapeJobs;
using CouncilSpending.Application.Interfaces;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Infrastructure.Services;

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
    private readonly BackfillService _backfillService;
    private readonly IBackgroundJobRunRepository _backgroundJobRunRepository;

    public AdminController(
        IMediator mediator,
        ILogger<AdminController> logger,
        ITransactionRepository transactionRepository,
        ICouncilRepository councilRepository,
        ISearchService searchService,
        BackfillService backfillService,
        IBackgroundJobRunRepository backgroundJobRunRepository)
    {
        _mediator = mediator;
        _logger = logger;
        _transactionRepository = transactionRepository;
        _councilRepository = councilRepository;
        _searchService = searchService;
        _backfillService = backfillService;
        _backgroundJobRunRepository = backgroundJobRunRepository;
    }

    /// <summary>
    /// Start a historical backfill: walks each council's scraping progression
    /// (from April 2025) until caught up. One run at a time.
    /// </summary>
    [HttpPost("backfill/start")]
    public IActionResult StartBackfill([FromBody] BackfillRequest? request)
    {
        if (!_backfillService.TryStart(request?.Councils, request?.DelaySeconds ?? 4, out var reason))
        {
            return Conflict(new { message = reason });
        }

        return Ok(new
        {
            success = true,
            message = "Backfill started",
            statusUrl = "/api/Admin/backfill/status"
        });
    }

    [HttpGet("backfill/status")]
    public IActionResult BackfillStatus()
    {
        var status = _backfillService.Status;
        if (status == null) return Ok(new { running = false, message = "No backfill has run since startup" });
        return Ok(new
        {
            running = status.CompletedAt == null,
            status.RunId,
            status.StartedAt,
            status.CompletedAt,
            status.TotalCouncils,
            status.CouncilsDone,
            status.CouncilsWithFailures,
            status.CurrentCouncil,
            results = status.CouncilResults
        });
    }

    /// <summary>Coverage grid for a backfill run: per council, which periods landed.</summary>
    [HttpGet("backfill/coverage")]
    public async Task<IActionResult> BackfillCoverage([FromQuery] int runId)
    {
        var run = await _backgroundJobRunRepository.GetByIdWithJobsAsync(runId);
        if (run == null) return NotFound(new { message = $"Run {runId} not found" });

        var councils = await _councilRepository.GetAllAsync();
        var councilNames = councils.ToDictionary(c => c.Id, c => c.Slug);

        var coverage = run.ScrapeJobs
            .GroupBy(j => j.CouncilId)
            .ToDictionary(
                g => councilNames.GetValueOrDefault(g.Key, g.Key.ToString()),
                g => g.OrderBy(j => j.Year).ThenBy(j => j.Month).Select(j => new
                {
                    j.Month,
                    j.Year,
                    j.Status,
                    j.ErrorMessage
                }));

        return Ok(new
        {
            runId,
            run.Status,
            run.StartedAt,
            run.CompletedAt,
            totalJobs = run.ScrapeJobs.Count,
            completed = run.ScrapeJobs.Count(j => j.Status == "completed"),
            failed = run.ScrapeJobs.Count(j => j.Status == "failed"),
            coverage
        });
    }

    public class BackfillRequest
    {
        public List<string>? Councils { get; set; }
        public int? DelaySeconds { get; set; }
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