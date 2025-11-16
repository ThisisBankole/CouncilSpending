using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouncilsController : ControllerBase
{
    private readonly ICouncilRepository _councilRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly SpendingDbContext _context;
    private readonly ILogger<CouncilsController> _logger;

    public CouncilsController(
        ICouncilRepository councilRepository,
        ITransactionRepository transactionRepository,
        SpendingDbContext context,
        ILogger<CouncilsController> logger)
    {
        _councilRepository = councilRepository;
        _transactionRepository = transactionRepository;
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var councils = await _councilRepository.GetAllAsync();

        var summaries = new List<object>();

        foreach (var council in councils)
        {
            var count = await _transactionRepository.GetCountByCouncilAsync(council.Id);
            var total = await _transactionRepository.GetTotalAmountByCouncilAsync(council.Id);

            var transactions = await _transactionRepository.GetByCouncilAsync(council.Id);
            var dateRange = transactions.Any()
                ? new
                {
                    start = transactions.Min(t => t.ExtractedDate),
                    end = transactions.Max(t => t.ExtractedDate)
                }
                : new { start = DateTime.UtcNow, end = DateTime.UtcNow };

            summaries.Add(new
            {
                id = council.Id,
                slug = council.Slug,
                displayName = council.DisplayName,
                totalSpending = total,
                transactionCount = count,
                dateRange
            });
        }

        return Ok(summaries);
    }

    /// <summary>
    /// Get council by slug (e.g., "salford")
    /// </summary>
    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var council = await _councilRepository.GetBySlugAsync(slug);

        if (council == null)
        {
            return NotFound(new { message = $"Council '{slug}' not found" });
        }

        return Ok(new
        {
            council.Id,
            council.Slug,
            council.DisplayName,
            council.WebsiteUrl,
            TemporalPattern = council.TemporalPattern.ToString(),
            FileFormat = council.FileFormat.ToString(),
            AccessPattern = council.AccessPattern.ToString(),
            council.Population,
            council.LastScraped,
            council.CreatedAt
        });
    }

    /// <summary>
    /// Get council's column schema (e.g., /api/councils/salford/schema)
    /// </summary>
    [HttpGet("{slug}/schema")]
    public async Task<IActionResult> GetSchema(string slug)
    {
        var council = await _councilRepository.GetBySlugAsync(slug);

        if (council == null)
        {
            return NotFound(new { message = $"Council '{slug}' not found" });
        }

        var councilWithSchemas = await _councilRepository.GetWithSchemasAsync(council.Id);

        return Ok(new
        {
            Council = council.DisplayName,
            Columns = councilWithSchemas!.Schemas.Select(s => new
            {
                s.ColumnName,
                s.DisplayName,
                s.ColumnType,
                s.IsVendorField,
                s.IsAmountField,
                s.IsDateField,
                s.IsCategoryField
            })
        });
    }

    /// <summary>
    /// Check if council exists
    /// </summary>
    [HttpGet("{slug}/exists")]
    public async Task<IActionResult> Exists(string slug)
    {
        var exists = await _councilRepository.ExistsAsync(slug);

        return Ok(new { slug, exists });
    }

    /// <summary>
    /// Get council summary with spending statistics
    /// </summary>
    [HttpGet("{slug}/summary")]
    public async Task<IActionResult> GetSummary(string slug)
    {
        var council = await _councilRepository.GetBySlugAsync(slug);

        if (council == null)
        {
            return NotFound(new { message = $"Council '{slug}' not found" });
        }

        var count = await _transactionRepository.GetCountByCouncilAsync(council.Id);
        var total = await _transactionRepository.GetTotalAmountByCouncilAsync(council.Id);

        var transactions = await _transactionRepository.GetByCouncilAsync(council.Id);
        var dateRange = transactions.Any()
            ? new
            {
                start = transactions.Min(t => t.ExtractedDate),
                end = transactions.Max(t => t.ExtractedDate)
            }
            : new { start = DateTime.UtcNow, end = DateTime.UtcNow };

        return Ok(new
        {
            id = council.Id,
            slug = council.Slug,
            displayName = council.DisplayName,
            totalSpending = total,
            transactionCount = count,
            dateRange
        });
    }

    /// <summary>
    /// Get data coverage across all councils
    /// </summary>
    [HttpGet("coverage")]
    public async Task<IActionResult> GetCoverage()
    {
        var sql = @"
            SELECT 
                c.display_name as ""CouncilName"",
                MIN(t.extracted_date) as ""FromDate"",
                MAX(t.extracted_date) as ""ToDate"",
                COUNT(t.id)::int as ""TransactionCount""
            FROM councils c
            LEFT JOIN transactions t ON t.council_id = c.id
            GROUP BY c.id, c.display_name
            HAVING COUNT(t.id) > 0
            ORDER BY c.display_name";

        var coverageData = await _context.Database
            .SqlQueryRaw<CouncilCoverageDto>(sql)
            .ToListAsync();
        
        return Ok(new
        {
            councils = coverageData.Select(c => new
            {
                council = c.CouncilName,
                from = c.FromDate,
                to = c.ToDate,
                transactionCount = c.TransactionCount
            }),
            totalCouncils = coverageData.Count,
            overallFrom = coverageData.Min(c => c.FromDate),
            overallTo = coverageData.Max(c => c.ToDate)
        });
    }
}

public class CouncilCoverageDto
{
    public string CouncilName { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int TransactionCount { get; set; }
}