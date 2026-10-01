using CouncilSpending.Application.Interfaces;
using CouncilSpending.Application.DTOs;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CouncilSpending.Infrastructure.Services;

public class ContractFinderImporterService
{
    private readonly IContractFinderService _contractFinderService;
    private readonly SpendingDbContext _context;
    private readonly ILogger<ContractFinderImporterService> _logger;
    private readonly IContractSearchService _contractSearchService; 

    public ContractFinderImporterService(
        IContractFinderService contractFinderService,
        SpendingDbContext context,
        ILogger<ContractFinderImporterService> logger,
        IContractSearchService contractSearchService) 
    {
        _contractFinderService = contractFinderService;
        _context = context;
        _logger = logger;
        _contractSearchService = contractSearchService; 
    }

    public async Task ImportContractsAsync(string fiscalYear)
    {
        _logger.LogInformation("Starting OCDS import");

        string nextUrl = null;
        int limit = 100;
        int totalImported = 0;
        var newContractsForIndexing = new List<AwardedContract>(); 

        while (true)
        {
            var response = await _contractFinderService.SearchAwardedContractsOcdsAsync(nextUrl, limit);

            if (response.Releases == null || !response.Releases.Any())
                break;

            foreach (var release in response.Releases)
            {
                var newContract = await ProcessOcdsReleaseAsync(release); 
                if (newContract != null) 
                {
                    newContractsForIndexing.Add(newContract); 
                }
            }

            await _context.SaveChangesAsync();

            totalImported += response.Releases.Count;
            _logger.LogInformation("Imported {Count} contracts (total: {Total})", response.Releases.Count, totalImported);

            nextUrl = response.Links?.Next;
            if (string.IsNullOrEmpty(nextUrl))
                break;
        }

        _logger.LogInformation("Import complete. Total contracts imported: {Total}", totalImported);

        if (newContractsForIndexing.Any())
        {
            _logger.LogInformation("Indexing {Count} new contracts to Azure Search", newContractsForIndexing.Count);
            await IndexContractsAsync(newContractsForIndexing);
        }
    }

    private async Task<AwardedContract?> ProcessOcdsReleaseAsync(OcdsRelease release) 
    {
        var buyer = release.Parties?.FirstOrDefault(p => p.Roles?.Contains("buyer") == true);
        if (buyer == null || string.IsNullOrWhiteSpace(buyer.Name))
        {
            _logger.LogWarning("Release {Id} has no buyer, skipping", release.Id);
            return null; 
        }

        var publicBody = await GetOrCreatePublicBodyAsync(buyer.Name);
        AwardedContract? newContract = null; 

        foreach (var award in release.Awards ?? new List<OcdsAward>())
        {
            var existsInDb = await _context.AwardedContracts
                .AnyAsync(c => c.ExternalId == award.Id);

            if (existsInDb)
            {
                _logger.LogInformation("Contract {Id} already exists in DB, skipping", award.Id);
                continue;
            }

            var existsInContext = _context.AwardedContracts.Local
                .Any(c => c.ExternalId == award.Id);

            if (existsInContext)
            {
                _logger.LogInformation("Contract {Id} already in context, skipping", award.Id);
                continue;
            }

            var supplier = award.Suppliers?.FirstOrDefault();

            var contract = new AwardedContract
            {
                ExternalId = award.Id,
                Title = award.Title ?? release.Tender?.Title ?? string.Empty,
                Description = award.Description ?? release.Tender?.Description,
                PublicBodyId = publicBody.Id,
                PublishedBuyerName = buyer.Name,
                PublishedBuyerId = buyer.Id,
                AwardedSupplier = supplier?.Name ?? string.Empty,
                AwardedValue = award.Value?.Amount ?? release.Tender?.Value?.Amount ?? 0m,
                AwardedDate = ParseDate(award.Date),
                PublishedDate = ParseDate(release.Date),
                AwardedToSme = false,
                AwardedToVcse = false,
                CpvDescription = release.Tender?.MainProcurementCategory,
                NoticeStatus = "Awarded",
                IsSubNotice = false,
                IsSuitableForSme = false,
                IsSuitableForVco = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.AwardedContracts.Add(contract);
            newContract = contract; 
            _logger.LogInformation("Added contract {Id}", award.Id);
        }

        return newContract; 
    }

   
    private async Task IndexContractsAsync(List<AwardedContract> contracts)
    {
        try
        {
            var documents = contracts.Select(c => new ContractSearchDocument
            {
                Id = c.Id.ToString(),
                ContractId = c.Id,
                Title = c.Title,
                Description = c.Description,
                PublicBodyId = c.PublicBodyId,
                OrganisationName = _context.PublicBodies
                    .Where(p => p.Id == c.PublicBodyId)
                    .Select(p => p.Name)
                    .FirstOrDefault() ?? string.Empty,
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

            var success = await _contractSearchService.IndexContractsBatchAsync(documents);

            if (success)
            {
                _logger.LogInformation("Successfully indexed {Count} contracts to Azure Search", documents.Count);
            }
            else
            {
                _logger.LogError("Failed to index contracts to Azure Search");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing contracts to Azure Search");
        }
    }

    private async Task<PublicBody> GetOrCreatePublicBodyAsync(string name)
    {
        var normalized = name.Trim().ToUpperInvariant();

        var body = await _context.PublicBodies
            .FirstOrDefaultAsync(p => p.NormalizedName == normalized);

        if (body == null)
        {
            body = new PublicBody
            {
                Name = name,
                NormalizedName = normalized
            };

            _context.PublicBodies.Add(body);
            await _context.SaveChangesAsync();
        }

        return body;
    }

    private DateTime? ParseDate(string? dateString)
    {
        if (string.IsNullOrEmpty(dateString))
            return null;

        if (DateTime.TryParse(dateString, out var date))
        {
            return date.Kind == DateTimeKind.Utc ? date : DateTime.SpecifyKind(date, DateTimeKind.Utc);
        }

        return null;
    }
}
