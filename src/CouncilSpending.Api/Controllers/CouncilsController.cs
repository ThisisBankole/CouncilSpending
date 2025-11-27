using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CouncilSpending.Infrastructure.Persistence;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouncilsController : ControllerBase
{
    private readonly SpendingDbContext _context;
    private readonly ILogger<CouncilsController> _logger;

    public CouncilsController(
        SpendingDbContext context,
        ILogger<CouncilsController> logger)
    {
        _context = context;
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
                c.LastScraped
            })
            .ToListAsync();

        return Ok(councils);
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
}