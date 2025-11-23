using CouncilSpending.Domain.Entities;
using CouncilSpending.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CouncilSpending.API.Controllers;

[ApiController]
[Route("api/admin/schema")]
[Authorize]
public class SchemaController : ControllerBase
{
    private readonly SpendingDbContext _context;
    private readonly ILogger<SchemaController> _logger;

    public SchemaController(
        SpendingDbContext context,
        ILogger<SchemaController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("councils")]
    public async Task<IActionResult> GetCouncilsWithSchemas()
    {
        var councils = await _context.Councils
            .Include(c => c.Schemas)
            .Select(c => new
            {
                c.Id,
                c.Slug,
                c.DisplayName,
                c.TemporalPattern,
                c.FileFormat,
                c.AccessPattern,
                Schemas = c.Schemas.Select(s => new
                {
                    s.Id,
                    s.ColumnName,
                    s.DisplayName,
                    s.ColumnType,
                    s.IsVendorField,
                    s.IsAmountField,
                    s.IsDateField,
                    s.IsCategoryField,
                    s.IsPurposeField
                }).ToList()
            })
            .ToListAsync();

        return Ok(councils);
    }

    [HttpGet("councils/{councilId}")]
    public async Task<IActionResult> GetCouncilSchema(int councilId)
    {
        var council = await _context.Councils
            .Include(c => c.Schemas)
            .Where(c => c.Id == councilId)
            .Select(c => new
            {
                c.Id,
                c.Slug,
                c.DisplayName,
                c.TemporalPattern,
                c.FileFormat,
                c.AccessPattern,
                Schemas = c.Schemas.Select(s => new
                {
                    s.Id,
                    s.ColumnName,
                    s.DisplayName,
                    s.ColumnType,
                    s.IsVendorField,
                    s.IsAmountField,
                    s.IsDateField,
                    s.IsCategoryField,
                    s.IsPurposeField
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (council == null)
        {
            return NotFound();
        }

        return Ok(council);
    }

    [HttpPost("councils/{councilId}/schemas")]
    public async Task<IActionResult> AddSchema(int councilId, [FromBody] AddSchemaRequest request)
    {
        var council = await _context.Councils
            .Include(c => c.Schemas)
            .FirstOrDefaultAsync(c => c.Id == councilId);

        if (council == null)
        {
            return NotFound("Council not found");
        }

        // Check if column already exists
        if (council.Schemas.Any(s => s.ColumnName == request.ColumnName))
        {
            return BadRequest("Column already exists in schema");
        }

        var schema = CouncilSchema.Create(
            councilId,
            request.ColumnName,
            request.DisplayName,
            request.ColumnType,
            request.IsVendorField,
            request.IsAmountField,
            request.IsDateField,
            request.IsCategoryField,
            request.IsPurposeField
        );

        _context.CouncilSchemas.Add(schema);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Added schema {ColumnName} for council {CouncilId}",
            request.ColumnName,
            councilId);

        return Ok(new
        {
            schema.Id,
            schema.ColumnName,
            schema.DisplayName,
            schema.ColumnType,
            schema.IsVendorField,
            schema.IsAmountField,
            schema.IsDateField,
            schema.IsCategoryField,
            schema.IsPurposeField
        });
    }

    [HttpPut("schemas/{schemaId}")]
    public async Task<IActionResult> UpdateSchema(int schemaId, [FromBody] UpdateSchemaRequest request)
    {
        var schema = await _context.CouncilSchemas.FindAsync(schemaId);

        if (schema == null)
        {
            return NotFound();
        }

        schema.Update(
            request.DisplayName,
            request.ColumnType,
            request.IsVendorField,
            request.IsAmountField,
            request.IsDateField,
            request.IsCategoryField,
            request.IsPurposeField
        );

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated schema {SchemaId}", schemaId);

        return Ok(new
        {
            schema.Id,
            schema.ColumnName,
            schema.DisplayName,
            schema.ColumnType,
            schema.IsVendorField,
            schema.IsAmountField,
            schema.IsDateField,
            schema.IsCategoryField,
            schema.IsPurposeField
        });
    }

    [HttpDelete("schemas/{schemaId}")]
    public async Task<IActionResult> DeleteSchema(int schemaId)
    {
        var schema = await _context.CouncilSchemas.FindAsync(schemaId);

        if (schema == null)
        {
            return NotFound();
        }

        _context.CouncilSchemas.Remove(schema);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted schema {SchemaId}", schemaId);

        return NoContent();
    }
}

public record AddSchemaRequest(
    string ColumnName,
    string DisplayName,
    string ColumnType,
    bool IsVendorField,
    bool IsAmountField,
    bool IsDateField,
    bool IsCategoryField,
    bool IsPurposeField
);

public record UpdateSchemaRequest(
    string DisplayName,
    string ColumnType,
    bool IsVendorField,
    bool IsAmountField,
    bool IsDateField,
    bool IsCategoryField,
    bool IsPurposeField
);