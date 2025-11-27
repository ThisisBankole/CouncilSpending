using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Enums;
using CouncilSpending.Infrastructure.Persistence;

namespace CouncilSpending.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/admin/councils")]
public class AdminCouncilsController : ControllerBase
{
    private readonly SpendingDbContext _context;
    private readonly ILogger<AdminCouncilsController> _logger;

    public AdminCouncilsController(
        SpendingDbContext context,
        ILogger<AdminCouncilsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all councils with stats (admin view)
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
                c.TemporalPattern,
                c.FileFormat,
                c.AccessPattern,
                c.Population,
                c.LastScraped,
                TransactionCount = c.Transactions.Count,
                SchemaCount = c.Schemas.Count,
                FileCount = c.ScrapedFiles.Count,
                c.CreatedAt,
                c.UpdatedAt
            })
            .ToListAsync();

        return Ok(councils);
    }

    /// <summary>
    /// Get single council by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var council = await _context.Councils
            .Where(c => c.Id == id)
            .Select(c => new
            {
                c.Id,
                c.Slug,
                c.DisplayName,
                c.WebsiteUrl,
                c.TemporalPattern,
                c.FileFormat,
                c.AccessPattern,
                c.Population,
                c.LastScraped,
                TransactionCount = c.Transactions.Count,
                SchemaCount = c.Schemas.Count,
                FileCount = c.ScrapedFiles.Count,
                Schemas = c.Schemas.Select(s => new
                {
                    s.Id,
                    s.ColumnName,
                    s.DisplayName,
                    s.IsVendorField,
                    s.IsAmountField,
                    s.IsDateField
                }),
                c.CreatedAt,
                c.UpdatedAt
            })
            .FirstOrDefaultAsync();

        if (council == null)
        {
            return NotFound(new { message = $"Council with ID {id} not found" });
        }

        return Ok(council);
    }

    /// <summary>
    /// Create new council
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCouncilRequest request)
    {
        // Validate slug is unique
        if (await _context.Councils.AnyAsync(c => c.Slug == request.Slug.ToLowerInvariant()))
        {
            return BadRequest(new { message = "A council with this slug already exists" });
        }

        var council = Council.Create(
            slug: request.Slug.ToLowerInvariant(),
            displayName: request.DisplayName,
            websiteUrl: request.WebsiteUrl,
            temporalPattern: request.TemporalPattern,
            fileFormat: request.FileFormat,
            accessPattern: request.AccessPattern,
            population: request.Population
        );

        _context.Councils.Add(council);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created council: {Slug}", council.Slug);

        return CreatedAtAction(
            nameof(GetById),
            new { id = council.Id },
            new
            {
                council.Id,
                council.Slug,
                council.DisplayName
            });
    }

    /// <summary>
    /// Update existing council
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCouncilRequest request)
    {
        var council = await _context.Councils.FindAsync(id);

        if (council == null)
        {
            return NotFound(new { message = $"Council with ID {id} not found" });
        }

        // Use reflection to update private setters
        var type = typeof(Council);
        
        type.GetProperty("DisplayName")?.SetValue(council, request.DisplayName);
        type.GetProperty("WebsiteUrl")?.SetValue(council, request.WebsiteUrl);
        type.GetProperty("Population")?.SetValue(council, request.Population);
        type.GetProperty("TemporalPattern")?.SetValue(council, request.TemporalPattern);
        type.GetProperty("FileFormat")?.SetValue(council, request.FileFormat);
        type.GetProperty("AccessPattern")?.SetValue(council, request.AccessPattern);
        type.GetProperty("UpdatedAt")?.SetValue(council, DateTime.UtcNow);

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated council: {CouncilId}", id);

        return Ok(new { message = "Council updated successfully" });
    }
}

public record CreateCouncilRequest(
    string Slug,
    string DisplayName,
    string WebsiteUrl,
    TemporalPattern TemporalPattern,
    FileFormat FileFormat,
    AccessPattern AccessPattern,
    int? Population
);

public record UpdateCouncilRequest(
    string DisplayName,
    string WebsiteUrl,
    TemporalPattern TemporalPattern,
    FileFormat FileFormat,
    AccessPattern AccessPattern,
    int? Population
);