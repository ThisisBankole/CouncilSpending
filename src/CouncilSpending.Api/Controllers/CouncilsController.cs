using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CouncilSpending.Infrastructure.Persistence;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Infrastructure.Services;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouncilsController : ControllerBase
{
    private readonly SpendingDbContext _context;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICouncilRepository _councilRepository;
    private readonly ILogger<CouncilsController> _logger;

    public CouncilsController(
        SpendingDbContext context,
        ITransactionRepository transactionRepository,
        ICouncilRepository councilRepository,
        ILogger<CouncilsController> logger)
    {
        _context = context;
        _transactionRepository = transactionRepository;
        _councilRepository = councilRepository;
        _logger = logger;
    }
    /// <summary>
    /// Get all councils with basic info
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var councils = await _context.Councils
            .OrderBy(c => c.DisplayName)
            .ToListAsync();

        var result = councils.Select(council => new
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
            TransactionCount = council.TransactionCount
        }).ToList();

        return Ok(result);
    }

    /// <summary>
    /// Get council by slug with full details
    /// </summary>
    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var council = await _context.Councils
            .Where(c => c.Slug == slug.ToLowerInvariant())
            .Select(c => new
            {
                c.Id,
                c.Slug,
                c.DisplayName,
                c.WebsiteUrl,
                TemporalPattern = c.TemporalPattern.ToString(),
                FileFormat = c.FileFormat.ToString(),
                AccessPattern = c.AccessPattern.ToString(),
                c.Population,
                c.LastScraped,
                c.CreatedAt,
                TransactionCount = c.Transactions.Count,
                SchemaCount = c.Schemas.Count,
                FileCount = c.ScrapedFiles.Count
            })
            .FirstOrDefaultAsync();

        if (council == null)
        {
            return NotFound(new { message = $"Council '{slug}' not found" });
        }

        return Ok(council);
    }

    /// <summary>
    /// Get council's schema mapping
    /// </summary>
    [HttpGet("{slug}/schema")]
    public async Task<IActionResult> GetSchema(string slug)
    {
        var council = await _context.Councils
            .Include(c => c.Schemas)
            .FirstOrDefaultAsync(c => c.Slug == slug.ToLowerInvariant());

        if (council == null)
        {
            return NotFound(new { message = $"Council '{slug}' not found" });
        }

        return Ok(new
        {
            Council = council.DisplayName,
            Columns = council.Schemas
                .OrderBy(s => s.ColumnName)
                .Select(s => new
                {
                    s.ColumnName,
                    s.DisplayName,
                    s.ColumnType,
                    s.IsVendorField,
                    s.IsAmountField,
                    s.IsDateField,
                    s.IsCategoryField,
                    s.IsPurposeField
                })
        });
    }

    /// <summary>
    /// Get top vendors for a council
    /// </summary>
    [HttpGet("{slug}/vendors/top")]
    public async Task<IActionResult> GetTopVendors(string slug, [FromQuery] int limit = 10)
    {
        var council = await _context.Councils
            .FirstOrDefaultAsync(c => c.Slug == slug.ToLowerInvariant());

        if (council == null)
        {
            return NotFound(new { message = $"Council '{slug}' not found" });
        }

        var topVendors = await _context.Transactions
            .Where(t => t.CouncilId == council.Id)
            .GroupBy(t => t.ExtractedVendor)
            .Select(g => new
            {
                Name = g.Key,
                TotalAmount = g.Sum(t => t.ExtractedAmount.Amount),
                PaymentCount = g.Count()
            })
            .OrderByDescending(v => v.TotalAmount)
            .Take(limit)
            .ToListAsync();

        return Ok(topVendors);
    }

    /// <summary>
    /// Get spending summary for a council
    /// </summary>
    [HttpGet("{slug}/summary")]
    public async Task<IActionResult> GetSummary(string slug)
    {
        var summary = await _context.Councils
            .Where(c => c.Slug == slug.ToLowerInvariant())
            .Select(c => new
            {
                c.Id,
                c.Slug,
                c.DisplayName,
                TransactionCount = c.Transactions.Count,
                TotalSpending = c.Transactions.Sum(t => (decimal?)t.ExtractedAmount.Amount) ?? 0,
                DateRange = c.Transactions.Any()
                    ? new
                    {
                        Start = c.Transactions.Min(t => t.ExtractedDate),
                        End = c.Transactions.Max(t => t.ExtractedDate)
                    }
                    : null
            })
            .FirstOrDefaultAsync();

        if (summary == null)
        {
            return NotFound(new { message = $"Council '{slug}' not found" });
        }

        return Ok(summary);
    }

    /// <summary>
    /// Check if council exists
    /// </summary>
    [HttpGet("{slug}/exists")]
    public async Task<IActionResult> Exists(string slug)
    {
        var exists = await _context.Councils
            .AnyAsync(c => c.Slug == slug.ToLowerInvariant());

        return Ok(new { slug, exists });
    }

    /// <summary>
    /// Get data coverage across all councils
    /// </summary>
    [HttpGet("coverage")]
    public async Task<IActionResult> GetCoverage()
    {
        var coverageData = await _context.Councils
            .Where(c => c.Transactions.Any())
            .Select(c => new
            {
                Council = c.DisplayName,
                From = c.Transactions.Min(t => t.ExtractedDate),
                To = c.Transactions.Max(t => t.ExtractedDate),
                TransactionCount = c.Transactions.Count
            })
            .OrderBy(c => c.Council)
            .ToListAsync();

        return Ok(new
        {
            Councils = coverageData,
            TotalCouncils = coverageData.Count,
            OverallFrom = coverageData.Any() ? coverageData.Min(c => c.From) : (DateTime?)null,
            OverallTo = coverageData.Any() ? coverageData.Max(c => c.To) : (DateTime?)null
        });
    }

    /// <summary>
    /// Get all councils with transaction counts
    /// </summary>
    [HttpGet("with-counts")]
    public async Task<IActionResult> GetCouncilsWithCounts()
    {
        var councils = await _councilRepository.GetAllAsync();
        var councilsWithCounts = new List<object>();

        foreach (var council in councils)
        {
            var count = await _transactionRepository.GetCountByCouncilAsync(council.Id);
            councilsWithCounts.Add(new
            {
                council.Id,
                council.Slug,
                council.DisplayName,
                TransactionCount = count
            });
        }

        return Ok(councilsWithCounts);
    }

    [HttpPost("update-council-counts")]
    public async Task<IActionResult> UpdateCouncilCounts([FromServices] CouncilStatsService statsService)
    {
        await statsService.UpdateTransactionCountsAsync();
        return Ok(new { message = "Transaction counts updated" });
    }
}