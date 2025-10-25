using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Domain.Repositories;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouncilsController : ControllerBase
{
    private readonly ICouncilRepository _councilRepository;
    private readonly ILogger<CouncilsController> _logger;

    public CouncilsController(
        ICouncilRepository councilRepository,
        ILogger<CouncilsController> logger)
    {
        _councilRepository = councilRepository;
        _logger = logger;
    }

    /// <summary>
    /// Get all councils
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var councils = await _councilRepository.GetAllAsync();
        
        return Ok(councils.Select(c => new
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
        }));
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
}