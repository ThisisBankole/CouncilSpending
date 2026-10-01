using CouncilSpending.Infrastructure.Persistence;
using CouncilSpending.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AwardedContractsController : ControllerBase
{
    private readonly SpendingDbContext _context;
    private readonly ILogger<AwardedContractsController> _logger;

    private readonly IContractSearchService _contractSearchService;

    public AwardedContractsController(
        SpendingDbContext context,
        IContractSearchService contractSearchService,
        ILogger<AwardedContractsController> logger)
    {
        _context = context;
        _logger = logger;
        _contractSearchService = contractSearchService;
    }

    [HttpGet]
    public async Task<IActionResult> GetContracts(
        [FromQuery] string? search,
        [FromQuery] DateTime? awardedFrom,
        [FromQuery] DateTime? awardedTo,
        [FromQuery] decimal? minValue,
        [FromQuery] decimal? maxValue,
        [FromQuery] string? organisation,
        [FromQuery] int? organisationId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        try
        {

            if (awardedFrom.HasValue && awardedFrom.Value.Kind != DateTimeKind.Utc)
            {
                awardedFrom = DateTime.SpecifyKind(awardedFrom.Value, DateTimeKind.Utc);
            }

            if (awardedTo.HasValue && awardedTo.Value.Kind != DateTimeKind.Utc)
            {
                awardedTo = DateTime.SpecifyKind(awardedTo.Value, DateTimeKind.Utc);
            }

            int? fiscalYear = null;
            if (awardedFrom.HasValue && awardedTo.HasValue)
            {
                fiscalYear = awardedFrom.Value.Month >= 4
                    ? awardedFrom.Value.Year
                    : awardedFrom.Value.Year - 1;
            }

            // Build search query with ALL filters
            var searchQuery = new ContractSearchQueryDto
            {
                SearchText = search,
                Organisation = organisation,
                OrganisationId = organisationId,
                FiscalYear = fiscalYear,
                StartDate = awardedFrom,
                EndDate = awardedTo,
                MinValue = minValue,
                MaxValue = maxValue,
                Page = page,
                PageSize = pageSize
            };

            // Execute search - Azure handles ALL filtering
            var results = await _contractSearchService.SearchContractsAsync(searchQuery);

            // Map to response format
            var contracts = results.Results.Select(r => new
            {
                id = r.ContractId,
                externalId = r.Id,
                title = r.Title,
                description = r.Description,
                awardedSupplier = r.AwardedSupplier,
                awardedValue = (decimal)r.AwardedValue,
                awardedDate = r.AwardedDate.DateTime,
                publishedDate = r.PublishedDate?.DateTime,
                cpvDescription = r.CpvDescription,
                organisation = r.OrganisationName,
                organisationId = r.PublicBodyId,
                publishedBuyerName = r.PublishedBuyerName,
                awardedToSme = r.AwardedToSme,
                awardedToVcse = r.AwardedToVcse
            }).ToList();

            return Ok(new
            {
                total = results.TotalCount,
                page = results.Page,
                pageSize = results.PageSize,
                totalPages = results.TotalPages,
                contracts
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching contracts");
            return StatusCode(500, new { message = "Error searching contracts" });
        }
    }
    [HttpGet("organisations")]
    public async Task<IActionResult> GetOrganisations()
    {
        var organisations = await _context.PublicBodies
         .Where(p => p.CanonicalPublicBodyId == null)
         .Select(p => new
         {
             p.Id,
             Name = p.PreferredName ?? p.Name,
             p.OrganizationType,
             ContractCount = _context.AwardedContracts.Count(c =>
                 (c.PublicBody.CanonicalPublicBodyId ?? c.PublicBodyId) == p.Id)
         })
         .OrderBy(p => p.Name)
         .ToListAsync();

        return Ok(organisations);
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = new
        {
            totalContracts = await _context.AwardedContracts.CountAsync(),
            totalValue = await _context.AwardedContracts.SumAsync(c => c.AwardedValue),
            totalOrganisations = await _context.PublicBodies.CountAsync(p => p.CanonicalPublicBodyId == null),
            smeContracts = await _context.AwardedContracts.CountAsync(c => c.AwardedToSme),
            vcseContracts = await _context.AwardedContracts.CountAsync(c => c.AwardedToVcse)
        };

        return Ok(stats);
    }

    [HttpPost("reindex-all")]
    public async Task<IActionResult> ReindexAll()
    {
        _logger.LogInformation("Starting bulk reindex of all contracts");

        try
        {
            // Fetch all contracts with their public bodies
            var contracts = await _context.AwardedContracts
                .Include(c => c.PublicBody)
                .ToListAsync();

            _logger.LogInformation("Found {Count} contracts to index", contracts.Count);

            // Convert to search documents
            var documents = contracts.Select(c => new ContractSearchDocument
            {
                Id = c.Id.ToString(),
                ContractId = c.Id,
                Title = c.Title,
                Description = c.Description,
                PublicBodyId = c.PublicBodyId,
                OrganisationName = c.PublicBody.Name,
                AwardedSupplier = c.AwardedSupplier,
                AwardedValue = (double)c.AwardedValue,
                AwardedDate = c.AwardedDate.HasValue
                    ? new DateTimeOffset(c.AwardedDate.Value, TimeSpan.Zero)
                    : DateTimeOffset.MinValue,
                PublishedDate = c.PublishedDate.HasValue
                    ? new DateTimeOffset(c.PublishedDate.Value, TimeSpan.Zero)
                    : (DateTimeOffset?)null,
                CpvDescription = c.CpvDescription,
                AwardedToSme = c.AwardedToSme,
                AwardedToVcse = c.AwardedToVcse,
                FiscalYear = c.AwardedDate.HasValue
                    ? (c.AwardedDate.Value.Month >= 4 ? c.AwardedDate.Value.Year : c.AwardedDate.Value.Year - 1)
                    : 0
            }).ToList();

            // Bulk index
            var success = await _contractSearchService.IndexContractsBatchAsync(documents);

            if (success)
            {
                _logger.LogInformation("Successfully indexed {Count} contracts", documents.Count);
                return Ok(new { message = $"Successfully indexed {documents.Count} contracts" });
            }
            else
            {
                _logger.LogError("Failed to index contracts");
                return StatusCode(500, new { message = "Failed to index contracts" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during bulk reindexing");
            return StatusCode(500, new { message = "Error during bulk reindexing", error = ex.Message });
        }
    }
}
