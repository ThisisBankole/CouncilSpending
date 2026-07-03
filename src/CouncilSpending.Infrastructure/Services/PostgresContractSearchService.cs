using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using CouncilSpending.Infrastructure.Persistence;

namespace CouncilSpending.Infrastructure.Services;

/// <summary>
/// Serves awarded-contract search directly from Postgres, replacing Azure AI
/// Search. AwardedContracts is the source of truth; Index/Ensure members are
/// intentional no-ops.
/// </summary>
public class PostgresContractSearchService : IContractSearchService
{
    private readonly SpendingDbContext _context;
    private readonly ILogger<PostgresContractSearchService> _logger;

    public PostgresContractSearchService(
        SpendingDbContext context,
        ILogger<PostgresContractSearchService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task EnsureIndexExistsAsync() => Task.CompletedTask;

    public Task<bool> IndexContractAsync(ContractSearchDocument document) => Task.FromResult(true);

    public Task<bool> IndexContractsBatchAsync(IEnumerable<ContractSearchDocument> documents) => Task.FromResult(true);

    public async Task<ContractSearchResultsDto> SearchContractsAsync(ContractSearchQueryDto query)
    {
        try
        {
            var q = _context.AwardedContracts.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Organisation))
            {
                q = q.Where(c => c.PublicBody.Name == query.Organisation);
            }

            if (query.FiscalYear.HasValue)
            {
                // UK fiscal year from AwardedDate: April-March
                q = q.Where(c => c.AwardedDate.HasValue &&
                    (c.AwardedDate.Value.Month >= 4 ? c.AwardedDate.Value.Year : c.AwardedDate.Value.Year - 1)
                    == query.FiscalYear.Value);
            }

            if (query.StartDate.HasValue)
            {
                var start = DateTime.SpecifyKind(query.StartDate.Value, DateTimeKind.Utc);
                q = q.Where(c => c.AwardedDate >= start);
            }

            if (query.EndDate.HasValue)
            {
                var endExclusive = DateTime.SpecifyKind(query.EndDate.Value.Date.AddDays(1), DateTimeKind.Utc);
                q = q.Where(c => c.AwardedDate < endExclusive);
            }

            if (query.MinValue.HasValue)
            {
                q = q.Where(c => c.AwardedValue >= query.MinValue.Value);
            }

            if (query.MaxValue.HasValue)
            {
                q = q.Where(c => c.AwardedValue <= query.MaxValue.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.SearchText))
            {
                var pattern = $"%{EscapeLike(query.SearchText.Trim())}%";
                q = q.Where(c =>
                    EF.Functions.ILike(c.Title, pattern)
                    || (c.Description != null && EF.Functions.ILike(c.Description, pattern))
                    || EF.Functions.ILike(c.AwardedSupplier, pattern)
                    || (c.CpvDescription != null && EF.Functions.ILike(c.CpvDescription, pattern))
                    || EF.Functions.ILike(c.PublicBody.Name, pattern));
            }

            var totalCount = await q.LongCountAsync();

            var rows = await q
                .OrderByDescending(c => c.AwardedDate ?? DateTime.MinValue)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Include(c => c.PublicBody)
                .ToListAsync();

            return new ContractSearchResultsDto
            {
                Results = rows.Select(c => new ContractSearchDocument
                {
                    Id = c.Id.ToString(),
                    ContractId = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    PublicBodyId = c.PublicBodyId,
                    OrganisationName = c.PublicBody?.Name ?? string.Empty,
                    AwardedSupplier = c.AwardedSupplier,
                    AwardedValue = (double)c.AwardedValue,
                    AwardedDate = c.AwardedDate.HasValue
                        ? new DateTimeOffset(DateTime.SpecifyKind(c.AwardedDate.Value, DateTimeKind.Utc))
                        : DateTimeOffset.MinValue,
                    PublishedDate = c.PublishedDate.HasValue
                        ? new DateTimeOffset(DateTime.SpecifyKind(c.PublishedDate.Value, DateTimeKind.Utc))
                        : null,
                    CpvDescription = c.CpvDescription,
                    AwardedToSme = c.AwardedToSme,
                    AwardedToVcse = c.AwardedToVcse,
                    FiscalYear = c.AwardedDate.HasValue
                        ? (c.AwardedDate.Value.Month >= 4 ? c.AwardedDate.Value.Year : c.AwardedDate.Value.Year - 1)
                        : 0
                }).ToList(),
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search contracts");
            throw;
        }
    }

    private static string EscapeLike(string input) =>
        input.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
}
